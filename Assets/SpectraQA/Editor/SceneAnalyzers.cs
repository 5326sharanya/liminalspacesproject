using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace SpectraQA.Editor
{
    /// <summary>
    /// Modular static & runtime telemetry analyzers for Draw Calls, Colliders, URP Lighting, and XR Comfort.
    /// </summary>
    public static class SceneAnalyzers
    {
        public static SpectraAuditReport RunFullAudit(Scene scene, TargetPlatformProfile profile)
        {
            SpectraAuditReport report = new SpectraAuditReport
            {
                reportId = Guid.NewGuid().ToString("N").Substring(0, 12),
                generatedAtUtc = DateTime.UtcNow.ToString("o"),
                engine = "Unity",
                unityVersion = Application.unityVersion,
                projectName = Application.productName,
                sceneName = string.IsNullOrEmpty(scene.name) ? "Untitled" : scene.name,
                scenePath = scene.path ?? string.Empty,
                targetProfile = profile.ToString()
            };

            ConfigureBudgetTargets(profile, report.budget);

            if (!scene.IsValid() || !scene.isLoaded)
                return report;

            Dictionary<int, SceneObjectTelemetry> telemetryMap = new Dictionary<int, SceneObjectTelemetry>();
            GameObject[] roots = scene.GetRootGameObjects();

            AuditDrawCallsAndMeshes(roots, profile, report, telemetryMap);
            AuditCollidersAndPhysics(roots, report, telemetryMap);
            AuditUrpLightingAndShaders(roots, profile, report, telemetryMap);
            AuditXrComfortAndBudget(roots, profile, report, telemetryMap);

            FinalizeReportMetrics(report, telemetryMap, profile);
            return report;
        }

        private static void ConfigureBudgetTargets(TargetPlatformProfile profile, PerformanceBudget budget)
        {
            switch (profile)
            {
                case TargetPlatformProfile.MetaQuest2_72Hz:
                case TargetPlatformProfile.MetaQuest3_72Hz:
                    budget.targetFps = 72f;
                    budget.targetFrameTimeMs = 13.88f;
                    break;
                case TargetPlatformProfile.MetaQuest3_90Hz:
                    budget.targetFps = 90f;
                    budget.targetFrameTimeMs = 11.11f;
                    break;
                default:
                    budget.targetFps = 60f;
                    budget.targetFrameTimeMs = 16.67f;
                    break;
            }
        }

        private static void AuditDrawCallsAndMeshes(
            GameObject[] roots,
            TargetPlatformProfile profile,
            SpectraAuditReport report,
            Dictionary<int, SceneObjectTelemetry> telemetryMap)
        {
            bool isMobileXr = profile != TargetPlatformProfile.DesktopURP_60Hz;
            int polyThreshold = isMobileXr ? 25000 : 100000;
            int maxTextureSize = isMobileXr ? 2048 : 4096;
            HashSet<Material> seenMaterials = new HashSet<Material>();
            HashSet<Material> nonSrpMaterials = new HashSet<Material>();
            HashSet<Texture> checkedTextures = new HashSet<Texture>();

            foreach (GameObject root in roots)
            {
                foreach (Renderer rend in root.GetComponentsInChildren<Renderer>(true))
                {
                    if (!rend.gameObject.activeInHierarchy) continue;

                    GameObject go = rend.gameObject;
                    int id = go.GetInstanceID();
                    SceneObjectTelemetry tel = GetOrCreateTelemetry(telemetryMap, go, "Mesh");
                    tel.center = rend.bounds.center;
                    tel.size = Vector3.Max(rend.bounds.size, Vector3.one * 0.25f);
                    tel.hasCollider = go.GetComponent<Collider>() != null;

                    int tris = 0;
                    int verts = 0;
                    MeshFilter mf = go.GetComponent<MeshFilter>();
                    if (mf != null && mf.sharedMesh != null)
                    {
                        tris = mf.sharedMesh.triangles.Length / 3;
                        verts = mf.sharedMesh.vertexCount;
                    }
                    else if (rend is SkinnedMeshRenderer smr && smr.sharedMesh != null)
                    {
                        tris = smr.sharedMesh.triangles.Length / 3;
                        verts = smr.sharedMesh.vertexCount;
                    }

                    tel.triangles = tris;
                    report.budget.totalTriangles += tris;
                    report.budget.totalVertices += verts;

                    Material[] mats = rend.sharedMaterials;
                    int matCount = mats != null ? mats.Length : 0;
                    int estimatedCalls = Mathf.Max(1, matCount);
                    tel.materialCount = matCount;
                    tel.estimatedDrawCalls = estimatedCalls;
                    report.budget.totalDrawCalls += estimatedCalls;

                    // 1. Multi-material draw-call spike
                    if (matCount > 2)
                    {
                        AddIssue(report, tel, IssueSeverity.Warning, IssueCategory.DrawCalls,
                            "Multi-Material Draw-Call Bottleneck",
                            $"'{go.name}' uses {matCount} material slots ({estimatedCalls} draw calls on a single renderer).",
                            "Merge submeshes or use a texture atlas so this object renders in 1 draw call.",
                            0.18f * (matCount - 1));
                    }

                    // 2. High-poly mesh without LODGroup
                    if (tris > polyThreshold && go.GetComponentInParent<LODGroup>() == null)
                    {
                        AddIssue(report, tel, tris > polyThreshold * 2 ? IssueSeverity.Critical : IssueSeverity.Warning,
                            IssueCategory.DrawCalls,
                            "High-Poly Mesh Without LODGroup",
                            $"'{go.name}' has {tris:N0} triangles with no LODGroup (threshold: {polyThreshold:N0}).",
                            "Add an LODGroup with decimated LOD1/LOD2 meshes or simplify geometry.",
                            tris / 60000f);
                    }

                    // 3. Material & Shader audit
                    bool allSrpCompatible = true;
                    if (mats != null)
                    {
                        foreach (Material mat in mats)
                        {
                            if (mat == null)
                            {
                                allSrpCompatible = false;
                                AddIssue(report, tel, IssueSeverity.Critical, IssueCategory.DrawCalls,
                                    "Missing Material Slot",
                                    $"'{go.name}' has a null material slot, causing fallback pink rendering or wasted pass.",
                                    "Assign a valid URP Lit/SimpleLit material.", 0.1f);
                                continue;
                            }

                            seenMaterials.Add(mat);
                            Shader sh = mat.shader;
                            string shName = sh != null ? sh.name : string.Empty;

                            if (sh == null || shName.Contains("Hidden/InternalErrorShader"))
                            {
                                allSrpCompatible = false;
                                AddIssue(report, tel, IssueSeverity.Critical, IssueCategory.DrawCalls,
                                    "Broken / Error Pink Shader",
                                    $"Material '{mat.name}' on '{go.name}' is using an error/missing shader.",
                                    "Replace with Universal Render Pipeline/Lit or Simple Lit.",
                                    0.3f, "upgrade_legacy_shader", "Convert to URP Lit");
                            }
                            else if (shName == "Standard" || shName == "Standard (Specular setup)" || shName.StartsWith("Legacy Shaders/"))
                            {
                                allSrpCompatible = false;
                                nonSrpMaterials.Add(mat);
                                AddIssue(report, tel, IssueSeverity.Critical, IssueCategory.DrawCalls,
                                    "Legacy Built-in Shader in URP",
                                    $"Material '{mat.name}' uses Built-in '{shName}' shader, which renders magenta/breaks SRP Batcher in URP.",
                                    "Convert material shader to 'Universal Render Pipeline/Lit' or 'Simple Lit'.",
                                    0.35f, "upgrade_legacy_shader", "Convert to URP Lit");
                            }
                            else if (!shName.Contains("Universal Render Pipeline") && !shName.Contains("TextMeshPro") && !shName.Contains("UI/"))
                            {
                                allSrpCompatible = false;
                                nonSrpMaterials.Add(mat);
                                AddIssue(report, tel, IssueSeverity.Warning, IssueCategory.DrawCalls,
                                    "Potential Non-SRP Batcher Shader",
                                    $"Shader '{shName}' on '{mat.name}' may break SRP Batcher batching.",
                                    "Verify SRP Batcher compatibility in Inspector or switch to URP Lit/ShaderGraph.",
                                    0.15f);
                            }

                            if (!mat.enableInstancing && mats.Length == 1)
                            {
                                AddIssue(report, tel, IssueSeverity.Info, IssueCategory.DrawCalls,
                                    "GPU Instancing Disabled",
                                    $"Material '{mat.name}' has GPU Instancing disabled.",
                                    "Enable GPU Instancing for repeated props if not dynamically batched.",
                                    0.05f, "enable_gpu_instancing", "Enable Instancing");
                            }

                            if (mat.renderQueue >= 3000 && isMobileXr)
                            {
                                AddIssue(report, tel, IssueSeverity.Warning, IssueCategory.DrawCalls,
                                    "Transparent Overdraw Risk (Quest)",
                                    $"'{go.name}' uses transparent RenderQueue ({mat.renderQueue}) on '{mat.name}'. Mobile tile-based GPUs suffer heavy overdraw cost.",
                                    "Keep transparent surface coverage minimal or switch alpha-blended cutouts to Alpha Clip / Opaque.",
                                    0.35f);
                            }

                            // Oversized texture check
                            int[] texPropIds = mat.GetTexturePropertyNameIDs();
                            foreach (int propId in texPropIds)
                            {
                                Texture tex = mat.GetTexture(propId);
                                if (tex != null && !checkedTextures.Contains(tex))
                                {
                                    checkedTextures.Add(tex);
                                    if (tex.width > maxTextureSize || tex.height > maxTextureSize)
                                    {
                                        AddIssue(report, tel, IssueSeverity.Warning, IssueCategory.DrawCalls,
                                            "Oversized Texture Memory",
                                            $"Texture '{tex.name}' ({tex.width}x{tex.height}) exceeds {maxTextureSize}px target budget.",
                                            $"Reduce Max Size in Texture Importer to {maxTextureSize}px or lower with ASTC compression.",
                                            0.2f);
                                    }
                                }
                            }
                        }
                    }

                    tel.hasSrpBatcherShader = allSrpCompatible;
                }
            }

            report.budget.totalMaterials = seenMaterials.Count;
            report.budget.nonSrpBatcherMaterials = nonSrpMaterials.Count;

            int drawCallLimit = isMobileXr ? 120 : 1200;
            if (report.budget.totalDrawCalls > drawCallLimit)
            {
                AddGlobalIssue(report, IssueSeverity.Critical, IssueCategory.DrawCalls,
                    "Scene Draw-Call Budget Exceeded",
                    $"Scene has ~{report.budget.totalDrawCalls} estimated draw calls (recommended max for {profile}: {drawCallLimit}).",
                    "Enable Static Batching, combine static meshes, reduce material slots, and apply LODGroups.",
                    (report.budget.totalDrawCalls - drawCallLimit) * 0.025f);
            }
        }

        private static void AuditCollidersAndPhysics(
            GameObject[] roots,
            SpectraAuditReport report,
            Dictionary<int, SceneObjectTelemetry> telemetryMap)
        {
            foreach (GameObject root in roots)
            {
                foreach (Collider col in root.GetComponentsInChildren<Collider>(true))
                {
                    if (!col.gameObject.activeInHierarchy) continue;
                    report.budget.totalColliders++;

                    GameObject go = col.gameObject;
                    SceneObjectTelemetry tel = GetOrCreateTelemetry(telemetryMap, go, "Collider");
                    tel.hasCollider = true;
                    if (tel.size == Vector3.zero)
                    {
                        tel.center = col.bounds.center;
                        tel.size = Vector3.Max(col.bounds.size, Vector3.one * 0.25f);
                    }

                    // 1. Negative or near-zero scale breaks PhysX cooking/performance
                    Vector3 lossy = go.transform.lossyScale;
                    if (lossy.x <= 0.0001f || lossy.y <= 0.0001f || lossy.z <= 0.0001f)
                    {
                        report.budget.brokenColliders++;
                        AddIssue(report, tel, IssueSeverity.Critical, IssueCategory.Colliders,
                            "Invalid Negative/Zero Collider Scale",
                            $"'{go.name}' has lossyScale {lossy}, which causes PhysX warnings or failed collision detection.",
                            "Reset transform scale to positive values or bake scale into the mesh.",
                            0.15f, "fix_collider_scale", "Normalize Scale");
                    }

                    // 2. Non-convex MeshCollider on dynamic Rigidbody
                    if (col is MeshCollider mc)
                    {
                        Rigidbody rb = go.GetComponentInParent<Rigidbody>();
                        if (rb != null && !rb.isKinematic && !mc.convex)
                        {
                            report.budget.brokenColliders++;
                            AddIssue(report, tel, IssueSeverity.Critical, IssueCategory.Colliders,
                                "Non-Convex MeshCollider with Dynamic Rigidbody",
                                $"'{go.name}' has a non-convex MeshCollider under non-kinematic Rigidbody '{rb.name}'. Unity PhysX disables collisions.",
                                "Set MeshCollider.convex = true or replace with Box/Sphere/Capsule primitive colliders.",
                                0.2f, "set_collider_convex", "Make Convex");
                        }

                        if (mc.sharedMesh == null)
                        {
                            report.budget.brokenColliders++;
                            AddIssue(report, tel, IssueSeverity.Critical, IssueCategory.Colliders,
                                "MeshCollider Missing Shared Mesh",
                                $"MeshCollider on '{go.name}' has no mesh assigned.",
                                "Assign the target mesh or remove the broken MeshCollider.",
                                0.05f);
                        }
                        else if (mc.sharedMesh.triangles.Length / 3 > 3000)
                        {
                            AddIssue(report, tel, IssueSeverity.Warning, IssueCategory.Colliders,
                                "High-Poly MeshCollider",
                                $"MeshCollider on '{go.name}' tests against {mc.sharedMesh.triangles.Length / 3:N0} triangles.",
                                "Swap to simplified primitive colliders (Box/Capsule) to cut PhysX broadphase/narrowphase CPU cost.",
                                0.25f);
                        }
                    }

                    // 3. Renderer vs Collider bounds disparity check
                    Renderer rend = go.GetComponent<Renderer>();
                    if (rend != null && col.enabled && rend.bounds.size.magnitude > 0.1f)
                    {
                        float rendVol = Math.Max(0.0001f, rend.bounds.size.x * rend.bounds.size.y * rend.bounds.size.z);
                        float colVol = Math.Max(0.0001f, col.bounds.size.x * col.bounds.size.y * col.bounds.size.z);
                        float ratio = colVol / rendVol;
                        float centerDrift = Vector3.Distance(rend.bounds.center, col.bounds.center);

                        if (ratio < 0.08f || ratio > 12f || centerDrift > rend.bounds.extents.magnitude * 1.5f)
                        {
                            report.budget.brokenColliders++;
                            AddIssue(report, tel, IssueSeverity.Warning, IssueCategory.Colliders,
                                "Collider Bounds Mismatch",
                                $"Collider on '{go.name}' differs heavily from visual mesh bounds (volume ratio {ratio:F2}x, offset {centerDrift:F2}m).",
                                "Recalculate collider center/size to match the visual silhouette.",
                                0.05f);
                        }
                    }
                }

                // 4. Large floor/wall meshes without any collider
                foreach (MeshRenderer mr in root.GetComponentsInChildren<MeshRenderer>(true))
                {
                    if (!mr.gameObject.activeInHierarchy) continue;
                    string lower = mr.gameObject.name.ToLowerInvariant();
                    bool looksWalkableOrSolid = lower.Contains("floor") || lower.Contains("ground") ||
                                                lower.Contains("wall") || lower.Contains("console") ||
                                                lower.Contains("table") || lower.Contains("platform");
                    if (looksWalkableOrSolid && mr.GetComponentInParent<Collider>() == null && mr.GetComponentInChildren<Collider>() == null)
                    {
                        SceneObjectTelemetry tel = GetOrCreateTelemetry(telemetryMap, mr.gameObject, "Mesh");
                        AddIssue(report, tel, IssueSeverity.Warning, IssueCategory.Colliders,
                            "Walkable/Interactive Mesh Missing Collider",
                            $"'{mr.gameObject.name}' looks structural or interactive but has no Collider.",
                            "Add a BoxCollider so players, teleport rays, or grab rays cannot pass through it.",
                            0.02f, "add_box_collider", "Add BoxCollider");
                    }
                }
            }
        }

        private static void AuditUrpLightingAndShaders(
            GameObject[] roots,
            TargetPlatformProfile profile,
            SpectraAuditReport report,
            Dictionary<int, SceneObjectTelemetry> telemetryMap)
        {
            bool isMobileXr = profile != TargetPlatformProfile.DesktopURP_60Hz;
            List<Light> realtimeShadowLights = new List<Light>();
            int lightProbeCount = 0;
            int reflectionProbeCount = 0;
            int staticMeshCount = 0;

            foreach (GameObject root in roots)
            {
                foreach (Light light in root.GetComponentsInChildren<Light>(true))
                {
                    if (!light.gameObject.activeInHierarchy || !light.enabled) continue;
                    report.budget.totalLights++;

                    SceneObjectTelemetry tel = GetOrCreateTelemetry(telemetryMap, light.gameObject, "Light");
                    tel.center = light.transform.position;
                    float lightSpan = light.type == LightType.Directional ? 2f : Mathf.Clamp(light.range, 0.5f, 6f);
                    tel.size = Vector3.one * lightSpan;

                    bool isRealtime = light.lightmapBakeType != LightmapBakeType.Baked;
                    if (isRealtime && light.shadows != LightShadows.None)
                    {
                        realtimeShadowLights.Add(light);
                        report.budget.realtimeShadowLights++;
                    }

                    if (isMobileXr && isRealtime && light.type != LightType.Directional)
                    {
                        AddIssue(report, tel, IssueSeverity.Warning, IssueCategory.UrpLighting,
                            "Realtime Dynamic Light on Mobile XR",
                            $"'{light.name}' ({light.type}) runs realtime shading per pixel ({light.lightmapBakeType}).",
                            "Switch Mode to 'Baked' for static environment illumination to save Quest GPU fragment time.",
                            0.55f, "bake_light", "Set Mode to Baked");
                    }

                    if (light.shadows == LightShadows.Soft && isMobileXr && light.type != LightType.Directional)
                    {
                        AddIssue(report, tel, IssueSeverity.Warning, IssueCategory.UrpLighting,
                            "Soft Shadow Filtering on Additional Light",
                            $"Additional light '{light.name}' casts Soft Shadows, multiplying PCF texture lookups on mobile GPUs.",
                            "Disable shadows on secondary lights or set Shadows to None / Hard.",
                            0.65f);
                    }
                }

                lightProbeCount += root.GetComponentsInChildren<LightProbeGroup>(true).Length;
                reflectionProbeCount += root.GetComponentsInChildren<ReflectionProbe>(true).Length;

                foreach (MeshRenderer mr in root.GetComponentsInChildren<MeshRenderer>(true))
                {
                    if (GameObjectUtility.GetStaticEditorFlags(mr.gameObject).HasFlag(StaticEditorFlags.ContributeGI))
                        staticMeshCount++;
                }

                // Check Post-Processing Volume cost
                foreach (Volume vol in root.GetComponentsInChildren<Volume>(true))
                {
                    if (!vol.gameObject.activeInHierarchy || !vol.enabled || vol.sharedProfile == null) continue;
                    SceneObjectTelemetry tel = GetOrCreateTelemetry(telemetryMap, vol.gameObject, "Light");

                    if (vol.sharedProfile.TryGet(out Bloom bloom) && bloom.active && isMobileXr && bloom.highQualityFiltering.value)
                    {
                        AddIssue(report, tel, IssueSeverity.Warning, IssueCategory.UrpLighting,
                            "High-Quality Bloom Filtering on Quest",
                            $"Volume '{vol.name}' enables High Quality Bloom filtering, adding extra downsample/blur passes on Quest.",
                            "Disable High Quality Filtering on Bloom for mobile XR.",
                            0.75f);
                    }

                    if (vol.sharedProfile.TryGet(out MotionBlur mb) && mb.active && isMobileXr)
                    {
                        AddIssue(report, tel, IssueSeverity.Critical, IssueCategory.UrpLighting,
                            "Motion Blur Enabled in VR/XR",
                            $"Volume '{vol.name}' has MotionBlur enabled, which severely degrades XR comfort and causes motion sickness.",
                            "Disable MotionBlur override immediately for VR targets.",
                            0.9f);
                    }
                }
            }

            if (realtimeShadowLights.Count > (isMobileXr ? 1 : 3))
            {
                AddGlobalIssue(report, IssueSeverity.Critical, IssueCategory.UrpLighting,
                    "Too Many Realtime Shadow-Casting Lights",
                    $"Scene has {realtimeShadowLights.Count} active shadow-casting lights (recommended max for {profile}: {(isMobileXr ? 1 : 3)}).",
                    "Keep shadows only on the single main Directional Light and bake secondary lights.",
                    realtimeShadowLights.Count * 1.1f);
            }

            if (staticMeshCount > 5 && lightProbeCount == 0 && report.budget.totalLights > 0)
            {
                AddGlobalIssue(report, IssueSeverity.Info, IssueCategory.UrpLighting,
                    "No LightProbeGroup Found for Dynamic Objects",
                    "Scene has static GI objects without a LightProbeGroup, so moving/held props won't receive baked bounce lighting.",
                    "Add a LightProbeGroup spanning the playable floor volume.",
                    0f);
            }

            if (reflectionProbeCount == 0 && report.budget.totalDrawCalls > 0)
            {
                AddGlobalIssue(report, IssueSeverity.Info, IssueCategory.UrpLighting,
                    "Missing Reflection Probe",
                    "Metallic PBR materials have no local ReflectionProbe for accurate specular reflections.",
                    "Place a baked ReflectionProbe in the main room.",
                    0f);
            }

            // Inspect Active URP Pipeline Asset
            UniversalRenderPipelineAsset urp = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            if (urp != null)
            {
                if (!urp.useSRPBatcher)
                {
                    AddGlobalIssue(report, IssueSeverity.Critical, IssueCategory.UrpLighting,
                        "SRP Batcher Disabled on URP Asset",
                        $"URP Asset '{urp.name}' has SRP Batcher disabled, inflating SetPass/CPU render thread time.",
                        "Enable SRP Batcher in the active UniversalRenderPipelineAsset.",
                        2.5f);
                }

                if (isMobileXr && urp.shadowCascadeCount > 2)
                {
                    AddGlobalIssue(report, IssueSeverity.Warning, IssueCategory.UrpLighting,
                        "High Shadow Cascade Count for Mobile XR",
                        $"URP Asset '{urp.name}' uses {urp.shadowCascadeCount} shadow cascades, multiplying vertex shadow passes on Quest.",
                        "Reduce Shadow Cascades to 1 or 2 on the mobile/Quest URP asset.",
                        1.4f);
                }

                if (isMobileXr && urp.msaaSampleCount < 4)
                {
                    AddGlobalIssue(report, IssueSeverity.Warning, IssueCategory.XrComfort,
                        "Low MSAA Setting for Meta Quest",
                        $"URP Asset '{urp.name}' uses {urp.msaaSampleCount}x MSAA. Meta Quest recommends 4x MSAA to prevent shimmer/aliasing discomfort.",
                        "Set Anti Aliasing (MSAA) to 4x on Quest URP Asset.",
                        0.4f);
                }

                if (isMobileXr && urp.supportsHDR)
                {
                    AddGlobalIssue(report, IssueSeverity.Warning, IssueCategory.UrpLighting,
                        "HDR Render Target Overhead on Quest",
                        $"URP Asset '{urp.name}' has HDR enabled, doubling color buffer bandwidth on mobile tile memory.",
                        "Disable HDR for Quest builds unless specifically required for bloom calibration.",
                        1.2f);
                }
            }
            else
            {
                AddGlobalIssue(report, IssueSeverity.Critical, IssueCategory.UrpLighting,
                    "No Active URP Pipeline Asset",
                    "GraphicsSettings.currentRenderPipeline is not a UniversalRenderPipelineAsset.",
                    "Assign your URP Asset in Project Settings > Graphics.",
                    0f);
            }
        }

        private static void AuditXrComfortAndBudget(
            GameObject[] roots,
            TargetPlatformProfile profile,
            SpectraAuditReport report,
            Dictionary<int, SceneObjectTelemetry> telemetryMap)
        {
            bool isMobileXr = profile != TargetPlatformProfile.DesktopURP_60Hz;
            Camera mainCam = null;

            foreach (GameObject root in roots)
            {
                foreach (Camera cam in root.GetComponentsInChildren<Camera>(true))
                {
                    if (!cam.gameObject.activeInHierarchy || !cam.enabled) continue;
                    if (cam.CompareTag("MainCamera") || mainCam == null) mainCam = cam;

                    SceneObjectTelemetry tel = GetOrCreateTelemetry(telemetryMap, cam.gameObject, "Camera");
                    tel.center = cam.transform.position;
                    tel.size = new Vector3(0.5f, 0.5f, 0.8f);

                    if (cam.nearClipPlane < 0.03f)
                    {
                        AddIssue(report, tel, IssueSeverity.Warning, IssueCategory.XrComfort,
                            "Aggressive Camera Near Clip Plane (Z-Fighting Risk)",
                            $"Camera '{cam.name}' nearClipPlane is {cam.nearClipPlane:F3}m, reducing depth precision and causing surface shimmer in VR.",
                            "Increase nearClipPlane to at least 0.05m.",
                            0.1f, "fix_camera_near_clip", "Set Near Clip = 0.05");
                    }

                    if (isMobileXr && cam.allowHDR)
                    {
                        AddIssue(report, tel, IssueSeverity.Info, IssueCategory.XrComfort,
                            "Camera AllowHDR Override",
                            $"Camera '{cam.name}' allows HDR rendering, increasing tile resolve bandwidth on Quest.",
                            "Turn off HDR on Quest XR cameras if unused.",
                            0.25f);
                    }
                }
            }

            if (mainCam == null)
            {
                AddGlobalIssue(report, IssueSeverity.Critical, IssueCategory.XrComfort,
                    "No Active Main Camera Found",
                    "The scene has no enabled Camera, so builds will render black.",
                    "Add an active Main Camera or XR Origin Camera.",
                    0f);
            }

            // Check Single-Pass Instanced Stereo for VR
            if (isMobileXr && PlayerSettings.stereoRenderingPath != StereoRenderingPath.Instancing)
            {
                AddGlobalIssue(report, IssueSeverity.Critical, IssueCategory.XrComfort,
                    "Stereo Rendering Not Set to Single-Pass Instanced",
                    $"PlayerSettings.stereoRenderingPath is '{PlayerSettings.stereoRenderingPath}', effectively doubling scene draw calls for left/right eyes.",
                    "Switch Stereo Rendering Mode to 'Single Pass Instanced' in XR Plug-in Management / Player Settings.",
                    3.2f);
            }
        }

        private static void FinalizeReportMetrics(
            SpectraAuditReport report,
            Dictionary<int, SceneObjectTelemetry> telemetryMap,
            TargetPlatformProfile profile)
        {
            bool isMobileXr = profile != TargetPlatformProfile.DesktopURP_60Hz;

            // Estimate realistic Quest CPU & GPU frame times from audited telemetry
            float baseCpuMs = isMobileXr ? 2.4f : 1.5f;
            float drawCallMs = report.budget.totalDrawCalls * (isMobileXr ? 0.055f : 0.012f);
            float colliderMs = report.budget.totalColliders * 0.015f + report.budget.brokenColliders * 0.12f;
            float cpuMs = baseCpuMs + drawCallMs + colliderMs;

            float baseGpuMs = isMobileXr ? 3.0f : 2.0f;
            float triMs = (report.budget.totalTriangles / 100000f) * (isMobileXr ? 2.8f : 0.6f);
            float shadowMs = report.budget.realtimeShadowLights * (isMobileXr ? 2.4f : 0.8f);
            float nonSrpPenalty = report.budget.nonSrpBatcherMaterials * 0.35f;
            float gpuMs = baseGpuMs + triMs + shadowMs + nonSrpPenalty;

            float totalMs = Mathf.Max(cpuMs, gpuMs) + Mathf.Min(cpuMs, gpuMs) * 0.25f;
            report.budget.estimatedCpuMs = (float)Math.Round(cpuMs, 2);
            report.budget.estimatedGpuMs = (float)Math.Round(gpuMs, 2);
            report.budget.estimatedTotalMs = (float)Math.Round(totalMs, 2);
            report.budget.estimatedFps = (float)Math.Round(Mathf.Clamp(1000f / Mathf.Max(1f, totalMs), 10f, 120f), 1);
            report.budget.meetsTargetFps = report.budget.estimatedTotalMs <= report.budget.targetFrameTimeMs;

            if (!report.budget.meetsTargetFps && isMobileXr)
            {
                AddGlobalIssue(report, IssueSeverity.Critical, IssueCategory.XrComfort,
                    $"Meta Quest Frame Budget Violation (<{report.budget.targetFps:0} FPS)",
                    $"Estimated frame time is {report.budget.estimatedTotalMs:F2} ms (~{report.budget.estimatedFps:F0} FPS), exceeding the {report.budget.targetFrameTimeMs:F2} ms target.",
                    "Resolve Critical draw-call, non-SRP shader, and realtime shadow light issues to avoid ASW reprojection/nausea.",
                    report.budget.estimatedTotalMs - report.budget.targetFrameTimeMs);
            }

            // Compute Health Score
            int penalty = report.budget.criticalCount * 14 + report.budget.warningCount * 5 + report.budget.infoCount * 1;
            report.healthScore = Mathf.Clamp(100 - penalty, 0, 100);

            report.sceneObjects.AddRange(telemetryMap.Values);
        }

        private static SceneObjectTelemetry GetOrCreateTelemetry(
            Dictionary<int, SceneObjectTelemetry> map,
            GameObject go,
            string kind)
        {
            int id = go.GetInstanceID();
            if (!map.TryGetValue(id, out SceneObjectTelemetry tel))
            {
                tel = new SceneObjectTelemetry
                {
                    instanceId = id,
                    name = go.name,
                    hierarchyPath = GetHierarchyPath(go.transform),
                    kind = kind,
                    center = go.transform.position,
                    size = Vector3.one * 0.5f,
                    maxSeverity = "None"
                };
                map[id] = tel;
            }
            return tel;
        }

        private static void AddIssue(
            SpectraAuditReport report,
            SceneObjectTelemetry tel,
            IssueSeverity severity,
            IssueCategory category,
            string title,
            string description,
            string recommendation,
            float impactMs,
            string fixAction = "",
            string fixLabel = "")
        {
            string id = $"ISS-{report.issues.Count + 1:000}";
            AuditIssue issue = new AuditIssue
            {
                id = id,
                severity = severity.ToString(),
                category = category.ToString(),
                title = title,
                description = description,
                recommendation = recommendation,
                objectName = tel.name,
                hierarchyPath = tel.hierarchyPath,
                objectInstanceId = tel.instanceId,
                worldPosition = tel.center,
                estimatedImpactMs = (float)Math.Round(impactMs, 2),
                fixAction = fixAction,
                fixLabel = fixLabel
            };

            report.issues.Add(issue);
            tel.issueIds.Add(id);
            UpdateSeverityCounters(report, severity);

            if (SeverityRank(severity.ToString()) > SeverityRank(tel.maxSeverity))
            {
                tel.maxSeverity = severity.ToString();
            }
        }

        private static void AddGlobalIssue(
            SpectraAuditReport report,
            IssueSeverity severity,
            IssueCategory category,
            string title,
            string description,
            string recommendation,
            float impactMs)
        {
            AuditIssue issue = new AuditIssue
            {
                id = $"ISS-{report.issues.Count + 1:000}",
                severity = severity.ToString(),
                category = category.ToString(),
                title = title,
                description = description,
                recommendation = recommendation,
                objectName = "Scene / Project Settings",
                hierarchyPath = "<Global>",
                objectInstanceId = 0,
                worldPosition = Vector3.zero,
                estimatedImpactMs = (float)Math.Round(impactMs, 2),
                fixAction = string.Empty,
                fixLabel = string.Empty
            };

            report.issues.Add(issue);
            UpdateSeverityCounters(report, severity);
        }

        private static void UpdateSeverityCounters(SpectraAuditReport report, IssueSeverity severity)
        {
            switch (severity)
            {
                case IssueSeverity.Critical: report.budget.criticalCount++; break;
                case IssueSeverity.Warning: report.budget.warningCount++; break;
                default: report.budget.infoCount++; break;
            }
        }

        private static int SeverityRank(string severity)
        {
            switch (severity)
            {
                case "Critical": return 3;
                case "Warning": return 2;
                case "Info": return 1;
                default: return 0;
            }
        }

        private static string GetHierarchyPath(Transform t)
        {
            string path = t.name;
            while (t.parent != null)
            {
                t = t.parent;
                path = t.name + "/" + path;
            }
            return path;
        }
    }
}
