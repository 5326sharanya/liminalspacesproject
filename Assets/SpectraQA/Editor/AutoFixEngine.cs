using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace SpectraQA.Editor
{
    /// <summary>
    /// Executes Undo-registered automated fixes for common Unity QA discrepancies.
    /// </summary>
    public static class AutoFixEngine
    {
        public static bool ApplyFix(AuditIssue issue)
        {
            if (issue == null || string.IsNullOrEmpty(issue.fixAction) || issue.objectInstanceId == 0)
                return false;

            UnityEngine.Object obj = EditorUtility.EntityIdToObject(issue.objectInstanceId);
            GameObject go = obj as GameObject;
            if (go == null)
            {
                Debug.LogWarning($"[SpectraQA] Target object for fix '{issue.title}' could not be resolved.");
                return false;
            }

            bool applied = false;

            switch (issue.fixAction)
            {
                case "enable_gpu_instancing":
                    applied = EnableGpuInstancing(go);
                    break;
                case "set_collider_convex":
                    applied = SetColliderConvex(go);
                    break;
                case "bake_light":
                    applied = SetLightBaked(go);
                    break;
                case "fix_camera_near_clip":
                    applied = FixCameraNearClip(go);
                    break;
                case "fix_collider_scale":
                    applied = FixColliderScale(go);
                    break;
                case "upgrade_legacy_shader":
                    applied = UpgradeLegacyMaterials(go);
                    break;
                case "add_box_collider":
                    applied = AddBoxCollider(go);
                    break;
            }

            if (applied)
            {
                EditorSceneManager.MarkSceneDirty(go.scene);
                Debug.Log($"[SpectraQA] Applied Auto-Fix '{issue.fixLabel}' on '{go.name}'.");
            }

            return applied;
        }

        private static bool EnableGpuInstancing(GameObject go)
        {
            Renderer rend = go.GetComponent<Renderer>();
            if (rend == null || rend.sharedMaterials == null) return false;
            bool changed = false;
            foreach (Material mat in rend.sharedMaterials)
            {
                if (mat != null && !mat.enableInstancing)
                {
                    Undo.RecordObject(mat, "Enable GPU Instancing");
                    mat.enableInstancing = true;
                    EditorUtility.SetDirty(mat);
                    changed = true;
                }
            }
            return changed;
        }

        private static bool SetColliderConvex(GameObject go)
        {
            MeshCollider mc = go.GetComponent<MeshCollider>();
            if (mc == null) return false;
            Undo.RecordObject(mc, "Set MeshCollider Convex");
            mc.convex = true;
            return true;
        }

        private static bool SetLightBaked(GameObject go)
        {
            Light l = go.GetComponent<Light>();
            if (l == null) return false;
            Undo.RecordObject(l, "Set Light Mode to Baked");
            l.lightmapBakeType = LightmapBakeType.Baked;
            l.shadows = LightShadows.None;
            return true;
        }

        private static bool FixCameraNearClip(GameObject go)
        {
            Camera cam = go.GetComponent<Camera>();
            if (cam == null) return false;
            Undo.RecordObject(cam, "Fix Camera Near Clip");
            cam.nearClipPlane = 0.05f;
            return true;
        }

        private static bool FixColliderScale(GameObject go)
        {
            Undo.RecordObject(go.transform, "Normalize Scale");
            Vector3 s = go.transform.localScale;
            go.transform.localScale = new Vector3(
                Mathf.Max(0.05f, Mathf.Abs(s.x)),
                Mathf.Max(0.05f, Mathf.Abs(s.y)),
                Mathf.Max(0.05f, Mathf.Abs(s.z))
            );
            return true;
        }

        private static bool UpgradeLegacyMaterials(GameObject go)
        {
            Renderer rend = go.GetComponent<Renderer>();
            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
            if (rend == null || urpLit == null) return false;

            Material[] shared = rend.sharedMaterials;
            bool changed = false;

            for (int i = 0; i < shared.Length; i++)
            {
                Material mat = shared[i];
                if (mat == null) continue;
                string shName = mat.shader != null ? mat.shader.name : string.Empty;
                if (shName == "Standard" || shName == "Standard (Specular setup)" || shName.StartsWith("Legacy Shaders/") || shName.Contains("InternalErrorShader"))
                {
                    Undo.RecordObject(mat, "Convert Material to URP Lit");
                    Texture mainTex = mat.HasProperty("_MainTex") ? mat.GetTexture("_MainTex") : null;
                    Color col = mat.HasProperty("_Color") ? mat.GetColor("_Color") : Color.white;
                    mat.shader = urpLit;
                    if (mainTex != null && mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", mainTex);
                    if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", col);
                    EditorUtility.SetDirty(mat);
                    changed = true;
                }
            }

            return changed;
        }

        private static bool AddBoxCollider(GameObject go)
        {
            if (go.GetComponent<Collider>() != null) return false;
            Undo.AddComponent<BoxCollider>(go);
            return true;
        }
    }
}
