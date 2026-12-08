using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SpectraQA.Editor
{
    /// <summary>
    /// Dockable Unity EditorWindow for VR Spectra: 3D Scene & Asset Discrepancy Auditor.
    /// </summary>
    public class SpectraAuditorWindow : EditorWindow
    {
        private const string PrefApiKey = "SpectraQA_VisionApiKey";
        private const string PrefProvider = "SpectraQA_VisionProvider";
        private const string PrefProfile = "SpectraQA_TargetProfile";

        private TargetPlatformProfile targetProfile = TargetPlatformProfile.MetaQuest3_72Hz;
        private VisionLlmProvider visionProvider = VisionLlmProvider.LocalHeuristicCV;
        private string apiKey = string.Empty;

        private SpectraAuditReport currentReport;
        private int selectedCategoryTab = 0;
        private readonly string[] categoryTabs = { "All", "DrawCalls", "Colliders", "UrpLighting", "XrComfort", "VisionAI" };
        private Vector2 scrollPos;
        private string statusBanner = "Ready. Click 'Run Full QA Audit' to inspect the active scene.";

        [MenuItem("Window/Spectra QA/Scene & Asset Auditor")]
        public static void ShowWindow()
        {
            SpectraAuditorWindow win = GetWindow<SpectraAuditorWindow>("Spectra QA Auditor");
            win.minSize = new Vector2(540f, 520f);
        }

        private void OnEnable()
        {
            apiKey = EditorPrefs.GetString(PrefApiKey, string.Empty);
            visionProvider = (VisionLlmProvider)EditorPrefs.GetInt(PrefProvider, 0);
            targetProfile = (TargetPlatformProfile)EditorPrefs.GetInt(PrefProfile, (int)TargetPlatformProfile.MetaQuest3_72Hz);
        }

        private void OnGUI()
        {
            DrawHeaderBar();
            DrawControlToolbar();
            DrawKpiSummary();
            DrawCategoryTabs();
            DrawIssuesList();
            DrawFooterStatus();
        }

        private void DrawHeaderBar()
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.BeginHorizontal();
            GUIStyle titleStyle = new GUIStyle(EditorStyles.boldLabel) { fontSize = 15 };
            GUILayout.Label("VR SPECTRA // 3D Scene & Asset Discrepancy Auditor", titleStyle);
            GUILayout.FlexibleSpace();
            GUILayout.Label("Unity URP + XR QA", EditorStyles.miniLabel);
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            TargetPlatformProfile nextProfile = (TargetPlatformProfile)EditorGUILayout.EnumPopup("Target Platform", targetProfile);
            if (nextProfile != targetProfile)
            {
                targetProfile = nextProfile;
                EditorPrefs.SetInt(PrefProfile, (int)targetProfile);
            }

            VisionLlmProvider nextProvider = (VisionLlmProvider)EditorGUILayout.EnumPopup("Vision QA Engine", visionProvider);
            if (nextProvider != visionProvider)
            {
                visionProvider = nextProvider;
                EditorPrefs.SetInt(PrefProvider, (int)visionProvider);
            }
            EditorGUILayout.EndHorizontal();

            if (visionProvider != VisionLlmProvider.LocalHeuristicCV)
            {
                string nextKey = EditorGUILayout.PasswordField("Vision API Key (Local Only)", apiKey);
                if (nextKey != apiKey)
                {
                    apiKey = nextKey;
                    EditorPrefs.SetString(PrefApiKey, apiKey);
                }
            }

            EditorGUILayout.EndVertical();
        }

        private void DrawControlToolbar()
        {
            EditorGUILayout.BeginHorizontal();

            if (GUILayout.Button("Run Full QA Audit", GUILayout.Height(30)))
            {
                RunFullAudit();
            }

            if (GUILayout.Button("Export & Open WebGL Dashboard", GUILayout.Height(30)))
            {
                if (currentReport == null) RunFullAudit();
                SpectraDashboardServer.LaunchDashboard(currentReport);
                statusBanner = $"WebGL Dashboard launched at {SpectraDashboardServer.DashboardUrl}";
            }

            if (GUILayout.Button("Demo Test Scene", GUILayout.Width(130), GUILayout.Height(30)))
            {
                SpectraBenchmarkSceneGenerator.CreateDiscrepancyDemoScene();
                RunFullAudit();
            }

            EditorGUILayout.EndHorizontal();
            EditorGUILayout.Space(4);
        }

        private void DrawKpiSummary()
        {
            if (currentReport == null) return;

            PerformanceBudget b = currentReport.budget;
            EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);

            DrawMetricCell("Health Score", $"{currentReport.healthScore}/100", currentReport.healthScore >= 80 ? Color.green : (currentReport.healthScore >= 50 ? Color.yellow : new Color(1f, 0.35f, 0.35f)));
            DrawMetricCell($"Est. FPS ({b.targetFps:0}Hz)", $"{b.estimatedFps:F0} FPS ({b.estimatedTotalMs:F1}ms)", b.meetsTargetFps ? Color.cyan : new Color(1f, 0.35f, 0.35f));
            DrawMetricCell("Draw Calls", $"{b.totalDrawCalls}", b.totalDrawCalls > 120 ? Color.yellow : Color.white);
            DrawMetricCell("Triangles", $"{b.totalTriangles:N0}", Color.white);
            DrawMetricCell("Critical / Warn", $"{b.criticalCount} / {b.warningCount}", b.criticalCount > 0 ? new Color(1f, 0.35f, 0.35f) : Color.white);

            EditorGUILayout.EndHorizontal();

            if (currentReport.visionAudit != null && !string.IsNullOrEmpty(currentReport.visionAudit.summary))
            {
                EditorGUILayout.HelpBox($"[Vision QA - {currentReport.visionAudit.provider}] {currentReport.visionAudit.summary}", MessageType.Info);
            }
        }

        private void DrawMetricCell(string label, string value, Color color)
        {
            EditorGUILayout.BeginVertical();
            GUILayout.Label(label, EditorStyles.miniLabel);
            Color prev = GUI.contentColor;
            GUI.contentColor = color;
            GUILayout.Label(value, EditorStyles.boldLabel);
            GUI.contentColor = prev;
            EditorGUILayout.EndVertical();
        }

        private void DrawCategoryTabs()
        {
            selectedCategoryTab = GUILayout.Toolbar(selectedCategoryTab, categoryTabs);
            EditorGUILayout.Space(4);
        }

        private void DrawIssuesList()
        {
            scrollPos = EditorGUILayout.BeginScrollView(scrollPos);

            if (currentReport == null)
            {
                EditorGUILayout.HelpBox("No audit executed yet. Open any scene and click 'Run Full QA Audit' (or 'Demo Test Scene' to test sample discrepancies).", MessageType.None);
                EditorGUILayout.EndScrollView();
                return;
            }

            string filterCat = categoryTabs[selectedCategoryTab];
            List<AuditIssue> filtered = new List<AuditIssue>();
            foreach (AuditIssue iss in currentReport.issues)
            {
                if (filterCat == "All" || iss.category == filterCat)
                    filtered.Add(iss);
            }

            if (filterCat == "VisionAI" && currentReport.visionAudit != null)
            {
                foreach (string f in currentReport.visionAudit.findings)
                {
                    EditorGUILayout.HelpBox(f, MessageType.Info);
                }
            }

            foreach (AuditIssue iss in filtered)
            {
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.BeginHorizontal();

                Color prev = GUI.contentColor;
                GUI.contentColor = iss.severity == "Critical" ? new Color(1f, 0.38f, 0.38f) :
                                   (iss.severity == "Warning" ? new Color(1f, 0.8f, 0.25f) : Color.cyan);
                GUILayout.Label($"[{iss.severity.ToUpperInvariant()}] {iss.title}", EditorStyles.boldLabel);
                GUI.contentColor = prev;

                GUILayout.FlexibleSpace();
                GUILayout.Label($"{iss.category}  |  +{iss.estimatedImpactMs:F2} ms", EditorStyles.miniLabel);
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.LabelField(iss.description, EditorStyles.wordWrappedLabel);
                EditorGUILayout.LabelField("Fix: " + iss.recommendation, EditorStyles.wordWrappedMiniLabel);

                EditorGUILayout.BeginHorizontal();
                GUILayout.Label($"Object: {iss.hierarchyPath}", EditorStyles.miniLabel);
                GUILayout.FlexibleSpace();

                if (iss.objectInstanceId != 0 && GUILayout.Button("Select", GUILayout.Width(64)))
                {
                    UnityEngine.Object obj = EditorUtility.EntityIdToObject(iss.objectInstanceId);
                    if (obj != null)
                    {
                        Selection.activeObject = obj;
                        EditorGUIUtility.PingObject(obj);
                    }
                }

                if (!string.IsNullOrEmpty(iss.fixAction) && GUILayout.Button(iss.fixLabel, GUILayout.Width(130)))
                {
                    if (AutoFixEngine.ApplyFix(iss))
                    {
                        RunFullAudit();
                        GUIUtility.ExitGUI();
                    }
                }

                EditorGUILayout.EndHorizontal();
                EditorGUILayout.EndVertical();
            }

            EditorGUILayout.EndScrollView();
        }

        private void DrawFooterStatus()
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
            GUILayout.Label(statusBanner, EditorStyles.miniLabel);
            EditorGUILayout.EndHorizontal();
        }

        private void RunFullAudit()
        {
            Scene scene = SceneManager.GetActiveScene();
            currentReport = SceneAnalyzers.RunFullAudit(scene, targetProfile);
            VisionLlmAuditor.CaptureDiagnosticViews(currentReport);
            SpectraDashboardServer.ExportReport(currentReport);
            statusBanner = $"Audited '{currentReport.sceneName}': Health {currentReport.healthScore}/100, {currentReport.issues.Count} issues, Est. {currentReport.budget.estimatedFps:F0} FPS.";

            if (visionProvider != VisionLlmProvider.LocalHeuristicCV && !string.IsNullOrWhiteSpace(apiKey))
            {
                statusBanner = "Running external Vision LLM inspection...";
                VisionLlmAuditor.RunExternalVisionLlmAsync(currentReport, visionProvider, apiKey, (ok, msg) =>
                {
                    SpectraDashboardServer.ExportReport(currentReport);
                    statusBanner = msg;
                    Repaint();
                });
            }
        }
    }
}
