using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SpectraQA.Editor
{
    /// <summary>
    /// Generates an isolated test scene containing intentional draw-call, collider, lighting,
    /// shader, and XR comfort discrepancies so teams can test SpectraQA immediately.
    /// </summary>
    public static class SpectraBenchmarkSceneGenerator
    {
        private const string DemoScenePath = "Assets/SpectraQA/Demo/SpectraBenchmarkScene.unity";

        [MenuItem("Tools/Spectra QA/Create Discrepancy Demo Scene")]
        public static void CreateDiscrepancyDemoScene()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isPlaying)
            {
                Debug.LogWarning("[SpectraQA] Exit Play Mode before generating demo scene.");
                return;
            }

            string dir = Path.GetDirectoryName(DemoScenePath);
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // 1. Camera with aggressive nearClipPlane causing depth Z-fighting risk
            GameObject camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            camGo.transform.position = new Vector3(0f, 1.6f, -6f);
            camGo.transform.LookAt(Vector3.zero);
            Camera cam = camGo.AddComponent<Camera>();
            cam.nearClipPlane = 0.005f;
            camGo.AddComponent<AudioListener>();

            // 2. Floor missing collider
            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            floor.name = "Lab_Floor_NoCollider";
            floor.transform.localScale = new Vector3(2f, 1f, 2f);
            Object.DestroyImmediate(floor.GetComponent<Collider>());
            AssignUrpMat(floor, new Color(0.16f, 0.19f, 0.23f));

            // 3. Broken Physics Object: Non-Convex MeshCollider + Dynamic Rigidbody
            GameObject brokenCrate = GameObject.CreatePrimitive(PrimitiveType.Cube);
            brokenCrate.name = "Broken_NonConvex_PhysicsMesh";
            brokenCrate.transform.position = new Vector3(-2f, 1f, 0f);
            Object.DestroyImmediate(brokenCrate.GetComponent<BoxCollider>());
            MeshCollider mc = brokenCrate.AddComponent<MeshCollider>();
            mc.convex = false;
            brokenCrate.AddComponent<Rigidbody>();
            AssignUrpMat(brokenCrate, new Color(0.85f, 0.3f, 0.25f));

            // 4. Negative Scale Broken Collider
            GameObject negScale = GameObject.CreatePrimitive(PrimitiveType.Cube);
            negScale.name = "NegativeScale_WallCollider";
            negScale.transform.position = new Vector3(2.2f, 1f, 0.5f);
            negScale.transform.localScale = new Vector3(-1.5f, 2f, 0.4f);
            AssignUrpMat(negScale, new Color(0.35f, 0.5f, 0.7f));

            // 5. Legacy Standard Shader Object (pink in URP)
            GameObject pinkMesh = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            pinkMesh.name = "LegacyShader_PinkProp";
            pinkMesh.transform.position = new Vector3(0f, 1.1f, 0f);
            Shader stdShader = Shader.Find("Standard");
            if (stdShader != null)
            {
                pinkMesh.GetComponent<Renderer>().sharedMaterial = new Material(stdShader) { color = Color.cyan };
            }

            // 6. Unbatched cluster of transparent spheres (overdraw + draw-call spike)
            GameObject clusterRoot = new GameObject("Unbatched_Transparent_Cluster");
            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
            for (int i = 0; i < 18; i++)
            {
                GameObject s = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                s.name = $"Overdraw_Orb_{i:00}";
                s.transform.SetParent(clusterRoot.transform);
                s.transform.position = new Vector3(-3f + (i % 6) * 1.2f, 0.6f + (i / 6) * 1.1f, 2.5f);
                if (urpLit != null)
                {
                    Material m = new Material(urpLit);
                    m.color = new Color(0f, 0.85f, 1f, 0.35f);
                    m.SetFloat("_Surface", 1f);
                    m.renderQueue = 3000;
                    m.enableInstancing = false;
                    s.GetComponent<Renderer>().sharedMaterial = m;
                }
            }

            // 7. Multiple overlapping realtime shadow-casting lights (Quest GPU bottleneck)
            for (int i = 0; i < 3; i++)
            {
                GameObject lGo = new GameObject($"Realtime_Shadow_Light_{i + 1}");
                lGo.transform.position = new Vector3(-2.5f + i * 2.5f, 3.2f, -1f);
                Light l = lGo.AddComponent<Light>();
                l.type = LightType.Point;
                l.range = 8f;
                l.intensity = 4f;
                l.shadows = LightShadows.Soft;
                l.color = i == 1 ? new Color(0.2f, 0.85f, 1f) : new Color(1f, 0.55f, 0.25f);
            }

            EditorSceneManager.SaveScene(scene, DemoScenePath);
            Debug.Log($"[SpectraQA] Created QA Discrepancy Demo Scene at '{DemoScenePath}'.");
        }

        private static void AssignUrpMat(GameObject go, Color col)
        {
            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
            if (urpLit == null) return;
            Material m = new Material(urpLit) { color = col };
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", col);
            go.GetComponent<Renderer>().sharedMaterial = m;
        }
    }
}
