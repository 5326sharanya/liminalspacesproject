using System;
using System.Collections.Generic;
using UnityEngine;

namespace SpectraQA.Editor
{
    public enum TargetPlatformProfile
    {
        MetaQuest2_72Hz,
        MetaQuest3_72Hz,
        MetaQuest3_90Hz,
        DesktopURP_60Hz
    }

    public enum IssueSeverity
    {
        Info = 0,
        Warning = 1,
        Critical = 2
    }

    public enum IssueCategory
    {
        DrawCalls,
        Colliders,
        UrpLighting,
        XrComfort,
        VisionAI
    }

    [Serializable]
    public class SpectraAuditReport
    {
        public string reportId;
        public string generatedAtUtc;
        public string engine;
        public string unityVersion;
        public string projectName;
        public string sceneName;
        public string scenePath;
        public string targetProfile;
        public int healthScore;
        public PerformanceBudget budget = new PerformanceBudget();
        public List<AuditIssue> issues = new List<AuditIssue>();
        public List<SceneObjectTelemetry> sceneObjects = new List<SceneObjectTelemetry>();
        public List<VisionCapture> visionCaptures = new List<VisionCapture>();
        public VisionAuditResult visionAudit = new VisionAuditResult();
    }

    [Serializable]
    public class PerformanceBudget
    {
        public float targetFps;
        public float targetFrameTimeMs;
        public float estimatedCpuMs;
        public float estimatedGpuMs;
        public float estimatedTotalMs;
        public float estimatedFps;
        public int totalDrawCalls;
        public int totalTriangles;
        public int totalVertices;
        public int totalMaterials;
        public int nonSrpBatcherMaterials;
        public int realtimeShadowLights;
        public int totalLights;
        public int totalColliders;
        public int brokenColliders;
        public int criticalCount;
        public int warningCount;
        public int infoCount;
        public bool meetsTargetFps;
    }

    [Serializable]
    public class AuditIssue
    {
        public string id;
        public string severity;   // "Critical" | "Warning" | "Info"
        public string category;   // "DrawCalls" | "Colliders" | "UrpLighting" | "XrComfort" | "VisionAI"
        public string title;
        public string description;
        public string recommendation;
        public string objectName;
        public string hierarchyPath;
        public int objectInstanceId;
        public Vector3 worldPosition;
        public float estimatedImpactMs;
        public string fixAction;  // Empty if manual fix required
        public string fixLabel;
    }

    [Serializable]
    public class SceneObjectTelemetry
    {
        public int instanceId;
        public string name;
        public string hierarchyPath;
        public string kind; // "Mesh" | "Light" | "Camera" | "Collider"
        public Vector3 center;
        public Vector3 size;
        public int triangles;
        public int estimatedDrawCalls;
        public int materialCount;
        public bool hasCollider;
        public bool hasSrpBatcherShader;
        public string maxSeverity; // "None" | "Info" | "Warning" | "Critical"
        public List<string> issueIds = new List<string>();
    }

    [Serializable]
    public class VisionCapture
    {
        public string label;
        public Vector3 cameraPosition;
        public float meanLuminance;
        public float blownHighlightPct;
        public float crushedShadowPct;
        public float edgeDensity;
        public string imageBase64;
    }

    [Serializable]
    public class VisionAuditResult
    {
        public string provider; // "LocalHeuristicCV" | "GeminiVision" | "OpenAIVision"
        public string summary;
        public float visualComfortScore;
        public List<string> findings = new List<string>();
    }
}
