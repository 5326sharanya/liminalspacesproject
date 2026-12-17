using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace BlockchainGuide.Editor
{
    public static class WebGLAutoBuilder
    {
        [MenuItem("Tools/Build WebGL to docs/ (GitHub Pages)")]
        public static void BuildToDocs()
        {
            string outDir = Path.GetFullPath("docs");
            if (Directory.Exists(outDir))
                Directory.Delete(outDir, true);
            Directory.CreateDirectory(outDir);

            string[] scenes = EditorBuildSettings.scenes
                .Where(s => s.enabled)
                .Select(s => s.path)
                .ToArray();

            var options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = outDir,
                target = BuildTarget.WebGL,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result == BuildResult.Succeeded)
            {
                Debug.Log($"[WebGLAutoBuilder] WebGL build succeeded in {outDir} ({report.summary.totalSize / (1024f * 1024f):F1} MB). Commit & push docs/ to publish on GitHub Pages!");
                EditorUtility.RevealInFinder(Path.Combine(outDir, "index.html"));
            }
            else
            {
                Debug.LogError($"[WebGLAutoBuilder] WebGL build failed: {report.summary.result}");
            }
        }
    }
}
