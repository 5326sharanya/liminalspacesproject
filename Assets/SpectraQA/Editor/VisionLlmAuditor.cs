using System;
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.Networking;

namespace SpectraQA.Editor
{
    public enum VisionLlmProvider
    {
        LocalHeuristicCV,
        GeminiVision,
        OpenAIVision
    }

    /// <summary>
    /// Captures multi-angle scene frames and runs local computer vision luminance/contrast checks
    /// plus optional Gemini or OpenAI Vision LLM inspection.
    /// </summary>
    public static class VisionLlmAuditor
    {
        private const int CaptureWidth = 640;
        private const int CaptureHeight = 360;

        public static void CaptureDiagnosticViews(SpectraAuditReport report)
        {
            report.visionCaptures.Clear();

            Camera cam = Camera.main;
            if (cam == null)
            {
                cam = UnityEngine.Object.FindFirstObjectByType<Camera>();
            }

            if (cam != null)
            {
                report.visionCaptures.Add(CaptureFromTransform("Main Camera View", cam.transform.position, cam.transform.rotation, cam.fieldOfView, cam.clearFlags, cam.backgroundColor));
            }

            // Capture an elevated isometric overview across scene bounds
            Bounds sceneBounds = ComputeSceneBounds(report);
            Vector3 isoOffset = new Vector3(sceneBounds.extents.magnitude * 0.9f + 2f, sceneBounds.extents.magnitude * 0.75f + 2.5f, -sceneBounds.extents.magnitude * 0.9f - 2f);
            Vector3 isoPos = sceneBounds.center + isoOffset;
            Quaternion isoRot = Quaternion.LookRotation((sceneBounds.center - isoPos).normalized, Vector3.up);
            report.visionCaptures.Add(CaptureFromTransform("Isometric Scene Overview", isoPos, isoRot, 60f, CameraClearFlags.SolidColor, new Color(0.08f, 0.09f, 0.12f, 1f)));

            RunLocalHeuristicVisionAnalysis(report);
        }

        private static VisionCapture CaptureFromTransform(
            string label,
            Vector3 pos,
            Quaternion rot,
            float fov,
            CameraClearFlags clearFlags,
            Color bgColor)
        {
            GameObject tempGo = new GameObject("SpectraQA_TempCaptureCam");
            tempGo.hideFlags = HideFlags.HideAndDontSave;
            tempGo.transform.SetPositionAndRotation(pos, rot);

            Camera tempCam = tempGo.AddComponent<Camera>();
            tempCam.fieldOfView = fov;
            tempCam.nearClipPlane = 0.05f;
            tempCam.farClipPlane = 200f;
            tempCam.clearFlags = clearFlags;
            tempCam.backgroundColor = bgColor;

            RenderTexture rt = new RenderTexture(CaptureWidth, CaptureHeight, 24, RenderTextureFormat.ARGB32);
            tempCam.targetTexture = rt;
            RenderTexture prevActive = RenderTexture.active;
            RenderTexture.active = rt;

            tempCam.Render();

            Texture2D tex = new Texture2D(CaptureWidth, CaptureHeight, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, CaptureWidth, CaptureHeight), 0, 0);
            tex.Apply();

            Color32[] pixels = tex.GetPixels32();
            float sumLum = 0f;
            int blown = 0;
            int crushed = 0;
            int edgeHits = 0;

            for (int y = 0; y < CaptureHeight; y++)
            {
                for (int x = 0; x < CaptureWidth; x++)
                {
                    int idx = y * CaptureWidth + x;
                    Color32 c = pixels[idx];
                    float lum = (0.2126f * c.r + 0.7152f * c.g + 0.0722f * c.b) / 255f;
                    sumLum += lum;
                    if (lum > 0.94f) blown++;
                    if (lum < 0.04f) crushed++;

                    if (x + 1 < CaptureWidth)
                    {
                        Color32 nr = pixels[idx + 1];
                        float nLum = (0.2126f * nr.r + 0.7152f * nr.g + 0.0722f * nr.b) / 255f;
                        if (Mathf.Abs(lum - nLum) > 0.14f) edgeHits++;
                    }
                }
            }

            float totalPx = pixels.Length;
            byte[] png = tex.EncodeToPNG();
            string base64 = Convert.ToBase64String(png);

