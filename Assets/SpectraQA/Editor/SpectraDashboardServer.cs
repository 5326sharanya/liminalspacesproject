using System;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;
using UnityEditor;
using UnityEngine;

namespace SpectraQA.Editor
{
    /// <summary>
    /// Exports audit JSON/JS bundles and serves the WebGL SaaS Dashboard over localhost.
    /// </summary>
    public static class SpectraDashboardServer
    {
        private const int Port = 8742;
        private static HttpListener listener;
        private static Thread serverThread;
        private static bool isRunning;

        public static string DashboardDirectory => Path.GetFullPath("WebDashboard");
        public static string DashboardUrl => $"http://127.0.0.1:{Port}/index.html";

        public static string ExportReport(SpectraAuditReport report)
        {
            string dir = DashboardDirectory;
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            string json = JsonUtility.ToJson(report, true);
            string jsonPath = Path.Combine(dir, "latest-report.json");
            File.WriteAllText(jsonPath, json, Encoding.UTF8);

            // Also write a JS wrapper so opening index.html directly via file:// works cleanly
            string jsPath = Path.Combine(dir, "latest-report.js");
            File.WriteAllText(jsPath, "window.__SPECTRA_LATEST_REPORT__ = " + json + ";\n", Encoding.UTF8);

            Debug.Log($"[SpectraQA] Exported audit report ({report.issues.Count} issues, {report.sceneObjects.Count} objects) to '{jsonPath}'.");
            return jsonPath;
        }

        public static void LaunchDashboard(SpectraAuditReport report)
        {
            ExportReport(report);
            StartServerIfNeeded();

            if (isRunning)
            {
                Application.OpenURL(DashboardUrl);
            }
            else
            {
                string indexPath = Path.Combine(DashboardDirectory, "index.html");
                Application.OpenURL("file:///" + indexPath.Replace("\\", "/"));
            }
        }

        public static void StartServerIfNeeded()
        {
            if (isRunning && listener != null && listener.IsListening)
                return;

            try
            {
                listener = new HttpListener();
                listener.Prefixes.Add($"http://127.0.0.1:{Port}/");
                listener.Start();
                isRunning = true;

                serverThread = new Thread(ListenLoop) { IsBackground = true };
                serverThread.Start();

                AssemblyReloadEvents.beforeAssemblyReload -= StopServer;
                AssemblyReloadEvents.beforeAssemblyReload += StopServer;
                EditorApplication.quitting -= StopServer;
                EditorApplication.quitting += StopServer;
            }
            catch (Exception ex)
            {
                isRunning = false;
                Debug.LogWarning($"[SpectraQA] Local HTTP server fallback to file:// ({ex.Message}).");
            }
        }

        public static void StopServer()
        {
            isRunning = false;
            try
            {
                if (listener != null && listener.IsListening)
                {
                    listener.Stop();
                    listener.Close();
                }
            }
            catch
            {
                // Ignore shutdown exceptions on domain reload
            }
            listener = null;
        }

        private static void ListenLoop()
        {
            while (isRunning && listener != null && listener.IsListening)
            {
                try
                {
                    HttpListenerContext ctx = listener.GetContext();
                    HandleRequest(ctx);
                }
                catch
                {
                    if (!isRunning) break;
                }
            }
        }

        private static void HandleRequest(HttpListenerContext ctx)
        {
            string relPath = ctx.Request.Url.AbsolutePath.TrimStart('/');
            if (string.IsNullOrEmpty(relPath)) relPath = "index.html";

            string safePath = Path.GetFullPath(Path.Combine(DashboardDirectory, relPath));
            if (!safePath.StartsWith(DashboardDirectory, StringComparison.OrdinalIgnoreCase) || !File.Exists(safePath))
            {
                ctx.Response.StatusCode = 404;
                ctx.Response.Close();
                return;
            }

            byte[] bytes = File.ReadAllBytes(safePath);
            ctx.Response.ContentType = GetContentType(safePath);
            ctx.Response.AddHeader("Access-Control-Allow-Origin", "*");
            ctx.Response.ContentLength64 = bytes.Length;
            ctx.Response.OutputStream.Write(bytes, 0, bytes.Length);
            ctx.Response.Close();
        }

        private static string GetContentType(string path)
        {
            string ext = Path.GetExtension(path).ToLowerInvariant();
            switch (ext)
            {
                case ".html": return "text/html; charset=utf-8";
                case ".css": return "text/css; charset=utf-8";
                case ".js": return "application/javascript; charset=utf-8";
                case ".json": return "application/json; charset=utf-8";
                case ".png": return "image/png";
                case ".svg": return "image/svg+xml";
                default: return "application/octet-stream";
            }
        }
    }
}