            RenderTexture.active = prevActive;
            tempCam.targetTexture = null;
            UnityEngine.Object.DestroyImmediate(rt);
            UnityEngine.Object.DestroyImmediate(tex);
            UnityEngine.Object.DestroyImmediate(tempGo);

            return new VisionCapture
            {
                label = label,
                cameraPosition = pos,
                meanLuminance = (float)Math.Round(sumLum / totalPx, 3),
                blownHighlightPct = (float)Math.Round((blown / totalPx) * 100f, 1),
                crushedShadowPct = (float)Math.Round((crushed / totalPx) * 100f, 1),
                edgeDensity = (float)Math.Round((edgeHits / totalPx) * 100f, 1),
                imageBase64 = base64
            };
        }

        private static Bounds ComputeSceneBounds(SpectraAuditReport report)
        {
            if (report.sceneObjects.Count == 0)
            {
                return new Bounds(Vector3.zero, Vector3.one * 6f);
            }

            Bounds b = new Bounds(report.sceneObjects[0].center, report.sceneObjects[0].size);
            foreach (SceneObjectTelemetry obj in report.sceneObjects)
            {
                b.Encapsulate(new Bounds(obj.center, obj.size));
            }
            return b;
        }

        private static void RunLocalHeuristicVisionAnalysis(SpectraAuditReport report)
        {
            VisionAuditResult res = new VisionAuditResult
            {
                provider = "LocalHeuristicCV",
                visualComfortScore = 88f
            };

            if (report.visionCaptures.Count == 0)
            {
                res.summary = "No active cameras found to evaluate visual comfort.";
                res.visualComfortScore = 40f;
                report.visionAudit = res;
                return;
            }

            VisionCapture primary = report.visionCaptures[0];

            if (primary.blownHighlightPct > 18f)
            {
                res.visualComfortScore -= 18f;
                res.findings.Add($"Overexposed Highlights ({primary.blownHighlightPct:F1}% pixels >94% luminance): excessive bloom/emission can cause XR eye fatigue.");
            }
            else
            {
                res.findings.Add($"Highlight Control Healthy ({primary.blownHighlightPct:F1}% clipped whites in primary view).");
            }

            if (primary.crushedShadowPct > 45f)
            {
                res.visualComfortScore -= 14f;
                res.findings.Add($"Dark/Crushed Scene Regions ({primary.crushedShadowPct:F1}% pixels <4% luminance): add fill lights or LightProbes for spatial legibility.");
            }
            else
            {
                res.findings.Add($"Shadow Fill Balanced ({primary.crushedShadowPct:F1}% deep shadows, mean luminance {primary.meanLuminance:F2}).");
            }

            if (primary.edgeDensity > 12f)
            {
                res.visualComfortScore -= 10f;
                res.findings.Add($"High-Frequency Visual Clutter ({primary.edgeDensity:F1}% edge contrast): potential VR specular aliasing shimmer; verify 4x MSAA.");
            }
            else
            {
                res.findings.Add($"Clean Spatial Contrast ({primary.edgeDensity:F1}% edge density) suitable for HMD optics.");
            }

            res.visualComfortScore = Mathf.Clamp(res.visualComfortScore, 0f, 100f);
            res.summary = $"Local CV analyzed {report.visionCaptures.Count} view(s): mean luminance {primary.meanLuminance:F2}, visual comfort {res.visualComfortScore:F0}/100.";
            report.visionAudit = res;
        }

        public static void RunExternalVisionLlmAsync(
            SpectraAuditReport report,
            VisionLlmProvider provider,
            string apiKey,
            Action<bool, string> onComplete)
        {
            if (provider == VisionLlmProvider.LocalHeuristicCV || string.IsNullOrWhiteSpace(apiKey))
            {
                RunLocalHeuristicVisionAnalysis(report);
                onComplete?.Invoke(true, "Completed offline Local Heuristic CV analysis.");
                return;
            }

            if (report.visionCaptures.Count == 0)
            {
                CaptureDiagnosticViews(report);
            }

            string promptText = BuildPrompt(report);
            string base64Img = report.visionCaptures[0].imageBase64;

            if (provider == VisionLlmProvider.GeminiVision)
            {
                SendGeminiRequest(report, apiKey.Trim(), promptText, base64Img, onComplete);
            }
            else
            {
                SendOpenAiRequest(report, apiKey.Trim(), promptText, base64Img, onComplete);
            }
        }

        private static string BuildPrompt(SpectraAuditReport report)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("You are SpectraQA, an automated Unity/XR 3D QA auditor.");
            sb.AppendLine($"Scene: {report.sceneName} | Target: {report.targetProfile} | Est. FPS: {report.budget.estimatedFps} | DrawCalls: {report.budget.totalDrawCalls} | Critical Issues: {report.budget.criticalCount}.");
            sb.AppendLine("Inspect the attached scene render for visual discrepancies, floating geometry, magenta/error shaders, harsh lighting contrast, or XR comfort risks. Give 3 concise bullet findings.");
            return sb.ToString();
        }

        private static void SendGeminiRequest(
            SpectraAuditReport report,
            string apiKey,
            string prompt,
            string base64Png,
            Action<bool, string> onComplete)
        {
            string url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={UnityWebRequest.EscapeURL(apiKey)}";
            string safePrompt = EscapeJson(prompt);
            string body = "{\"contents\":[{\"parts\":[{\"text\":\"" + safePrompt + "\"},{\"inline_data\":{\"mime_type\":\"image/png\",\"data\":\"" + base64Png + "\"}}]}]}";

            UnityWebRequest req = new UnityWebRequest(url, "POST");
            req.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(body));
            req.downloadHandler = new DownloadHandlerBuffer();
            req.SetRequestHeader("Content-Type", "application/json");

            var op = req.SendWebRequest();
            op.completed += _ =>
            {
                bool ok = req.result == UnityWebRequest.Result.Success;
                string responseText = req.downloadHandler.text;
                string err = req.error;
                req.Dispose();

                if (!ok)
                {
                    onComplete?.Invoke(false, $"Gemini API failed: {err}");
                    return;
                }

                report.visionAudit.provider = "GeminiVision";
                report.visionAudit.summary = "Gemini 2.5 Flash Vision QA completed.";
                report.visionAudit.findings.Insert(0, ExtractSnippet(responseText, 480));
                onComplete?.Invoke(true, "Gemini Vision QA complete.");
            };
        }

        private static void SendOpenAiRequest(
            SpectraAuditReport report,
            string apiKey,
            string prompt,
            string base64Png,
            Action<bool, string> onComplete)
        {
            string url = "https://api.openai.com/v1/chat/completions";
            string safePrompt = EscapeJson(prompt);
            string body = "{\"model\":\"gpt-4o-mini\",\"messages\":[{\"role\":\"user\",\"content\":[{\"type\":\"text\",\"text\":\"" + safePrompt + "\"},{\"type\":\"image_url\",\"image_url\":{\"url\":\"data:image/png;base64," + base64Png + "\"}}]}],\"max_tokens\":300}";

            UnityWebRequest req = new UnityWebRequest(url, "POST");
            req.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(body));
            req.downloadHandler = new DownloadHandlerBuffer();
            req.SetRequestHeader("Content-Type", "application/json");
            req.SetRequestHeader("Authorization", "Bearer " + apiKey);

            var op = req.SendWebRequest();
            op.completed += _ =>
            {
                bool ok = req.result == UnityWebRequest.Result.Success;
                string responseText = req.downloadHandler.text;
                string err = req.error;
                req.Dispose();

                if (!ok)
                {
                    onComplete?.Invoke(false, $"OpenAI Vision API failed: {err}");
                    return;
                }

                report.visionAudit.provider = "OpenAIVision";
                report.visionAudit.summary = "OpenAI Vision QA completed.";
                report.visionAudit.findings.Insert(0, ExtractSnippet(responseText, 480));
                onComplete?.Invoke(true, "OpenAI Vision QA complete.");
            };
        }

        private static string EscapeJson(string s)
        {
            return s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r", "").Replace("\n", "\\n");
        }

        private static string ExtractSnippet(string rawJson, int maxLen)
        {
            if (string.IsNullOrEmpty(rawJson)) return "Empty response.";
            string clean = rawJson.Replace("\\n", " ").Replace("\r", " ").Replace("\n", " ");
            return clean.Length > maxLen ? clean.Substring(0, maxLen) + "..." : clean;
        }
    }
}
