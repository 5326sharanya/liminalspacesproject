window.__SPECTRA_LATEST_REPORT__ = {
    "reportId": "ecbbe3e468b7",
    "generatedAtUtc": "2026-12-08T13:00:04.3220360Z",
    "engine": "Unity",
    "unityVersion": "6000.3.11f1",
    "projectName": "liminalspacespwoject",
    "sceneName": "SpectraBenchmarkScene",
    "scenePath": "Assets/SpectraQA/Demo/SpectraBenchmarkScene.unity",
    "targetProfile": "MetaQuest3_72Hz",
    "healthScore": 0,
    "budget": {
        "targetFps": 72.0,
        "targetFrameTimeMs": 13.880000114440918,
        "estimatedCpuMs": 4.289999961853027,
        "estimatedGpuMs": 10.960000038146973,
        "estimatedTotalMs": 12.039999961853028,
        "estimatedFps": 83.0999984741211,
        "totalDrawCalls": 22,
        "totalTriangles": 14816,
        "totalVertices": 9954,
        "totalMaterials": 22,
        "nonSrpBatcherMaterials": 1,
        "realtimeShadowLights": 3,
        "totalLights": 3,
        "totalColliders": 21,
        "brokenColliders": 3,
        "criticalCount": 5,
        "warningCount": 30,
        "infoCount": 24,
        "meetsTargetFps": true
    },
    "issues": [
        {
            "id": "ISS-001",
            "severity": "Info",
            "category": "DrawCalls",
            "title": "GPU Instancing Disabled",
            "description": "Material 'Universal Render Pipeline/Lit' has GPU Instancing disabled.",
            "recommendation": "Enable GPU Instancing for repeated props if not dynamically batched.",
            "objectName": "Lab_Floor_NoCollider",
            "hierarchyPath": "Lab_Floor_NoCollider",
            "objectInstanceId": -2278,
            "worldPosition": {
                "x": 0.0,
                "y": 0.0,
                "z": 0.0
            },
            "estimatedImpactMs": 0.05000000074505806,
            "fixAction": "enable_gpu_instancing",
            "fixLabel": "Enable Instancing"
        },
        {
            "id": "ISS-002",
            "severity": "Info",
            "category": "DrawCalls",
            "title": "GPU Instancing Disabled",
            "description": "Material 'Universal Render Pipeline/Lit' has GPU Instancing disabled.",
            "recommendation": "Enable GPU Instancing for repeated props if not dynamically batched.",
            "objectName": "Broken_NonConvex_PhysicsMesh",
            "hierarchyPath": "Broken_NonConvex_PhysicsMesh",
            "objectInstanceId": -2290,
            "worldPosition": {
                "x": -2.0,
                "y": 1.0,
                "z": 0.0
            },
            "estimatedImpactMs": 0.05000000074505806,
            "fixAction": "enable_gpu_instancing",
            "fixLabel": "Enable Instancing"
        },
        {
            "id": "ISS-003",
            "severity": "Info",
            "category": "DrawCalls",
            "title": "GPU Instancing Disabled",
            "description": "Material 'Universal Render Pipeline/Lit' has GPU Instancing disabled.",
            "recommendation": "Enable GPU Instancing for repeated props if not dynamically batched.",
            "objectName": "NegativeScale_WallCollider",
            "hierarchyPath": "NegativeScale_WallCollider",
            "objectInstanceId": -2306,
            "worldPosition": {
                "x": 2.200000047683716,
                "y": 1.0,
                "z": 0.5
            },
            "estimatedImpactMs": 0.05000000074505806,
            "fixAction": "enable_gpu_instancing",
            "fixLabel": "Enable Instancing"
        },
        {
            "id": "ISS-004",
            "severity": "Critical",
            "category": "DrawCalls",
            "title": "Legacy Built-in Shader in URP",
            "description": "Material 'Standard' uses Built-in 'Standard' shader, which renders magenta/breaks SRP Batcher in URP.",
            "recommendation": "Convert material shader to 'Universal Render Pipeline/Lit' or 'Simple Lit'.",
            "objectName": "LegacyShader_PinkProp",
            "hierarchyPath": "LegacyShader_PinkProp",
            "objectInstanceId": -2318,
            "worldPosition": {
                "x": 0.0,
                "y": 1.100000023841858,
                "z": 0.0
            },
            "estimatedImpactMs": 0.3499999940395355,
            "fixAction": "upgrade_legacy_shader",
            "fixLabel": "Convert to URP Lit"
        },
        {
            "id": "ISS-005",
            "severity": "Info",
            "category": "DrawCalls",
            "title": "GPU Instancing Disabled",
            "description": "Material 'Standard' has GPU Instancing disabled.",
            "recommendation": "Enable GPU Instancing for repeated props if not dynamically batched.",
            "objectName": "LegacyShader_PinkProp",
            "hierarchyPath": "LegacyShader_PinkProp",
            "objectInstanceId": -2318,
            "worldPosition": {
                "x": 0.0,
                "y": 1.100000023841858,
                "z": 0.0
            },
            "estimatedImpactMs": 0.05000000074505806,
            "fixAction": "enable_gpu_instancing",
            "fixLabel": "Enable Instancing"
        },
        {
            "id": "ISS-006",
            "severity": "Info",
            "category": "DrawCalls",
            "title": "GPU Instancing Disabled",
            "description": "Material 'Universal Render Pipeline/Lit' has GPU Instancing disabled.",
            "recommendation": "Enable GPU Instancing for repeated props if not dynamically batched.",
            "objectName": "Overdraw_Orb_00",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_00",
            "objectInstanceId": -2334,
            "worldPosition": {
                "x": -3.0,
                "y": 0.6000000238418579,
                "z": 2.5
            },
            "estimatedImpactMs": 0.05000000074505806,
            "fixAction": "enable_gpu_instancing",
            "fixLabel": "Enable Instancing"
        },
        {
            "id": "ISS-007",
            "severity": "Warning",
            "category": "DrawCalls",
            "title": "Transparent Overdraw Risk (Quest)",
            "description": "'Overdraw_Orb_00' uses transparent RenderQueue (3000) on 'Universal Render Pipeline/Lit'. Mobile tile-based GPUs suffer heavy overdraw cost.",
            "recommendation": "Keep transparent surface coverage minimal or switch alpha-blended cutouts to Alpha Clip / Opaque.",
            "objectName": "Overdraw_Orb_00",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_00",
            "objectInstanceId": -2334,
            "worldPosition": {
                "x": -3.0,
                "y": 0.6000000238418579,
                "z": 2.5
            },
            "estimatedImpactMs": 0.3499999940395355,
            "fixAction": "",
            "fixLabel": ""
        },
        {
            "id": "ISS-008",
            "severity": "Info",
            "category": "DrawCalls",
            "title": "GPU Instancing Disabled",
            "description": "Material 'Universal Render Pipeline/Lit' has GPU Instancing disabled.",
            "recommendation": "Enable GPU Instancing for repeated props if not dynamically batched.",
            "objectName": "Overdraw_Orb_01",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_01",
            "objectInstanceId": -2346,
            "worldPosition": {
                "x": -1.7999999523162842,
                "y": 0.6000000238418579,
                "z": 2.5
            },
            "estimatedImpactMs": 0.05000000074505806,
            "fixAction": "enable_gpu_instancing",
            "fixLabel": "Enable Instancing"
        },
        {
            "id": "ISS-009",
            "severity": "Warning",
            "category": "DrawCalls",
            "title": "Transparent Overdraw Risk (Quest)",
            "description": "'Overdraw_Orb_01' uses transparent RenderQueue (3000) on 'Universal Render Pipeline/Lit'. Mobile tile-based GPUs suffer heavy overdraw cost.",
            "recommendation": "Keep transparent surface coverage minimal or switch alpha-blended cutouts to Alpha Clip / Opaque.",
            "objectName": "Overdraw_Orb_01",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_01",
            "objectInstanceId": -2346,
            "worldPosition": {
                "x": -1.7999999523162842,
                "y": 0.6000000238418579,
                "z": 2.5
            },
            "estimatedImpactMs": 0.3499999940395355,
            "fixAction": "",
            "fixLabel": ""
        },
        {
            "id": "ISS-010",
            "severity": "Info",
            "category": "DrawCalls",
            "title": "GPU Instancing Disabled",
            "description": "Material 'Universal Render Pipeline/Lit' has GPU Instancing disabled.",
            "recommendation": "Enable GPU Instancing for repeated props if not dynamically batched.",
            "objectName": "Overdraw_Orb_02",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_02",
            "objectInstanceId": -2358,
            "worldPosition": {
                "x": -0.5999999046325684,
                "y": 0.6000000238418579,
                "z": 2.5
            },
            "estimatedImpactMs": 0.05000000074505806,
            "fixAction": "enable_gpu_instancing",
            "fixLabel": "Enable Instancing"
        },
        {
            "id": "ISS-011",
            "severity": "Warning",
            "category": "DrawCalls",
            "title": "Transparent Overdraw Risk (Quest)",
            "description": "'Overdraw_Orb_02' uses transparent RenderQueue (3000) on 'Universal Render Pipeline/Lit'. Mobile tile-based GPUs suffer heavy overdraw cost.",
            "recommendation": "Keep transparent surface coverage minimal or switch alpha-blended cutouts to Alpha Clip / Opaque.",
            "objectName": "Overdraw_Orb_02",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_02",
            "objectInstanceId": -2358,
            "worldPosition": {
                "x": -0.5999999046325684,
                "y": 0.6000000238418579,
                "z": 2.5
            },
            "estimatedImpactMs": 0.3499999940395355,
            "fixAction": "",
            "fixLabel": ""
        },
        {
            "id": "ISS-012",
            "severity": "Info",
            "category": "DrawCalls",
            "title": "GPU Instancing Disabled",
            "description": "Material 'Universal Render Pipeline/Lit' has GPU Instancing disabled.",
            "recommendation": "Enable GPU Instancing for repeated props if not dynamically batched.",
            "objectName": "Overdraw_Orb_03",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_03",
            "objectInstanceId": -2370,
            "worldPosition": {
                "x": 0.6000001430511475,
                "y": 0.6000000238418579,
                "z": 2.5
            },
            "estimatedImpactMs": 0.05000000074505806,
            "fixAction": "enable_gpu_instancing",
            "fixLabel": "Enable Instancing"
        },
        {
            "id": "ISS-013",
            "severity": "Warning",
            "category": "DrawCalls",
            "title": "Transparent Overdraw Risk (Quest)",
            "description": "'Overdraw_Orb_03' uses transparent RenderQueue (3000) on 'Universal Render Pipeline/Lit'. Mobile tile-based GPUs suffer heavy overdraw cost.",
            "recommendation": "Keep transparent surface coverage minimal or switch alpha-blended cutouts to Alpha Clip / Opaque.",
            "objectName": "Overdraw_Orb_03",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_03",
            "objectInstanceId": -2370,
            "worldPosition": {
                "x": 0.6000001430511475,
                "y": 0.6000000238418579,
                "z": 2.5
            },
            "estimatedImpactMs": 0.3499999940395355,
            "fixAction": "",
            "fixLabel": ""
        },
        {
            "id": "ISS-014",
            "severity": "Info",
            "category": "DrawCalls",
            "title": "GPU Instancing Disabled",
            "description": "Material 'Universal Render Pipeline/Lit' has GPU Instancing disabled.",
            "recommendation": "Enable GPU Instancing for repeated props if not dynamically batched.",
            "objectName": "Overdraw_Orb_04",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_04",
            "objectInstanceId": -2382,
            "worldPosition": {
                "x": 1.8000001907348633,
                "y": 0.6000000238418579,
                "z": 2.5
            },
            "estimatedImpactMs": 0.05000000074505806,
            "fixAction": "enable_gpu_instancing",
            "fixLabel": "Enable Instancing"
        },
        {
            "id": "ISS-015",
            "severity": "Warning",
            "category": "DrawCalls",
            "title": "Transparent Overdraw Risk (Quest)",
            "description": "'Overdraw_Orb_04' uses transparent RenderQueue (3000) on 'Universal Render Pipeline/Lit'. Mobile tile-based GPUs suffer heavy overdraw cost.",
            "recommendation": "Keep transparent surface coverage minimal or switch alpha-blended cutouts to Alpha Clip / Opaque.",
            "objectName": "Overdraw_Orb_04",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_04",
            "objectInstanceId": -2382,
            "worldPosition": {
                "x": 1.8000001907348633,
                "y": 0.6000000238418579,
                "z": 2.5
            },
            "estimatedImpactMs": 0.3499999940395355,
            "fixAction": "",
            "fixLabel": ""
        },
        {
            "id": "ISS-016",
            "severity": "Info",
            "category": "DrawCalls",
            "title": "GPU Instancing Disabled",
            "description": "Material 'Universal Render Pipeline/Lit' has GPU Instancing disabled.",
            "recommendation": "Enable GPU Instancing for repeated props if not dynamically batched.",
            "objectName": "Overdraw_Orb_05",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_05",
            "objectInstanceId": -2394,
            "worldPosition": {
                "x": 3.000000238418579,
                "y": 0.6000000238418579,
                "z": 2.5
            },
            "estimatedImpactMs": 0.05000000074505806,
            "fixAction": "enable_gpu_instancing",
            "fixLabel": "Enable Instancing"
        },
        {
            "id": "ISS-017",
            "severity": "Warning",
            "category": "DrawCalls",
            "title": "Transparent Overdraw Risk (Quest)",
            "description": "'Overdraw_Orb_05' uses transparent RenderQueue (3000) on 'Universal Render Pipeline/Lit'. Mobile tile-based GPUs suffer heavy overdraw cost.",
            "recommendation": "Keep transparent surface coverage minimal or switch alpha-blended cutouts to Alpha Clip / Opaque.",
            "objectName": "Overdraw_Orb_05",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_05",
            "objectInstanceId": -2394,
            "worldPosition": {
                "x": 3.000000238418579,
                "y": 0.6000000238418579,
                "z": 2.5
            },
            "estimatedImpactMs": 0.3499999940395355,
            "fixAction": "",
            "fixLabel": ""
        },
        {
            "id": "ISS-018",
            "severity": "Info",
            "category": "DrawCalls",
            "title": "GPU Instancing Disabled",
            "description": "Material 'Universal Render Pipeline/Lit' has GPU Instancing disabled.",
            "recommendation": "Enable GPU Instancing for repeated props if not dynamically batched.",
            "objectName": "Overdraw_Orb_06",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_06",
            "objectInstanceId": -2406,
            "worldPosition": {
                "x": -3.0,
                "y": 1.7000000476837159,
                "z": 2.5
            },
            "estimatedImpactMs": 0.05000000074505806,
            "fixAction": "enable_gpu_instancing",
            "fixLabel": "Enable Instancing"
        },
        {
            "id": "ISS-019",
            "severity": "Warning",
            "category": "DrawCalls",
            "title": "Transparent Overdraw Risk (Quest)",
            "description": "'Overdraw_Orb_06' uses transparent RenderQueue (3000) on 'Universal Render Pipeline/Lit'. Mobile tile-based GPUs suffer heavy overdraw cost.",
            "recommendation": "Keep transparent surface coverage minimal or switch alpha-blended cutouts to Alpha Clip / Opaque.",
            "objectName": "Overdraw_Orb_06",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_06",
            "objectInstanceId": -2406,
            "worldPosition": {
                "x": -3.0,
                "y": 1.7000000476837159,
                "z": 2.5
            },
            "estimatedImpactMs": 0.3499999940395355,
            "fixAction": "",
            "fixLabel": ""
        },
        {
            "id": "ISS-020",
            "severity": "Info",
            "category": "DrawCalls",
            "title": "GPU Instancing Disabled",
            "description": "Material 'Universal Render Pipeline/Lit' has GPU Instancing disabled.",
            "recommendation": "Enable GPU Instancing for repeated props if not dynamically batched.",
            "objectName": "Overdraw_Orb_07",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_07",
            "objectInstanceId": -2418,
            "worldPosition": {
                "x": -1.7999999523162842,
                "y": 1.7000000476837159,
                "z": 2.5
            },
            "estimatedImpactMs": 0.05000000074505806,
            "fixAction": "enable_gpu_instancing",
            "fixLabel": "Enable Instancing"
        },
        {
            "id": "ISS-021",
            "severity": "Warning",
            "category": "DrawCalls",
            "title": "Transparent Overdraw Risk (Quest)",
            "description": "'Overdraw_Orb_07' uses transparent RenderQueue (3000) on 'Universal Render Pipeline/Lit'. Mobile tile-based GPUs suffer heavy overdraw cost.",
            "recommendation": "Keep transparent surface coverage minimal or switch alpha-blended cutouts to Alpha Clip / Opaque.",
            "objectName": "Overdraw_Orb_07",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_07",
            "objectInstanceId": -2418,
            "worldPosition": {
                "x": -1.7999999523162842,
                "y": 1.7000000476837159,
                "z": 2.5
            },
            "estimatedImpactMs": 0.3499999940395355,
            "fixAction": "",
            "fixLabel": ""
        },
        {
            "id": "ISS-022",
            "severity": "Info",
            "category": "DrawCalls",
            "title": "GPU Instancing Disabled",
            "description": "Material 'Universal Render Pipeline/Lit' has GPU Instancing disabled.",
            "recommendation": "Enable GPU Instancing for repeated props if not dynamically batched.",
            "objectName": "Overdraw_Orb_08",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_08",
            "objectInstanceId": -2430,
            "worldPosition": {
                "x": -0.5999999046325684,
                "y": 1.7000000476837159,
                "z": 2.5
            },
            "estimatedImpactMs": 0.05000000074505806,
            "fixAction": "enable_gpu_instancing",
            "fixLabel": "Enable Instancing"
        },
        {
            "id": "ISS-023",
            "severity": "Warning",
            "category": "DrawCalls",
            "title": "Transparent Overdraw Risk (Quest)",
            "description": "'Overdraw_Orb_08' uses transparent RenderQueue (3000) on 'Universal Render Pipeline/Lit'. Mobile tile-based GPUs suffer heavy overdraw cost.",
            "recommendation": "Keep transparent surface coverage minimal or switch alpha-blended cutouts to Alpha Clip / Opaque.",
            "objectName": "Overdraw_Orb_08",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_08",
            "objectInstanceId": -2430,
            "worldPosition": {
                "x": -0.5999999046325684,
                "y": 1.7000000476837159,
                "z": 2.5
            },
            "estimatedImpactMs": 0.3499999940395355,
            "fixAction": "",
            "fixLabel": ""
        },
        {
            "id": "ISS-024",
            "severity": "Info",
            "category": "DrawCalls",
            "title": "GPU Instancing Disabled",
            "description": "Material 'Universal Render Pipeline/Lit' has GPU Instancing disabled.",
            "recommendation": "Enable GPU Instancing for repeated props if not dynamically batched.",
            "objectName": "Overdraw_Orb_09",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_09",
            "objectInstanceId": -2442,
            "worldPosition": {
                "x": 0.6000001430511475,
                "y": 1.7000000476837159,
                "z": 2.5
            },
            "estimatedImpactMs": 0.05000000074505806,
            "fixAction": "enable_gpu_instancing",
            "fixLabel": "Enable Instancing"
        },
        {
            "id": "ISS-025",
            "severity": "Warning",
            "category": "DrawCalls",
            "title": "Transparent Overdraw Risk (Quest)",
            "description": "'Overdraw_Orb_09' uses transparent RenderQueue (3000) on 'Universal Render Pipeline/Lit'. Mobile tile-based GPUs suffer heavy overdraw cost.",
            "recommendation": "Keep transparent surface coverage minimal or switch alpha-blended cutouts to Alpha Clip / Opaque.",
            "objectName": "Overdraw_Orb_09",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_09",
            "objectInstanceId": -2442,
            "worldPosition": {
                "x": 0.6000001430511475,
                "y": 1.7000000476837159,
                "z": 2.5
            },
            "estimatedImpactMs": 0.3499999940395355,
            "fixAction": "",
            "fixLabel": ""
        },
        {
            "id": "ISS-026",
            "severity": "Info",
            "category": "DrawCalls",
            "title": "GPU Instancing Disabled",
            "description": "Material 'Universal Render Pipeline/Lit' has GPU Instancing disabled.",
            "recommendation": "Enable GPU Instancing for repeated props if not dynamically batched.",
            "objectName": "Overdraw_Orb_10",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_10",
            "objectInstanceId": -2454,
            "worldPosition": {
                "x": 1.8000001907348633,
                "y": 1.7000000476837159,
                "z": 2.5
            },
            "estimatedImpactMs": 0.05000000074505806,
            "fixAction": "enable_gpu_instancing",
            "fixLabel": "Enable Instancing"
        },
        {
            "id": "ISS-027",
            "severity": "Warning",
            "category": "DrawCalls",
            "title": "Transparent Overdraw Risk (Quest)",
            "description": "'Overdraw_Orb_10' uses transparent RenderQueue (3000) on 'Universal Render Pipeline/Lit'. Mobile tile-based GPUs suffer heavy overdraw cost.",
            "recommendation": "Keep transparent surface coverage minimal or switch alpha-blended cutouts to Alpha Clip / Opaque.",
            "objectName": "Overdraw_Orb_10",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_10",
            "objectInstanceId": -2454,
            "worldPosition": {
                "x": 1.8000001907348633,
                "y": 1.7000000476837159,
                "z": 2.5
            },
            "estimatedImpactMs": 0.3499999940395355,
            "fixAction": "",
            "fixLabel": ""
        },
        {
            "id": "ISS-028",
            "severity": "Info",
            "category": "DrawCalls",
            "title": "GPU Instancing Disabled",
            "description": "Material 'Universal Render Pipeline/Lit' has GPU Instancing disabled.",
            "recommendation": "Enable GPU Instancing for repeated props if not dynamically batched.",
            "objectName": "Overdraw_Orb_11",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_11",
            "objectInstanceId": -2466,
            "worldPosition": {
                "x": 3.000000238418579,
                "y": 1.7000000476837159,
                "z": 2.5
            },
            "estimatedImpactMs": 0.05000000074505806,
            "fixAction": "enable_gpu_instancing",
            "fixLabel": "Enable Instancing"
        },
        {
            "id": "ISS-029",
            "severity": "Warning",
            "category": "DrawCalls",
            "title": "Transparent Overdraw Risk (Quest)",
            "description": "'Overdraw_Orb_11' uses transparent RenderQueue (3000) on 'Universal Render Pipeline/Lit'. Mobile tile-based GPUs suffer heavy overdraw cost.",
            "recommendation": "Keep transparent surface coverage minimal or switch alpha-blended cutouts to Alpha Clip / Opaque.",
            "objectName": "Overdraw_Orb_11",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_11",
            "objectInstanceId": -2466,
            "worldPosition": {
                "x": 3.000000238418579,
                "y": 1.7000000476837159,
                "z": 2.5
            },
            "estimatedImpactMs": 0.3499999940395355,
            "fixAction": "",
            "fixLabel": ""
        },
        {
            "id": "ISS-030",
            "severity": "Info",
            "category": "DrawCalls",
            "title": "GPU Instancing Disabled",
            "description": "Material 'Universal Render Pipeline/Lit' has GPU Instancing disabled.",
            "recommendation": "Enable GPU Instancing for repeated props if not dynamically batched.",
            "objectName": "Overdraw_Orb_12",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_12",
            "objectInstanceId": -2478,
            "worldPosition": {
                "x": -3.0,
                "y": 2.8000001907348635,
                "z": 2.5
            },
            "estimatedImpactMs": 0.05000000074505806,
            "fixAction": "enable_gpu_instancing",
            "fixLabel": "Enable Instancing"
        },
        {
            "id": "ISS-031",
            "severity": "Warning",
            "category": "DrawCalls",
            "title": "Transparent Overdraw Risk (Quest)",
            "description": "'Overdraw_Orb_12' uses transparent RenderQueue (3000) on 'Universal Render Pipeline/Lit'. Mobile tile-based GPUs suffer heavy overdraw cost.",
            "recommendation": "Keep transparent surface coverage minimal or switch alpha-blended cutouts to Alpha Clip / Opaque.",
            "objectName": "Overdraw_Orb_12",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_12",
            "objectInstanceId": -2478,
            "worldPosition": {
                "x": -3.0,
                "y": 2.8000001907348635,
                "z": 2.5
            },
            "estimatedImpactMs": 0.3499999940395355,
            "fixAction": "",
            "fixLabel": ""
        },
        {
            "id": "ISS-032",
            "severity": "Info",
            "category": "DrawCalls",
            "title": "GPU Instancing Disabled",
            "description": "Material 'Universal Render Pipeline/Lit' has GPU Instancing disabled.",
            "recommendation": "Enable GPU Instancing for repeated props if not dynamically batched.",
            "objectName": "Overdraw_Orb_13",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_13",
            "objectInstanceId": -2490,
            "worldPosition": {
                "x": -1.7999999523162842,
                "y": 2.8000001907348635,
                "z": 2.5
            },
            "estimatedImpactMs": 0.05000000074505806,
            "fixAction": "enable_gpu_instancing",
            "fixLabel": "Enable Instancing"
        },
        {
            "id": "ISS-033",
            "severity": "Warning",
            "category": "DrawCalls",
            "title": "Transparent Overdraw Risk (Quest)",
            "description": "'Overdraw_Orb_13' uses transparent RenderQueue (3000) on 'Universal Render Pipeline/Lit'. Mobile tile-based GPUs suffer heavy overdraw cost.",
            "recommendation": "Keep transparent surface coverage minimal or switch alpha-blended cutouts to Alpha Clip / Opaque.",
            "objectName": "Overdraw_Orb_13",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_13",
            "objectInstanceId": -2490,
            "worldPosition": {
                "x": -1.7999999523162842,
                "y": 2.8000001907348635,
                "z": 2.5
            },
            "estimatedImpactMs": 0.3499999940395355,
            "fixAction": "",
            "fixLabel": ""
        },
        {
            "id": "ISS-034",
            "severity": "Info",
            "category": "DrawCalls",
            "title": "GPU Instancing Disabled",
            "description": "Material 'Universal Render Pipeline/Lit' has GPU Instancing disabled.",
            "recommendation": "Enable GPU Instancing for repeated props if not dynamically batched.",
            "objectName": "Overdraw_Orb_14",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_14",
            "objectInstanceId": -2502,
            "worldPosition": {
                "x": -0.5999999046325684,
                "y": 2.8000001907348635,
                "z": 2.5
            },
            "estimatedImpactMs": 0.05000000074505806,
            "fixAction": "enable_gpu_instancing",
            "fixLabel": "Enable Instancing"
        },
        {
            "id": "ISS-035",
            "severity": "Warning",
            "category": "DrawCalls",
            "title": "Transparent Overdraw Risk (Quest)",
            "description": "'Overdraw_Orb_14' uses transparent RenderQueue (3000) on 'Universal Render Pipeline/Lit'. Mobile tile-based GPUs suffer heavy overdraw cost.",
            "recommendation": "Keep transparent surface coverage minimal or switch alpha-blended cutouts to Alpha Clip / Opaque.",
            "objectName": "Overdraw_Orb_14",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_14",
            "objectInstanceId": -2502,
            "worldPosition": {
                "x": -0.5999999046325684,
                "y": 2.8000001907348635,
                "z": 2.5
            },
            "estimatedImpactMs": 0.3499999940395355,
            "fixAction": "",
            "fixLabel": ""
        },
        {
            "id": "ISS-036",
            "severity": "Info",
            "category": "DrawCalls",
            "title": "GPU Instancing Disabled",
            "description": "Material 'Universal Render Pipeline/Lit' has GPU Instancing disabled.",
            "recommendation": "Enable GPU Instancing for repeated props if not dynamically batched.",
            "objectName": "Overdraw_Orb_15",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_15",
            "objectInstanceId": -2514,
            "worldPosition": {
                "x": 0.6000001430511475,
                "y": 2.8000001907348635,
                "z": 2.5
            },
            "estimatedImpactMs": 0.05000000074505806,
            "fixAction": "enable_gpu_instancing",
            "fixLabel": "Enable Instancing"
        },
        {
            "id": "ISS-037",
            "severity": "Warning",
            "category": "DrawCalls",
            "title": "Transparent Overdraw Risk (Quest)",
            "description": "'Overdraw_Orb_15' uses transparent RenderQueue (3000) on 'Universal Render Pipeline/Lit'. Mobile tile-based GPUs suffer heavy overdraw cost.",
            "recommendation": "Keep transparent surface coverage minimal or switch alpha-blended cutouts to Alpha Clip / Opaque.",
            "objectName": "Overdraw_Orb_15",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_15",
            "objectInstanceId": -2514,
            "worldPosition": {
                "x": 0.6000001430511475,
                "y": 2.8000001907348635,
                "z": 2.5
            },
            "estimatedImpactMs": 0.3499999940395355,
            "fixAction": "",
            "fixLabel": ""
        },
        {
            "id": "ISS-038",
            "severity": "Info",
            "category": "DrawCalls",
            "title": "GPU Instancing Disabled",
            "description": "Material 'Universal Render Pipeline/Lit' has GPU Instancing disabled.",
            "recommendation": "Enable GPU Instancing for repeated props if not dynamically batched.",
            "objectName": "Overdraw_Orb_16",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_16",
            "objectInstanceId": -2526,
            "worldPosition": {
                "x": 1.8000001907348633,
                "y": 2.8000001907348635,
                "z": 2.5
            },
            "estimatedImpactMs": 0.05000000074505806,
            "fixAction": "enable_gpu_instancing",
            "fixLabel": "Enable Instancing"
        },
        {
            "id": "ISS-039",
            "severity": "Warning",
            "category": "DrawCalls",
            "title": "Transparent Overdraw Risk (Quest)",
            "description": "'Overdraw_Orb_16' uses transparent RenderQueue (3000) on 'Universal Render Pipeline/Lit'. Mobile tile-based GPUs suffer heavy overdraw cost.",
            "recommendation": "Keep transparent surface coverage minimal or switch alpha-blended cutouts to Alpha Clip / Opaque.",
            "objectName": "Overdraw_Orb_16",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_16",
            "objectInstanceId": -2526,
            "worldPosition": {
                "x": 1.8000001907348633,
                "y": 2.8000001907348635,
                "z": 2.5
            },
            "estimatedImpactMs": 0.3499999940395355,
            "fixAction": "",
            "fixLabel": ""
        },
        {
            "id": "ISS-040",
            "severity": "Info",
            "category": "DrawCalls",
            "title": "GPU Instancing Disabled",
            "description": "Material 'Universal Render Pipeline/Lit' has GPU Instancing disabled.",
            "recommendation": "Enable GPU Instancing for repeated props if not dynamically batched.",
            "objectName": "Overdraw_Orb_17",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_17",
            "objectInstanceId": -2538,
            "worldPosition": {
                "x": 3.000000238418579,
                "y": 2.8000001907348635,
                "z": 2.5
            },
            "estimatedImpactMs": 0.05000000074505806,
            "fixAction": "enable_gpu_instancing",
            "fixLabel": "Enable Instancing"
        },
        {
            "id": "ISS-041",
            "severity": "Warning",
            "category": "DrawCalls",
            "title": "Transparent Overdraw Risk (Quest)",
            "description": "'Overdraw_Orb_17' uses transparent RenderQueue (3000) on 'Universal Render Pipeline/Lit'. Mobile tile-based GPUs suffer heavy overdraw cost.",
            "recommendation": "Keep transparent surface coverage minimal or switch alpha-blended cutouts to Alpha Clip / Opaque.",
            "objectName": "Overdraw_Orb_17",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_17",
            "objectInstanceId": -2538,
            "worldPosition": {
                "x": 3.000000238418579,
                "y": 2.8000001907348635,
                "z": 2.5
            },
            "estimatedImpactMs": 0.3499999940395355,
            "fixAction": "",
            "fixLabel": ""
        },
        {
            "id": "ISS-042",
            "severity": "Warning",
            "category": "Colliders",
            "title": "Walkable/Interactive Mesh Missing Collider",
            "description": "'Lab_Floor_NoCollider' looks structural or interactive but has no Collider.",
            "recommendation": "Add a BoxCollider so players, teleport rays, or grab rays cannot pass through it.",
            "objectName": "Lab_Floor_NoCollider",
            "hierarchyPath": "Lab_Floor_NoCollider",
            "objectInstanceId": -2278,
            "worldPosition": {
                "x": 0.0,
                "y": 0.0,
                "z": 0.0
            },
            "estimatedImpactMs": 0.019999999552965165,
            "fixAction": "add_box_collider",
            "fixLabel": "Add BoxCollider"
        },
        {
            "id": "ISS-043",
            "severity": "Critical",
            "category": "Colliders",
            "title": "Non-Convex MeshCollider with Dynamic Rigidbody",
            "description": "'Broken_NonConvex_PhysicsMesh' has a non-convex MeshCollider under non-kinematic Rigidbody 'Broken_NonConvex_PhysicsMesh'. Unity PhysX disables collisions.",
            "recommendation": "Set MeshCollider.convex = true or replace with Box/Sphere/Capsule primitive colliders.",
            "objectName": "Broken_NonConvex_PhysicsMesh",
            "hierarchyPath": "Broken_NonConvex_PhysicsMesh",
            "objectInstanceId": -2290,
            "worldPosition": {
                "x": -2.0,
                "y": 1.0,
                "z": 0.0
            },
            "estimatedImpactMs": 0.20000000298023225,
            "fixAction": "set_collider_convex",
            "fixLabel": "Make Convex"
        },
        {
            "id": "ISS-044",
            "severity": "Warning",
            "category": "Colliders",
            "title": "Collider Bounds Mismatch",
            "description": "Collider on 'Broken_NonConvex_PhysicsMesh' differs heavily from visual mesh bounds (volume ratio 0.00x, offset 0.00m).",
            "recommendation": "Recalculate collider center/size to match the visual silhouette.",
            "objectName": "Broken_NonConvex_PhysicsMesh",
            "hierarchyPath": "Broken_NonConvex_PhysicsMesh",
            "objectInstanceId": -2290,
            "worldPosition": {
                "x": -2.0,
                "y": 1.0,
                "z": 0.0
            },
            "estimatedImpactMs": 0.05000000074505806,
            "fixAction": "",
            "fixLabel": ""
        },
        {
            "id": "ISS-045",
            "severity": "Critical",
            "category": "Colliders",
            "title": "Invalid Negative/Zero Collider Scale",
            "description": "'NegativeScale_WallCollider' has lossyScale (-1.50, 2.00, 0.40), which causes PhysX warnings or failed collision detection.",
            "recommendation": "Reset transform scale to positive values or bake scale into the mesh.",
            "objectName": "NegativeScale_WallCollider",
            "hierarchyPath": "NegativeScale_WallCollider",
            "objectInstanceId": -2306,
            "worldPosition": {
                "x": 2.200000047683716,
                "y": 1.0,
                "z": 0.5
            },
            "estimatedImpactMs": 0.15000000596046449,
            "fixAction": "fix_collider_scale",
            "fixLabel": "Normalize Scale"
        },
        {
            "id": "ISS-046",
            "severity": "Warning",
            "category": "UrpLighting",
            "title": "Realtime Dynamic Light on Mobile XR",
            "description": "'Realtime_Shadow_Light_1' (Point) runs realtime shading per pixel (Realtime).",
            "recommendation": "Switch Mode to 'Baked' for static environment illumination to save Quest GPU fragment time.",
            "objectName": "Realtime_Shadow_Light_1",
            "hierarchyPath": "Realtime_Shadow_Light_1",
            "objectInstanceId": -2550,
            "worldPosition": {
                "x": -2.5,
                "y": 3.200000047683716,
                "z": -1.0
            },
            "estimatedImpactMs": 0.550000011920929,
            "fixAction": "bake_light",
            "fixLabel": "Set Mode to Baked"
        },
        {
            "id": "ISS-047",
            "severity": "Warning",
            "category": "UrpLighting",
            "title": "Soft Shadow Filtering on Additional Light",
            "description": "Additional light 'Realtime_Shadow_Light_1' casts Soft Shadows, multiplying PCF texture lookups on mobile GPUs.",
            "recommendation": "Disable shadows on secondary lights or set Shadows to None / Hard.",
            "objectName": "Realtime_Shadow_Light_1",
            "hierarchyPath": "Realtime_Shadow_Light_1",
            "objectInstanceId": -2550,
            "worldPosition": {
                "x": -2.5,
                "y": 3.200000047683716,
                "z": -1.0
            },
            "estimatedImpactMs": 0.6499999761581421,
            "fixAction": "",
            "fixLabel": ""
        },
        {
            "id": "ISS-048",
            "severity": "Warning",
            "category": "UrpLighting",
            "title": "Realtime Dynamic Light on Mobile XR",
            "description": "'Realtime_Shadow_Light_2' (Point) runs realtime shading per pixel (Realtime).",
            "recommendation": "Switch Mode to 'Baked' for static environment illumination to save Quest GPU fragment time.",
            "objectName": "Realtime_Shadow_Light_2",
            "hierarchyPath": "Realtime_Shadow_Light_2",
            "objectInstanceId": -2556,
            "worldPosition": {
                "x": 0.0,
                "y": 3.200000047683716,
                "z": -1.0
            },
            "estimatedImpactMs": 0.550000011920929,
            "fixAction": "bake_light",
            "fixLabel": "Set Mode to Baked"
        },
        {
            "id": "ISS-049",
            "severity": "Warning",
            "category": "UrpLighting",
            "title": "Soft Shadow Filtering on Additional Light",
            "description": "Additional light 'Realtime_Shadow_Light_2' casts Soft Shadows, multiplying PCF texture lookups on mobile GPUs.",
            "recommendation": "Disable shadows on secondary lights or set Shadows to None / Hard.",
            "objectName": "Realtime_Shadow_Light_2",
            "hierarchyPath": "Realtime_Shadow_Light_2",
            "objectInstanceId": -2556,
            "worldPosition": {
                "x": 0.0,
                "y": 3.200000047683716,
                "z": -1.0
            },
            "estimatedImpactMs": 0.6499999761581421,
            "fixAction": "",
            "fixLabel": ""
        },
        {
            "id": "ISS-050",
            "severity": "Warning",
            "category": "UrpLighting",
            "title": "Realtime Dynamic Light on Mobile XR",
            "description": "'Realtime_Shadow_Light_3' (Point) runs realtime shading per pixel (Realtime).",
            "recommendation": "Switch Mode to 'Baked' for static environment illumination to save Quest GPU fragment time.",
            "objectName": "Realtime_Shadow_Light_3",
            "hierarchyPath": "Realtime_Shadow_Light_3",
            "objectInstanceId": -2562,
            "worldPosition": {
                "x": 2.5,
                "y": 3.200000047683716,
                "z": -1.0
            },
            "estimatedImpactMs": 0.550000011920929,
            "fixAction": "bake_light",
            "fixLabel": "Set Mode to Baked"
        },
        {
            "id": "ISS-051",
            "severity": "Warning",
            "category": "UrpLighting",
            "title": "Soft Shadow Filtering on Additional Light",
            "description": "Additional light 'Realtime_Shadow_Light_3' casts Soft Shadows, multiplying PCF texture lookups on mobile GPUs.",
            "recommendation": "Disable shadows on secondary lights or set Shadows to None / Hard.",
            "objectName": "Realtime_Shadow_Light_3",
            "hierarchyPath": "Realtime_Shadow_Light_3",
            "objectInstanceId": -2562,
            "worldPosition": {
                "x": 2.5,
                "y": 3.200000047683716,
                "z": -1.0
            },
            "estimatedImpactMs": 0.6499999761581421,
            "fixAction": "",
            "fixLabel": ""
        },
        {
            "id": "ISS-052",
            "severity": "Critical",
            "category": "UrpLighting",
            "title": "Too Many Realtime Shadow-Casting Lights",
            "description": "Scene has 3 active shadow-casting lights (recommended max for MetaQuest3_72Hz: 1).",
            "recommendation": "Keep shadows only on the single main Directional Light and bake secondary lights.",
            "objectName": "Scene / Project Settings",
            "hierarchyPath": "<Global>",
            "objectInstanceId": 0,
            "worldPosition": {
                "x": 0.0,
                "y": 0.0,
                "z": 0.0
            },
            "estimatedImpactMs": 3.299999952316284,
            "fixAction": "",
            "fixLabel": ""
        },
        {
            "id": "ISS-053",
            "severity": "Info",
            "category": "UrpLighting",
            "title": "Missing Reflection Probe",
            "description": "Metallic PBR materials have no local ReflectionProbe for accurate specular reflections.",
            "recommendation": "Place a baked ReflectionProbe in the main room.",
            "objectName": "Scene / Project Settings",
            "hierarchyPath": "<Global>",
            "objectInstanceId": 0,
            "worldPosition": {
                "x": 0.0,
                "y": 0.0,
                "z": 0.0
            },
            "estimatedImpactMs": 0.0,
            "fixAction": "",
            "fixLabel": ""
        },
        {
            "id": "ISS-054",
            "severity": "Warning",
            "category": "UrpLighting",
            "title": "High Shadow Cascade Count for Mobile XR",
            "description": "URP Asset 'PC_RPAsset' uses 4 shadow cascades, multiplying vertex shadow passes on Quest.",
            "recommendation": "Reduce Shadow Cascades to 1 or 2 on the mobile/Quest URP asset.",
            "objectName": "Scene / Project Settings",
            "hierarchyPath": "<Global>",
            "objectInstanceId": 0,
            "worldPosition": {
                "x": 0.0,
                "y": 0.0,
                "z": 0.0
            },
            "estimatedImpactMs": 1.399999976158142,
            "fixAction": "",
            "fixLabel": ""
        },
        {
            "id": "ISS-055",
            "severity": "Warning",
            "category": "XrComfort",
            "title": "Low MSAA Setting for Meta Quest",
            "description": "URP Asset 'PC_RPAsset' uses 1x MSAA. Meta Quest recommends 4x MSAA to prevent shimmer/aliasing discomfort.",
            "recommendation": "Set Anti Aliasing (MSAA) to 4x on Quest URP Asset.",
            "objectName": "Scene / Project Settings",
            "hierarchyPath": "<Global>",
            "objectInstanceId": 0,
            "worldPosition": {
                "x": 0.0,
                "y": 0.0,
                "z": 0.0
            },
            "estimatedImpactMs": 0.4000000059604645,
            "fixAction": "",
            "fixLabel": ""
        },
        {
            "id": "ISS-056",
            "severity": "Warning",
            "category": "UrpLighting",
            "title": "HDR Render Target Overhead on Quest",
            "description": "URP Asset 'PC_RPAsset' has HDR enabled, doubling color buffer bandwidth on mobile tile memory.",
            "recommendation": "Disable HDR for Quest builds unless specifically required for bloom calibration.",
            "objectName": "Scene / Project Settings",
            "hierarchyPath": "<Global>",
            "objectInstanceId": 0,
            "worldPosition": {
                "x": 0.0,
                "y": 0.0,
                "z": 0.0
            },
            "estimatedImpactMs": 1.2000000476837159,
            "fixAction": "",
            "fixLabel": ""
        },
        {
            "id": "ISS-057",
            "severity": "Warning",
            "category": "XrComfort",
            "title": "Aggressive Camera Near Clip Plane (Z-Fighting Risk)",
            "description": "Camera 'Main Camera' nearClipPlane is 0.005m, reducing depth precision and causing surface shimmer in VR.",
            "recommendation": "Increase nearClipPlane to at least 0.05m.",
            "objectName": "Main Camera",
            "hierarchyPath": "Main Camera",
            "objectInstanceId": -2270,
            "worldPosition": {
                "x": 0.0,
                "y": 1.600000023841858,
                "z": -6.0
            },
            "estimatedImpactMs": 0.10000000149011612,
            "fixAction": "fix_camera_near_clip",
            "fixLabel": "Set Near Clip = 0.05"
        },
        {
            "id": "ISS-058",
            "severity": "Info",
            "category": "XrComfort",
            "title": "Camera AllowHDR Override",
            "description": "Camera 'Main Camera' allows HDR rendering, increasing tile resolve bandwidth on Quest.",
            "recommendation": "Turn off HDR on Quest XR cameras if unused.",
            "objectName": "Main Camera",
            "hierarchyPath": "Main Camera",
            "objectInstanceId": -2270,
            "worldPosition": {
                "x": 0.0,
                "y": 1.600000023841858,
                "z": -6.0
            },
            "estimatedImpactMs": 0.25,
            "fixAction": "",
            "fixLabel": ""
        },
        {
            "id": "ISS-059",
            "severity": "Critical",
            "category": "XrComfort",
            "title": "Stereo Rendering Not Set to Single-Pass Instanced",
            "description": "PlayerSettings.stereoRenderingPath is 'MultiPass', effectively doubling scene draw calls for left/right eyes.",
            "recommendation": "Switch Stereo Rendering Mode to 'Single Pass Instanced' in XR Plug-in Management / Player Settings.",
            "objectName": "Scene / Project Settings",
            "hierarchyPath": "<Global>",
            "objectInstanceId": 0,
            "worldPosition": {
                "x": 0.0,
                "y": 0.0,
                "z": 0.0
            },
            "estimatedImpactMs": 3.200000047683716,
            "fixAction": "",
            "fixLabel": ""
        }
    ],
    "sceneObjects": [
        {
            "instanceId": -2278,
            "name": "Lab_Floor_NoCollider",
            "hierarchyPath": "Lab_Floor_NoCollider",
            "kind": "Mesh",
            "center": {
                "x": 0.0,
                "y": 0.0,
                "z": 0.0
            },
            "size": {
                "x": 20.0,
                "y": 0.25,
                "z": 20.0
            },
            "triangles": 200,
            "estimatedDrawCalls": 1,
            "materialCount": 1,
            "hasCollider": false,
            "hasSrpBatcherShader": true,
            "maxSeverity": "Warning",
            "issueIds": [
                "ISS-001",
                "ISS-042"
            ]
        },
        {
            "instanceId": -2290,
            "name": "Broken_NonConvex_PhysicsMesh",
            "hierarchyPath": "Broken_NonConvex_PhysicsMesh",
            "kind": "Mesh",
            "center": {
                "x": -2.0,
                "y": 1.0,
                "z": 0.0
            },
            "size": {
                "x": 1.0,
                "y": 1.0,
                "z": 1.0
            },
            "triangles": 12,
            "estimatedDrawCalls": 1,
            "materialCount": 1,
            "hasCollider": true,
            "hasSrpBatcherShader": true,
            "maxSeverity": "Critical",
            "issueIds": [
                "ISS-002",
                "ISS-043",
                "ISS-044"
            ]
        },
        {
            "instanceId": -2306,
            "name": "NegativeScale_WallCollider",
            "hierarchyPath": "NegativeScale_WallCollider",
            "kind": "Mesh",
            "center": {
                "x": 2.200000047683716,
                "y": 1.0,
                "z": 0.5
            },
            "size": {
                "x": 1.5,
                "y": 2.0,
                "z": 0.4000000059604645
            },
            "triangles": 12,
            "estimatedDrawCalls": 1,
            "materialCount": 1,
            "hasCollider": true,
            "hasSrpBatcherShader": true,
            "maxSeverity": "Critical",
            "issueIds": [
                "ISS-003",
                "ISS-045"
            ]
        },
        {
            "instanceId": -2318,
            "name": "LegacyShader_PinkProp",
            "hierarchyPath": "LegacyShader_PinkProp",
            "kind": "Mesh",
            "center": {
                "x": 0.0,
                "y": 1.100000023841858,
                "z": 0.0
            },
            "size": {
                "x": 1.0,
                "y": 1.0,
                "z": 1.0
            },
            "triangles": 768,
            "estimatedDrawCalls": 1,
            "materialCount": 1,
            "hasCollider": true,
            "hasSrpBatcherShader": false,
            "maxSeverity": "Critical",
            "issueIds": [
                "ISS-004",
                "ISS-005"
            ]
        },
        {
            "instanceId": -2334,
            "name": "Overdraw_Orb_00",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_00",
            "kind": "Mesh",
            "center": {
                "x": -3.0,
                "y": 0.6000000238418579,
                "z": 2.5
            },
            "size": {
                "x": 1.0,
                "y": 1.0,
                "z": 1.0
            },
            "triangles": 768,
            "estimatedDrawCalls": 1,
            "materialCount": 1,
            "hasCollider": true,
            "hasSrpBatcherShader": true,
            "maxSeverity": "Warning",
            "issueIds": [
                "ISS-006",
                "ISS-007"
            ]
        },
        {
            "instanceId": -2346,
            "name": "Overdraw_Orb_01",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_01",
            "kind": "Mesh",
            "center": {
                "x": -1.7999999523162842,
                "y": 0.6000000238418579,
                "z": 2.5
            },
            "size": {
                "x": 1.0,
                "y": 1.0,
                "z": 1.0
            },
            "triangles": 768,
            "estimatedDrawCalls": 1,
            "materialCount": 1,
            "hasCollider": true,
            "hasSrpBatcherShader": true,
            "maxSeverity": "Warning",
            "issueIds": [
                "ISS-008",
                "ISS-009"
            ]
        },
        {
            "instanceId": -2358,
            "name": "Overdraw_Orb_02",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_02",
            "kind": "Mesh",
            "center": {
                "x": -0.5999999046325684,
                "y": 0.6000000238418579,
                "z": 2.5
            },
            "size": {
                "x": 1.0,
                "y": 1.0,
                "z": 1.0
            },
            "triangles": 768,
            "estimatedDrawCalls": 1,
            "materialCount": 1,
            "hasCollider": true,
            "hasSrpBatcherShader": true,
            "maxSeverity": "Warning",
            "issueIds": [
                "ISS-010",
                "ISS-011"
            ]
        },
        {
            "instanceId": -2370,
            "name": "Overdraw_Orb_03",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_03",
            "kind": "Mesh",
            "center": {
                "x": 0.6000001430511475,
                "y": 0.6000000238418579,
                "z": 2.5
            },
            "size": {
                "x": 1.0,
                "y": 1.0,
                "z": 1.0
            },
            "triangles": 768,
            "estimatedDrawCalls": 1,
            "materialCount": 1,
            "hasCollider": true,
            "hasSrpBatcherShader": true,
            "maxSeverity": "Warning",
            "issueIds": [
                "ISS-012",
                "ISS-013"
            ]
        },
        {
            "instanceId": -2382,
            "name": "Overdraw_Orb_04",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_04",
            "kind": "Mesh",
            "center": {
                "x": 1.8000001907348633,
                "y": 0.6000000238418579,
                "z": 2.5
            },
            "size": {
                "x": 1.0,
                "y": 1.0,
                "z": 1.0
            },
            "triangles": 768,
            "estimatedDrawCalls": 1,
            "materialCount": 1,
            "hasCollider": true,
            "hasSrpBatcherShader": true,
            "maxSeverity": "Warning",
            "issueIds": [
                "ISS-014",
                "ISS-015"
            ]
        },
        {
            "instanceId": -2394,
            "name": "Overdraw_Orb_05",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_05",
            "kind": "Mesh",
            "center": {
                "x": 3.000000238418579,
                "y": 0.6000000238418579,
                "z": 2.5
            },
            "size": {
                "x": 1.0,
                "y": 1.0,
                "z": 1.0
            },
            "triangles": 768,
            "estimatedDrawCalls": 1,
            "materialCount": 1,
            "hasCollider": true,
            "hasSrpBatcherShader": true,
            "maxSeverity": "Warning",
            "issueIds": [
                "ISS-016",
                "ISS-017"
            ]
        },
        {
            "instanceId": -2406,
            "name": "Overdraw_Orb_06",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_06",
            "kind": "Mesh",
            "center": {
                "x": -3.0,
                "y": 1.7000000476837159,
                "z": 2.5
            },
            "size": {
                "x": 1.0,
                "y": 1.0,
                "z": 1.0
            },
            "triangles": 768,
            "estimatedDrawCalls": 1,
            "materialCount": 1,
            "hasCollider": true,
            "hasSrpBatcherShader": true,
            "maxSeverity": "Warning",
            "issueIds": [
                "ISS-018",
                "ISS-019"
            ]
        },
        {
            "instanceId": -2418,
            "name": "Overdraw_Orb_07",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_07",
            "kind": "Mesh",
            "center": {
                "x": -1.7999999523162842,
                "y": 1.7000000476837159,
                "z": 2.5
            },
            "size": {
                "x": 1.0,
                "y": 1.0,
                "z": 1.0
            },
            "triangles": 768,
            "estimatedDrawCalls": 1,
            "materialCount": 1,
            "hasCollider": true,
            "hasSrpBatcherShader": true,
            "maxSeverity": "Warning",
            "issueIds": [
                "ISS-020",
                "ISS-021"
            ]
        },
        {
            "instanceId": -2430,
            "name": "Overdraw_Orb_08",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_08",
            "kind": "Mesh",
            "center": {
                "x": -0.5999999046325684,
                "y": 1.7000000476837159,
                "z": 2.5
            },
            "size": {
                "x": 1.0,
                "y": 1.0,
                "z": 1.0
            },
            "triangles": 768,
            "estimatedDrawCalls": 1,
            "materialCount": 1,
            "hasCollider": true,
            "hasSrpBatcherShader": true,
            "maxSeverity": "Warning",
            "issueIds": [
                "ISS-022",
                "ISS-023"
            ]
        },
        {
            "instanceId": -2442,
            "name": "Overdraw_Orb_09",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_09",
            "kind": "Mesh",
            "center": {
                "x": 0.6000001430511475,
                "y": 1.7000000476837159,
                "z": 2.5
            },
            "size": {
                "x": 1.0,
                "y": 1.0,
                "z": 1.0
            },
            "triangles": 768,
            "estimatedDrawCalls": 1,
            "materialCount": 1,
            "hasCollider": true,
            "hasSrpBatcherShader": true,
            "maxSeverity": "Warning",
            "issueIds": [
                "ISS-024",
                "ISS-025"
            ]
        },
        {
            "instanceId": -2454,
            "name": "Overdraw_Orb_10",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_10",
            "kind": "Mesh",
            "center": {
                "x": 1.8000001907348633,
                "y": 1.7000000476837159,
                "z": 2.5
            },
            "size": {
                "x": 1.0,
                "y": 1.0,
                "z": 1.0
            },
            "triangles": 768,
            "estimatedDrawCalls": 1,
            "materialCount": 1,
            "hasCollider": true,
            "hasSrpBatcherShader": true,
            "maxSeverity": "Warning",
            "issueIds": [
                "ISS-026",
                "ISS-027"
            ]
        },
        {
            "instanceId": -2466,
            "name": "Overdraw_Orb_11",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_11",
            "kind": "Mesh",
            "center": {
                "x": 3.000000238418579,
                "y": 1.7000000476837159,
                "z": 2.5
            },
            "size": {
                "x": 1.0,
                "y": 1.0,
                "z": 1.0
            },
            "triangles": 768,
            "estimatedDrawCalls": 1,
            "materialCount": 1,
            "hasCollider": true,
            "hasSrpBatcherShader": true,
            "maxSeverity": "Warning",
            "issueIds": [
                "ISS-028",
                "ISS-029"
            ]
        },
        {
            "instanceId": -2478,
            "name": "Overdraw_Orb_12",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_12",
            "kind": "Mesh",
            "center": {
                "x": -3.0,
                "y": 2.8000001907348635,
                "z": 2.5
            },
            "size": {
                "x": 1.0,
                "y": 1.0,
                "z": 1.0
            },
            "triangles": 768,
            "estimatedDrawCalls": 1,
            "materialCount": 1,
            "hasCollider": true,
            "hasSrpBatcherShader": true,
            "maxSeverity": "Warning",
            "issueIds": [
                "ISS-030",
                "ISS-031"
            ]
        },
        {
            "instanceId": -2490,
            "name": "Overdraw_Orb_13",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_13",
            "kind": "Mesh",
            "center": {
                "x": -1.7999999523162842,
                "y": 2.8000001907348635,
                "z": 2.5
            },
            "size": {
                "x": 1.0,
                "y": 1.0,
                "z": 1.0
            },
            "triangles": 768,
            "estimatedDrawCalls": 1,
            "materialCount": 1,
            "hasCollider": true,
            "hasSrpBatcherShader": true,
            "maxSeverity": "Warning",
            "issueIds": [
                "ISS-032",
                "ISS-033"
            ]
        },
        {
            "instanceId": -2502,
            "name": "Overdraw_Orb_14",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_14",
            "kind": "Mesh",
            "center": {
                "x": -0.5999999046325684,
                "y": 2.8000001907348635,
                "z": 2.5
            },
            "size": {
                "x": 1.0,
                "y": 1.0,
                "z": 1.0
            },
            "triangles": 768,
            "estimatedDrawCalls": 1,
            "materialCount": 1,
            "hasCollider": true,
            "hasSrpBatcherShader": true,
            "maxSeverity": "Warning",
            "issueIds": [
                "ISS-034",
                "ISS-035"
            ]
        },
        {
            "instanceId": -2514,
            "name": "Overdraw_Orb_15",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_15",
            "kind": "Mesh",
            "center": {
                "x": 0.6000001430511475,
                "y": 2.8000001907348635,
                "z": 2.5
            },
            "size": {
                "x": 1.0,
                "y": 1.0,
                "z": 1.0
            },
            "triangles": 768,
            "estimatedDrawCalls": 1,
            "materialCount": 1,
            "hasCollider": true,
            "hasSrpBatcherShader": true,
            "maxSeverity": "Warning",
            "issueIds": [
                "ISS-036",
                "ISS-037"
            ]
        },
        {
            "instanceId": -2526,
            "name": "Overdraw_Orb_16",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_16",
            "kind": "Mesh",
            "center": {
                "x": 1.8000001907348633,
                "y": 2.8000001907348635,
                "z": 2.5
            },
            "size": {
                "x": 1.0,
                "y": 1.0,
                "z": 1.0
            },
            "triangles": 768,
            "estimatedDrawCalls": 1,
            "materialCount": 1,
            "hasCollider": true,
            "hasSrpBatcherShader": true,
            "maxSeverity": "Warning",
            "issueIds": [
                "ISS-038",
                "ISS-039"
            ]
        },
        {
            "instanceId": -2538,
            "name": "Overdraw_Orb_17",
            "hierarchyPath": "Unbatched_Transparent_Cluster/Overdraw_Orb_17",
            "kind": "Mesh",
            "center": {
                "x": 3.000000238418579,
                "y": 2.8000001907348635,
                "z": 2.5
            },
            "size": {
                "x": 1.0,
                "y": 1.0,
                "z": 1.0
            },
            "triangles": 768,
            "estimatedDrawCalls": 1,
            "materialCount": 1,
            "hasCollider": true,
            "hasSrpBatcherShader": true,
            "maxSeverity": "Warning",
            "issueIds": [
                "ISS-040",
                "ISS-041"
            ]
        },
        {
            "instanceId": -2550,
            "name": "Realtime_Shadow_Light_1",
            "hierarchyPath": "Realtime_Shadow_Light_1",
            "kind": "Light",
            "center": {
                "x": -2.5,
                "y": 3.200000047683716,
                "z": -1.0
            },
            "size": {
                "x": 6.0,
                "y": 6.0,
                "z": 6.0
            },
            "triangles": 0,
            "estimatedDrawCalls": 0,
            "materialCount": 0,
            "hasCollider": false,
            "hasSrpBatcherShader": false,
            "maxSeverity": "Warning",
            "issueIds": [
                "ISS-046",
                "ISS-047"
            ]
        },
        {
            "instanceId": -2556,
            "name": "Realtime_Shadow_Light_2",
            "hierarchyPath": "Realtime_Shadow_Light_2",
            "kind": "Light",
            "center": {
                "x": 0.0,
                "y": 3.200000047683716,
                "z": -1.0
            },
            "size": {
                "x": 6.0,
                "y": 6.0,
                "z": 6.0
            },
            "triangles": 0,
            "estimatedDrawCalls": 0,
            "materialCount": 0,
            "hasCollider": false,
            "hasSrpBatcherShader": false,
            "maxSeverity": "Warning",
            "issueIds": [
                "ISS-048",
                "ISS-049"
            ]
        },
        {
            "instanceId": -2562,
            "name": "Realtime_Shadow_Light_3",
            "hierarchyPath": "Realtime_Shadow_Light_3",
            "kind": "Light",
            "center": {
                "x": 2.5,
                "y": 3.200000047683716,
                "z": -1.0
            },
            "size": {
                "x": 6.0,
                "y": 6.0,
                "z": 6.0
            },
            "triangles": 0,
            "estimatedDrawCalls": 0,
            "materialCount": 0,
            "hasCollider": false,
            "hasSrpBatcherShader": false,
            "maxSeverity": "Warning",
            "issueIds": [
                "ISS-050",
                "ISS-051"
            ]
        },
        {
            "instanceId": -2270,
            "name": "Main Camera",
            "hierarchyPath": "Main Camera",
            "kind": "Camera",
            "center": {
                "x": 0.0,
                "y": 1.600000023841858,
                "z": -6.0
            },
            "size": {
                "x": 0.5,
                "y": 0.5,
                "z": 0.800000011920929
            },
            "triangles": 0,
            "estimatedDrawCalls": 0,
            "materialCount": 0,
            "hasCollider": false,
            "hasSrpBatcherShader": false,
            "maxSeverity": "Warning",
            "issueIds": [
                "ISS-057",
                "ISS-058"
            ]
        }
    ],
    "visionCaptures": [
        {
            "label": "Main Camera View",
            "cameraPosition": {
                "x": 0.0,
                "y": 1.600000023841858,
                "z": -6.0
            },
            "meanLuminance": 0.3569999933242798,
            "blownHighlightPct": 0.0,
            "crushedShadowPct": 0.0,
            "edgeDensity": 0.4000000059604645,
            "imageBase64": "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"
        },
        {
            "label": "Isometric Scene Overview",
            "cameraPosition": {
                "x": 15.042283058166504,
                "y": 16.406068801879884,
                "z": -15.042283058166504
            },
            "meanLuminance": 0.10000000149011612,
            "blownHighlightPct": 0.0,
            "crushedShadowPct": 0.0,
            "edgeDensity": 0.20000000298023225,
            "imageBase64": "iVBORw0KGgoAAAANSUhEUgAAAoAAAAFoCAIAAABIUN0GAAAgAElEQVR4Ae29CZQt2VUdGG/KzD9V1a9RVSWVSiAhEEgtDBip1IyCdpvVbgYhWIwGM7jVGIOFxCTaNl7YvZBkMIMQs5aNGYSGEnh1r16rDWvhBoHtZUAGjQjQQJVU468/ZOabX+9zzr037o3hvXiZL/Nl5tvx40fce84+59674/3Y/0bEi9e6/a77Mi5kgAyQATJABsjA8TLQPt7m2BoZIANkgAyQATIgDFCA+TkgA2SADJABMrAGBijAayCdTZIBMkAGyAAZoADzM0AGyAAZIANkYA0MUIDXQDqbJANkgAyQATJAAeZngAyQATJABsjAGhigAK+BdDZJBsgAGSADZIACzM8AGSADZIAMkIE1MEABXgPpbJIMkAEyQAbIAAWYnwEyQAbIABkgA2tggAK8BtLZJBkgA2SADJABCjA/A2SADJABMkAG1sAABXgNpLNJMkAGyAAZIAMUYH4GyAAZIANkgAysgQEK8BpIZ5NkgAyQATJABijA/AyQATJABsgAGVgDAxTgNZDOJskAGSADZIAMUID5GSADZIAMkAEysAYGKMBrIJ1NkgEyQAbIABmgAPMzQAbIABkgA2RgDQxQgNdAOpskA2SADJABMkAB5meADJABMkAGyMAaGKAAr4F0NkkGyAAZIANkgALMzwAZIANkgAyQgTUwQAFeA+lskgyQATJABsgABZifATJABsgAGSADa2CAArwG0tkkGSADZIAMkAEKMD8DZIAMkAEyQAbWwAAFeA2ks0kyQAbIABkgAxRgfgbIABkgA2SADKyBAQrwGkhnk2SADJABMkAGKMD8DJABMkAGyAAZWAMDFOA1kM4myQAZIANkgAxQgPkZIANkgAyQATKwBgYowGsgnU2SATJABsgAGaAA8zNABsgAGSADZGANDFCA10A6myQDZIAMkAEyQAHmZ4AMkAEyQAbIwBoYoACvgXQ2SQbIABkgA2SAAszPABkgA2SADJCBNTBAAV4D6WySDJABMkAGyAAFmJ8BMkAGyAAZIANrYIACvAbS2SQZIANkgAyQAQowPwNkgAyQATJABtbAAAV4DaSzSTJABsgAGSADFGB+BsgAGSADZIAMrIEBCvAaSGeTZIAMkAEyQAYowPwMkAEyQAbIABlYAwMU4DWQzibJABkgA2SADFCA+RkgA2SADJABMrAGBijAayCdTZIBMkAGyAAZoADzM0AGyAAZIANkYA0MUIDXQDqbJANkgAyQATJAAeZngAyQATJABsjAGhigAK+BdDZJBsgAGSADZIACzM8AGSADZIAMkIE1MEABXgPpbJIMkAEyQAbIAAWYnwEyQAbIABkgA2tggAK8BtLZJBkgA2SADJABCjA/A2SADJABMkAG1sAABXgNpLNJMkAGyAAZIAMUYH4GyAAZIANkgAysgQEK8BpIZ5NkgAyQATJABijA/AyQATJABsgAGVgDAxTgNZDOJskAGSADZIAMUID5GSADZIAMkAEysAYGKMBrIJ1NkgEyQAbIABmgAPMzQAbIABkgA2RgDQxQgNdAOpskA2SADJABMkAB5meADJABMkAGyMAaGKAAr4F0NkkGyAAZIANkgALMzwAZIANkgAyQgTUwQAFeA+lskgyQATJABsgABZifATJABsgAGSADa2CAArwG0tkkGSADZIAMkAEKMD8DZIAMkAEyQAbWwAAFeA2ks0kyQAbIABkgAxRgfgbIABkgA2SADKyBAQrwGkhnk2SADJABMkAGKMD8DJABMkAGyAAZWAMDFOA1kM4myQAZIANkgAxQgPkZIANkgAyQATKwBgYowGsgnU2SATJABsgAGaAA8zNABsgAGSADZGANDFCA10A6myQDZIAMkAEyQAHmZ4AMkAEyQAbIwBoYoACvgXQ2SQbIABkgA2SAAszPABkgA2SADJCBNTBAAV4D6WySDJABMkAGyAAFmJ8BMkAGyAAZIANrYIACvAbS2SQZIANkgAyQAQowPwNkgAyQATJABtbAAAV4DaSzSTJABsgAGSADFGB+BsgAGSADZIAMrIEBCvAaSGeTZIAMkAEyQAYowPwMkAEyQAbIABlYAwMU4DWQzibJABkgA2SADFCA+RkgA2SADJABMrAGBijAayCdTZIBMkAGyAAZoADzM0AGyAAZIANkYA0MUIDXQDqbJANkgAyQATJAAeZngAyQATJABsjAGhigAK+BdDZJBsgAGSADZIACzM8AGSADZIAMkIE1MEABXgPpbJIMkAEyQAbIAAWYnwEyQAbIABkgA2tggAK8BtLZJBkgA2SADJABCjA/A2SADJABMkAG1sAABXgNpLNJMkAGyAAZIAMUYH4GyAAZIANkgAysgQEK8BpIZ5NkgAyQATJABijA/AyQATJABsgAGVgDAxTgNZDOJskAGSADZIAMUID5GSADZIAMkAEysAYGKMBrIJ1NkgEyQAbIABmgAPMzQAbIABkgA2RgDQxQgNdAOpskA2SADJABMkAB5meADJABMkAGyMAaGKAAr4F0NkkGyAAZIANkgALMzwAZIANkgAyQgTUwQAFeA+lskgyQATJABsgABZifATJABsgAGSADa2CAArwG0tkkGSADZIAMkAEKMD8DZIAMkAEyQAbWwAAFeA2ks0kyQAbIABkgAxRgfgbIABkgA2SADKyBAQrwGkhnk2SADJABMkAGKMD8DJABMkAGyAAZWAMDFOA1kM4myQAZIANkgAxQgPkZIANkgAyQATKwBgYowGsgnU2SATJABsgAGaAA8zNABsgAGSADZGANDFCA10A6myQDZIAMkAEyQAHmZ4AMkAEyQAbIwBoYoACvgXQ2SQbIABkgA2SAAszPABkgA2SADJCBNTBAAV4D6WySDJABMkAGyAAFmJ8BMkAGyAAZIANrYIACvAbS2SQZIANkgAyQAQowPwNk4LQycPNd92M9rb1nv8nAxjPQ3XgGSAAZOH0MxLpr5auPfOj0DYM9JgObzQAFeLOPP0d/qhi4+c5nuv7OZoWOB9fVRz9ccLFKBsjAyWSAAnwyjwt7RQYSBoK+JtaqiiEpw1Xc0EYGThYDFOCTdTzYGzJQYCCW3uK0N4W2oiplOCKDRTJwQhmgAJ/QA8NubTgDN/mrzdWiW7Cq9hZsIBBJTJU5Id7wjxOHfzIZoACfzOPCXm0uA056cznNS7Wk1EFaLfNYzmu8PVzLIB1kYA0MUIDXQDqbJAOVDNx0x31iLz1gVQluZExTWf5rj32kUSxBZIAMHDEDFOAjJpjpycAiBpzuLoIFf+V0N74BHJCVhdAclbiSHxrJwLExQAE+NqrZEBkoMhC0sOjANLhsgiWxhoqIr6tEOhwVK3NlnBBX80IrGTguBijAx8U02yEDnoFLdqk5qKa3u73T0qCvBXe5GiEri61ci/OSTxP+E8AJsaeEezJwTAxQgI+JaDZDBsDApdufITykt2aPnJmouUigsyxVY/tvwXXeIT7y48EGyIBjgALMjwIZOA4GnPSuoqlERH3CVEy9df6+mEjq1s/rj390fii9ZIAMHJ4BCvDhOWQGMlDLwIF1tyiO1kLRanURX+dJdTit1Xay7AjdphKXyaGFDKyKAQrwqphkHjKQMHBRrzYXFTOB1FTymLxk0Pu/8tVP9sez2eymrc5DD/5rHx/BoiK8WmvFl5qXlWROiD3J3JOB1TPQuv0u/erh6jMzIxnYUAYu3qY3evPRp6qY25csfdn3XJu1xtNsNp11JpML2eT+872H3v5jS2aJ4Lka56XIHQu3mDkbjslhmQwcngEK8OE5ZAYyIAxcvO3pR0fE7Gu+/1qrO261ZyrA2WjSGY8uTkfPOdf60Ft+3NqtVtGV96mV3Xj8b1aelQnJwAYywEvQG3jQOeQVM7By6S1MmS9+4/c/3t1pd3q9rD2dtabj6aw3zkadwaj90LDvn6l2b52UsXkp9vuVjnfm/qtx4wnK8EqJZbLNY4ACvHnHnCNeHQPzpbego4ubzQPyEqL2tnqdra2t7lY2a49wFXoynYw6WacNoe0Pxx2XNwrxRb9XIc43izvSBGFjpww34YoYMlDJAAW4khYaycA8Bi74q82icF7lSgG1jhJygWHaa+9s9y53ur1W58lpqz+ZjdqtCWa8mAtP2s/+6u/Y6l78q93xtfFsMp52ppOLndYzL2791Vte7/NqT/KNN8d7keeKCXOFKY6KLrxTiVNiWCMDixmgAC/miAgyEBi4cOu9Uo5ebRFcR1hoZ+1OdkuvfUunM5p1u+NJfzbZn7Qmbaj/dLxz0wcmvb0L58azbIZntEaj/mi4tzu87yte+UjzR7REniv+x1BhsnFGb9cyg/2nZJfXpY/wc8DUZ40BCvBZO6IczxEx4KT3iLLXp4UEbk8G/enOo5P2bpb1W9loNh21ppNsMp2Ot2ajj+5cHra3sike0MLt4clsOJqOhv3h/sOjvr86XZ/9wJ6a/4IYS7tPPnTgxAwkA5vDAJ+C3pxjzZEehIHj1F0/3fR79NcXp9/1z2bdc3gOa5q1J3IPeDzt9zu7u/fccvGJ7Ztm7a1J1hmJfQL1zQbD1nB/e7h/x3Rw7cGfQJrku8AHoeGAMVTiAxLHsM1ggDPgzTjOHOXyDCwlvV4orZm0NqfpxsBn3Hj8I+cuD1q9GSa6kxmuM3f7+5f7V/d7t+5sb19q9wbt3rXRZNSdTTvtKa4Pt6ZZNt7f2zMJx8Xpu7/i1cPxdLvTevgdcm+45uZujXnOEOa6OCGeSw+dm84AZ8Cb/gng+AsMQDNKslgyIKbKVki18urFb/zfdtvbs8l0azQc/sbPIf/2q1+3s33pU85deGzW+RguQQ/Hk8Gg3+9P+nuzvWvnbjw1fcdPX/r6f/rYOBticjwctkbDnSy7c7tz9bcWvcGjSosjW1RsPE5OiBtTReBGMNA5f/HmjRgoB0kGFjFw/vI9vXOXFqHW5n/W137/E/2t/X53NOjOBr3bn/fivfe+c+eBLxxvX+h1e/12d9jbOo8J8GQ8wK3g8XA26p8b7m593ssf3z4/6O1Mur1przuVx7im+5PJrc97YPj+P1rNYEpa7A1+75vZOncT1tH+dW/gngxsNAMU4I0+/By8MXAipTeZYt/+DT/4163u9d4WVHbU7Q06nRvT7NInv2j/l/7F+HP+zvVWB89nDcbjwXjUh/Zigyew+rt3PP2ZT+1cnGyfm+EdHt1uq9PJ2m1cn55hEp1Nn/GCF19/z4o0eP4nKRVi/C+nRxmezxi9m8EA7wFvxnHmKKsYgO5WmY/IlgjqgjYUGwJe8K0/+K7Z9rjT67S7relsCvEcj0fd7tXh4M6v/J7p/tWrMHZ35C2VeAp6hLnvoD3cuzS4euPcc871zm9lnV1MiXuTaRsPSs+wtlqYJu89CRU+niWMJG9uFsjfu/JwbmaJDGwSAxTgTTraHKtnIJz9vWGpfYWeLBG/KLrs/+usM93ZOtfubXW6g2k2mEzHnfasjeespteH49nrX3P5O3/oSvfCuN2Tme1w2NvfvXn3id23/fz5f/6Se3Z2EPLo1tZwMMCTWeNsMp6Ns2kPXyIeTkbyhWadnt71ld93oz9q4/eAe52HH3xd/XDSyWw9rrnHjgVluDljRJ4ZBijAZ+ZQciCNGJgrvWXtK+VsACnFLDAsTNnvdjrdzuVe745O97FJdgXf9cX7KPEk83QymXSe//Xf/e6f+hF85fe+v/+KG9P2zmD/kd/8ZVyRxjLrtBC43e5iPddpb0Owx93dSXcy7sw6GaLR9O3f+qOPDMYfHI0nvUGGrzaNRhf/7nc/40Lvo29JZNgJb/TC6fpRHUSkKcP1fNJzZhmgAJ/ZQ8uBxQx43YXiJHonlcQQBy1XrpQd5A72UF62wdkMb9nIOp3WlqydC5NZZzbBvBZvo8Qk+EJ3dvmb/tkj0/b7pi1cgsYs99yXvvqezvTRt//r2XTy8GyGee2klW23Wxc6LbybA99jwuPSuA3cm40ufddPfnza3u9NJ8PhtCvvl54M9q9Npx/aH93/Va/66G+Gl1l6kuZ2vYFIBzKqufWHKeOEuJogWs8WAxTgs3U8OZoSA+cu3w0bfsS+5Fmxoa6B2B6X5zafAHv4atF05yru22atSYbLzKK7UGXoa2s6eu/2HY93tkcz+6Ek3APGN5H6Hx3273nZK7eH1x7ubcvYx6PhaHRDH5DGi7Lwto7epP/M3vSvdy7gLZed0RgXtFsd3BzGzz3MpsN+fzr7+BBz7OUW1+mk74UMuP1csIRq4uCEOPDCwhlmgE9Bn+GDu+lDO3fL3b2dk/C1onmKNO8g+bjxH//+7G+9ZNBqD2azASark/FohJduDFr9vU+59cLHty+2t891e1tZtzfDc86YLEPL8JzVdHztZ3/o3Eu+qI/SBO/OGuDp6FF/bzrc6+xfw0s8Bp/6+RLY7WF+jAekOyq+rWyKN320VIuf8YIXXXv3sTwmrSyUtdk9L93n15bmfUzoO70McAZ8eo8de17NAHS32rEyqxfGlSWMEtXkvv3GE4/u4MnnLUglpr7ZaNwe7J8f3Hike7m7s3O5u41XVD45yfodXIOWh7NwcXo87d3x8u9+8l+84tZX/ejVVg+/Y4gHpFv93a29q7fdePTKO3790mf83du3d/qYVXc6mAHjqvZo2htNu9NptzXEo9azXXlM2nXoE7/2NXv9ESbTl3rtv/jN10Y9Xlmx+iJFC89LuwO6d+VjK2uMicjACWCAM+ATcBDYhRUxcOgpb436Hb57SIxZ6SHS99/1X5/7nE+4McIV5kFnsLe1f+OW/acGb//F9kv+p+7WuXt73QvdrT08qtVuQ5+z2bSNq9OzUXewP3rvfxm88z/e++wX37v34fPXn7h0tbP35h/ff9+fY0xbX/zVbUx/5d5y7+bx4LL8ugPeMz3Cg9K4mdyaTs/PJv33/Jdn/MPX3nje5z00mj02HD85GD82GJ977ovv//TPufLuP6gnJrmeXA9bzoPrGVjH/RvLhRFNBk4qAxTgk3pk2K/GDJjuNrvaXK+B9Z7GHTla4JN//q4Ln/pFw2F3OoRsbt3Subj7nt/vffZLx1s7025vv9XGu67wJix9NFp+liEb98+Pdp/++S+7+plf8vHO1kPZLY9PL12dZZ3n/O2nfdoDu+9958Uv/NKnOt1hq9UaD2+ejC7NJrvj4QC/5zAezCbD9nR8b2ey/cV//2+y9o1Wa4QnufDFJyizXAbPbkym973wc67++Tsx5lqxrXZUW5tzZzJMJW7OGJEnlgEK8Ik9NOzYYgbqp7wlOS0ZFmc/SYj7v+k1Tz7/C650eoNub9jr9jvta7Ps5k954MKF7Fp3u99q9yGj04m8ghLv6BjhNnEfV5s/6Z57/nLr5v2tc/Ieym531u5M2p1xNuuPRvc8/4HHfurV2Rd82RCPcuEJrckI6rs76g9H++NhPxsPdibDJ9/yc8PP/fJBG98Ztp9TEhLlPVq4yo3nuvAQ2Pv+sAlJFZLbzDQ/uSkxJ8TzWaL3JDPAe8An+eiwb7UM+Bu9qa6mtdrgY3RUCE3UeuP+zj7S6g22el1cYJ61MAfFpeJxp3Nl1Np6ZL9zz/U+bp92eq2snembsKaj/Wy4d25w48Nbz2pvnb/Q7u6Pp6Mxbg/jTVhofjLMJo8Dk2U37199orMlD3aNR63hYDrqY52N97fG/adn4+v/x5vw3PV2p43EuK88keevZUUVm/5sevfLX/noWxb9qEPlpXc/8ogfNUV1z1OFybtkb5+E/ad4ezhmheXTwQBnwKfjOLGXxsC5W57W27mI1e6n+tP40vQsOKkvnS8JsOTYLmzFMDWwfHC3f/MPXett4znnW3vd7Q5msW3xYVIq30SaTn/ph7sv/Gw854zZL75BNOvvtfu75/eujN/6xs4XvOyOnXM3dXrDjvxXG885IwRPW0FP25PhfS940SNveM1tn/mSwWiAQHwDeDbYbfWv7+xfe+Zs8JG3/0r3pS+7CT9u2Gl1W9nWVKJwdxnaiy8W45ktfJ0YltF7j+Qx6SIni+q8Lp18BFk5JQxwBnxKDtTGd3Pn5qeBg+oHZZcnJxe3eTIZo+a1AXUwaJCJUEjDzAxs0R/q+OHeNERqeK1Vq9Pe6Xbu7HT2Wx18jRd4PCjVwk8f4StEaP0N//yOr/+O651tPLbcHfVvHlx78sF/L/YO3h+NLyZ1trtbO/jq8LRzfdIdTrrZuD1tZ3sTXI3Onnzd9z77W35kb/bI9dG4Ndi9fbT71w++7SPSLG76ZsN2q3fu/M2717fHrSuT9lU8H43vHlsfMReGHmuHP+3bfuQju6Mb+wP8EASEGW/8uPt894NvPvjD0kUWtB5YkkajinbW1TkhVja4OR0M4P+yXMjAiWYA0mvqu+pe4qQuKzRPZc9VzajbxQ3irG8n/lCYG2NNAFJuy1mcjKRZZvraDUxdn8iyG61Zr93aas+68lXdqVwQzrJ7/8EPX+88bX92S39yU39y6377GS/8hu+DHS99fnQ2fQK3bCejC+3WTZ3Wdjvr4nvCoqHTbiavotz5Rz/5nt6Fv2jd9/Dsnodn931gcv/lL3+V79/0Kn7fYTS4MBs9rZtd6GQ9vMISF6RlBi4Zemhhlj3tf3/dn49bH2+1rnQ717qdp7Ls4+PZe6+Pbv3yV5VGmg5syZrvVXTYcpMeRk8srpRgXTI94WTguBngJejjZpztNWQAotvduYi1Ib4GhjP04qVS9uaHNVPc+TmqvZY57tLNL/isax28LqM9bmWj6Wws3xaS55xn42F3tH/7S/6Xhzvb/d7WuIu1N5JZcuvKcPr8z3jg8YuX+u3OaAqwPJ+FHyvEFHU82p8O97uDG7tv+Zmd7/2F692tER7OwleBW23MZ6Go++PR7Z/6QP+9f3grfugQSjvFu7PwdPT4Bn7rcIxbybhlPJ7hHvRk9Ize9OLf+XrI7R6myxBbeUALGogN3tiV4bUhT3vB/7j3bnlSOlnisTlHhSkJWbJi6eRuxTm5YcEHtZbkj/BjYoACfExEs5nmDJj0Nscrsl5o6z1xE7UKUOWossXJDlj+9087979e7L3jxtjiQyv77/rD9qd91ihrY0aLR53xPaExbvfiTViDvRfeetNHuhey3jYuMuOlkpifQkehf1DB/dH4tu3J1VYHgj2eQniHg+FgJPd6b7T7N24a7V38iu8cbe3g5xrwFg68PwvzaZ2wyl1evOjymf/DSx56w2u2XvxS6G1/NID67o/wLi18TWmASXF7PLowHj721p8fv+RLRvICS3RWlNfeZiXPTMMgejyb6JPSYSy11FQgKky14XMd+G+cyPCAXyCeSxOdx84ABfjYKWeD9Qw0k96SopYM9S1Ue5qe6Z2sVCcpWJGz0aqd/w/3nvuqS1t4HzMuD3/ppd7fu9j7rRv45m2e4ZOf97wnoL0y8RUxzYb99mDv4vDG3sXbhls7l3tbd/bwpFVnii/1SpA8bIXHlj95uo83Tw4Qhi8m4Umrwd6sfwPvobyw/1T/wTd1Xvry27e2u90upr94/RXe4IHns/CYlbyFQ79PPHjPH03+v/+n97c/ZzQZYg6MCTCmztL0aHgBYvyOX/6UH3rD1ayF28x4vKszlTvTosEqw+gH7m/hlZZ3v+CBG++u/baShMxZKtwVpjkJYpddUKEMx5ywvF4G+BDWevln68JA/S3eVFrT2gq5Q+Im53X5Lb56XL2n3FMdiW5+774LY3ynVt7grIqls1eo15vuuTCaZd/+Mftdwez9v/6LnVl2y8u+eR8/+ovvHI1Ht032H/3t32h/x7/E3LXbwRuw2lv4MaMWRHIywH3aTmvabn10d3D1l1/73G/4hx/uXRpifjsZdwe7lwfXHv/t30SfpgJrt9r4eaX2zqg/mHaujttD3Fvuyk8ND+UGsXRx/PofuO3bX3kdL5QeDbNBvzsaXZ6MHv+tN8N1FU9Td9vbnd5lXJLe6jyFV3lMWuMuLmXjarT8VwDx+3ipZf2iHFS4HZkV7trHryqyVJnCh61/9eNVftrIwPExQAE+Pq7ZUpmBcDZUV3q6TWvl2GO25JKQKm1am98pHZIf15/cfxHXmqG+9pYLPFMlqfBXbqPqtpX9/D0Xv/1hd+EU7uHb32Q/yIs7rI8aGL+zMJ1cm+l7m/FlIVw+bsmPD0ICZxked5ZHtB4+/4n7k9ZoOm6N+9n0fGvrVhix4FL249DtVmtnMrq927o+mvXlYrL8yiEesMKvHWo/ssuv+LEnce0Zv1c4HPYGg51s9oybe49rBvxyEubp2+PB3V15Hmw4ykZ45noCWZYU8pwWrkHrY2IKX2LjScpDcp6LvgNKsn32KMM5xSwdOwN8CvrYKWeDysDOzXdh1TkWTqhyppbTfbymtdhTVz4wtfnJvZQCLltLnlp7QIZY6JqsNrvVhO/7BPyoQctWvMBZ3uEszyfjJwFl7WKLMman7dYbn37pDffiN51cL6DWnVaGL+Zii/X8aG8yGeLlVfsTXCMe7uJaMZ6ZmuK3FEatyfC2O+/tfedPPLV9fnDu/Ojc+cGFS9cvXPxoZ+umr3w1hBEv5NibjPaHfcQ+Nh7dwI8J4/8DeNckVHU22ZrJreidV/7MI93u7vZWf3sLbwK5sdV7NJu96+rw2V/zvThkf/Mj/xhv+BhMx1cnwxt4UYfMumXFU9Z6R3mCbOfb8nhW4OTAhcqD7rIVfcX6nEYhw+n/Audg6SIDK2aA94BXTCjTzWcAoiu34raLzzav4AztG4ZS1S8V7dTgxVztqr8TDHy8ajdsPlvs0W1Z/7/1h59+YQfzXogz4qRgW3zLR4y4DNzCTxv9SX/3kfHwj/GcsSx5egnKsv6f/EH7BS+SFzXj54/0ZwpxoRi3fVvD3UuDa1duffoYz2f1tvCF4Fnb/W8bHcJjWXd/2mdvX+jdQBN4qgt3d0f9fXtEa7g/G+33IORv/dlLPy1iSJUAACAASURBVPAL+/L2Sv19Q2lc/p8kr+HKZrhAPXmvPN689aLPxyux8L+A63hKC8+G6SNigOBJbVzx3p6Nrr/1DdJRW6zTvqbDySsrKRVbCEmLjqRut4ex5R3iQBgLx8AABfgYSGYTwsDOTXcF3a2QwRWTpKLWLGdyJk5DvMvvTQDzmkPDYGsUrUPUjdwLjVcFf8652VaW/dl+/9MunIfuypzRtvJdINFdvO/xD/ZvPDzCLwDK1YE/3re7qlELPutznvvcK5DDyQTfSsJvJWXD/fZg90L/2vPve9bDvYs39bZuw/NZbcyWcZsZuXCBWB+2Gg+v/cIPn//0F+MhZ3mBNKbQgz3MpbPBbnc0uGMyeOZXvuJqu3cOj1XbM1bSD1zYxrNd+rD0bHbXC16Mp6vG7/yd9mc+0J9M8IwWhByp8Iw27gi3JqPeZHR3Z3TjPX8cd7q6nFCaVKrxy1ir0xWtrs4HtZahltjDMsB7wIdlkPHzGYDuAgAlOjLRrU5s1uJpdn5fU28U65KJJbKWai7eQRCUgmP3UG/9Yk761ieuDLLsy2+7TcF697WV/e7165gBAy8TTl0kVrPZPeB4zB/E81nZ7NaXfcsuns+azrqT4a3jXTyf9dF//KPQdXxBaICHnLvty7PpYNq+PsHLszqtcQvfHcLS/4kfvO0fvBJCi1vR0O/OYL833L97NnrowV9rPe8BXBXf2drG09SQUjycdQ2/QYxnu/Aij6yNl2DprwVLkueMrn9w0h7oHHyG12nhndPj6dZkckdr9PBb/50goqWSkvTDoYMr4or1KOWCYsyVQSVX0ZrcSNabI4LiHeIF5NJ9OAYowIfjj9H1DGx76a2HLOspnjXz+HpPjkGpdBovGQReNqoFbeSevOQbyC0oyXzV9Sm3eyT2eN8F3nwBFCaW+BWF33riif1p9iV33vF/XbuGa8WINNl18osv9qhkyIPJeKUzcmMHyZSaLDD03/bLUG9kQ+ZHxdBuT/HOyvH1Wa+Dl2a0WriniwlsL5O7s7hZq6/QkgRb2/d2ARwOnnXtTx9rf8LTtm7+qzf/KOzI05enoacXsuk9vezaBK+lxGugcY9XH9d276GU1t/3Mz/+7G/9kat7f3Ed95BHk/Z0dn4yeeo//IY8JlZaQp9jTwVFRVwikBpbERTnnFMu5HaJilapqxJDhh+Zk40uMnBgBijAB6aOgbUMmPTWuhs5CqdD1Z9GgQkIWZLzdJxVHUVAEu0qeQZf8nsBxGWriMX+Qg9rFnzFCA8bQ4Plbq9ss+1267d3d0V9RUZxrVeeIUa0VTFDlW/zaD5sRARVhhXh2pCvEUPRTfln2cfe8E9n3/X6gTze1cWXdPFAFO724p0ceMYKP/fblQvW2bnv/umHZ60hbgS3u3/W+cz2cHBtsH/3y1/92FtetzUZPAW5HU2608lV/YlgdBUTYFwph36jO3hcGh36rH/yY+/dG70f17Bbz5rORgjYGo+3ZZa8xKLDKuITYuEsgrSegJJKMV19vZjYjl5klas4LcpwPYP0HJQBCvBBmWNciYHD6W50wouKpUZWZ9BWTCjjpIWz+Jxq0VWoIyl0VSavFeMR7YIGy7d+9NasQfECKltEfQWgMiwaDN2TTuoGLoQD4abCoYEwIkVCoHv9azcgvXoDWEQTL/HArw2O9jvDvTtbw6uveuNeq9vDLWe8YquN+THu7s4Gs+mjw/2nf/WrH/o/v7P1Az81wD1pXLuWG8x4l4c8XI1XYeJ5r850dGtnvDvL/mzavtHpQM/RdyCxEfdkdsuXvar/jtdJn5OlzFHijitl1iqCE1BhllwBj/PPKcdZXZaZPMRgIf1rnBDPIY+uJRjgQ1hLkEVoHQOQ3vCAVR0mtUenuKiYYlZWqzsT53Zf8nvXdFLVGafTwLBToD1jFbqLKL/K1LZy+fQtaKrhDCGXoyd4K6SILaQSO/kLbqBp+7PZu/AVXZnf+sSa1N5wgTZcI+b0rQMy/W//qfspL8Qzz3iJhvzWL55wHu51BjduGe/dev+nXuns3ILJsb7AEr8zjEe0ROjlMSvczp2M3/3Omz/jJftQUzzbPB7iJZR4k/QESfDLwZPR+fHwylt+9uZX/+QA82L93wMalym79Vsuc2e3Pv8lfXsRtOtfJRPGQp1rgX1B4mLuxfAF7Sm3+KhjHQ/cO1IWhhBABuoY4Ay4jhnaGzHQeNYbyWxULLdR6TzMiVNjkXVxjgKirhrbpezrfm9jEq1UC3aYokLYkpFhCmt4iN4ECL0Q3R30h91err7yndzZNVzYlVCBhxQPf+A/WzNh+8znvggIBSpKZ4NS+revv+Xl34bns9AKZsC90f5t08Fj7/i1J77nJ9GpFt5a1cLV6PG5GR7Mkq8e4wktfBMZV6cR+9S/ec3FV7wG01xcAM/w2w+jUTYc4iGuc5gNv/2XkHvUbp9HCJ7azqZ7s2l/2hl1JvIiLXwFKZvuhiFrj0JXpWCDd6YF7iQwrSyOTBArmCKHfPjkYxCcDacHhLXlGGjdftd9y0UQTQbw8iN/Oa6ejHCminQjRUeI1LGolpy9BbwgUwkvMWqMPE4vxWVL5FOwC8jNUnJGHyN7nY/mKKc1OrnM+/mNl2T6andKdWJr09jWpKuTYD/3fQqvl1IZe/Ba1xIj6uEP/JG0U1rue+6LkDBvA0WtyAbNy/VhiXnhF7wC01r9P8H0PQ98LlR4PMbLPIYZvsKEt0xP+i38VhLervGbP2Yt3P913/KxWRd3j6HT3cn0pun4yd/6Vbie8f3/5rGss9PpXp7Nzg0HH+uPrmCaPMRVbkyRp+3JZGc2eeZ29te/+nrL02gb8Zbiax0prFhbEJa4k0ox0aL6gNelF1FEf5kBzoDLnNAyj4G50utP/n5fSFRjLqDmVyWH5TnU+dI1kmcqZIurUtZ6MLpCA6NrR9RdxRGzTl1+5Xr76y66G7sYj0ySZYuNqKSseLvkLMNMFMuDT2m0BtapL5wfef8fPf2TXoQbw36x/1PIG7jwmBemty/+4m8fTDr4RSU0Jfemp9nz3/l7uEf8p5/54i6+V4QVL9AYjWWmK++PlEevL37Hj//VaDocj/Eeys6kv5ONelvu8W7gxy184WiMy9c9PF+NN3khZdu9h1Ken85mkG3fmWZ7OyAx1g2n1hFjy+UFYYn7UPNj+3dBGS4fAlrmMMAZ8Bxy6EoYqJFefw7z+zimyhb7F5YXJ8jlZm6yMqxgCTdSkSZ2ubKbH0steP2tV2lYHYlXjA4aIiBq+qiTSqyEZdnXXZIfEbJINIK3XsAI9cULOK7Msrc/qQwgUUdmwA+/v/ZnhTSZbKDBgJeeQpY59Wd9/jd2ty/Ic1T4fUKZEssdX7yHw6bH//VTn4/3eEwH+3hl9E2z0d7b3nD+u9+AZ7iGAI4wr8VbPkZ4THpnNLyzkz3xltei153veS1eo3lhOt2aTvdHk77eLpZHsGQd49J29pYfDx1bWSGiM8pZbY0A1cV5YbkvL1VnSa2U4ZQP1moZ4Ay4lho6jIEq3fW66PcxV1W22D+n3Dg0AqKYnB2Timurylbqhs5AS9ZCBkwKXTIvrqHuC6E/Agwon1he64hJIh5/dmP4t1dbA/zq0S1yudihRQ9nv/SEHyRC2lBfn2HhXifTUPVUg+U2Mx6Mgt7iRwu73dZTe9l5vL8DEoyvFuHVWNnss9/z33//mU/Hzynh/ZF7b3vjLd/10/sz/NIRZs6YDkNLu5ggz6ad4bTz1HTyCV/7fX/1a6/tjQb7uCc8nbXxV94+qT89jIvVGtGTqXT14seWeJsOsRDswgpWZG6UrxCWxOS+5SbH4Z8MlTg5wKyUGKAAlyihwTMQziPeoCek/KzkzdF8Ljc1KlXlssB6TzkxsPl5Mw7MreWgxFIHdHbvnqu+Agp4LYRa5DAQprPydPGkL6+zkKifu9L6tsu4Vizrzz7uL9vKZWP8ulCqpEnHKyvytDRWOSzyJyytaWcbb6yEzI+zyS07UN5sr++uG6MX0NDP/fBH8cT08P7z78qyQdbaaeH7SR3c+73Yau932n28QUt/wXCUTZ8cSSefPrr+l+PtESbuGIZ8VQlv4sBbMaetyaQ3Hd/bHX8oNO4K0h3fJcdPgHh7MHg+c0NVqRCWZ611VGVxttqY2OGuwVtI3l45rf0LogyXmaHFGKAA85NQZCDVXT3xxGcfD6+yeV/tviaoxlybpuRAgooTYUhb8pUMllHSlF1li6HNrgFSjKpSc1G6yzeGg9zh0m2v3cWl3YkoGQC/eEVQ9r4NRLfkmvOy0osEIqhIpEOXknxJ2Mswpqio6q8N4qYw5uCz8/iZhla2P8AbK2VyD/WV+faHdz/rRS//U8yWcU+43R7ipvBwBh3G/wVE2NGpWTbQm7sffOOP3vNN/+hjrS08p43vLkGD8aMQUPKtyfiO1vhDb5YnpQtLOCa5EOcI5Smv2iiiuic5MRUqUQPO47IWHMW2CmmsGsfkAYk1qVQmCf+gqMSV/GyykQK8yUe/OHZ/ptBzSnxi8cAqm/fV7quCqmy1CZo5kDI/RaYh5avL9eDcU8gWqiatVs2N2qJ3qVmF0MzYekGWoqqiaNn5rR7unvZH+E1fzwicuODcFrELsVZquG1NxtJCS35SSSlBRZ/DwteCca0Zr6KUzLMxbjdjj+vS2XSnJ53p4wlofNvIngxrZS/8z3g+a/bHL34pnmeGvOLiMma3Hbjl4rlE6ZPa2UNv+ulnfNu/unr1A/tTedUHXtuxM53u/va/e6yqu36QVT6xlf2OhRBQQBTdARcXqmNi69Jp8oAkTVKJu2BlTojLnGy4hQK84R8AN3w9NWBGFJ9BnKvCtJizUlDJsDjH8gg0kp8ZC+HWgVq3oqviCxFWzbdSctqKndpzk6sGqzSS27RHrR5+KaHdGYzHWGd4ZRXexQFV1O6UN3d/8ks+9r4/KNuD5VnP/gxRMYm369iYsGJKixvP6B3uLePqsGquVPTat+zkwjduB291Z+1ea78vM1/MvUWJW9ld//dvfOyLvqw9hV7LbV5cOEcSrL3ZpJ9lz/7O1z00nH4Iv4J07hPxoFZrNMLcd6fjZ9zarbqxhD5LQVlJLK5SiC7iCu55mUL2OMbli00HzYG4OE1yDJNuU4bDoWCBT0Fv9Gdg+6Y7k7OGJyM+k3jbwn0pqGRYmKIBYEHS5FTn0oktt/uS3wsoL8ciquGmrgqQTVQNZbX5QAW5hOmT1Q6hWSVTPBKUMc3s6ysvUBZVdLi8a2oQc50GfwLUN1UBlwRyKg9Xt577oq/BBecOrjfLV5CxxZeG5GeCpSoXoadygbmVPXZ9erEHAZ795WPyewof/bz/uYVr15gH410c+KLwFG+HHr/g3GR667M+OGnt4z0hmMDj3rJ8fwk/hTTqjceX2639t73WD0E7vuymMO7q8MWgxYg4czW62hrHhXI1NLEmFQTyunRgbwMLB7nJtIE0nb0hb1+6E2s4zdsAcca0tfF4Q4Q/2ZYM5VQxZFG57C/nSywIKC2WxJurEN6XK3HxNKkIM6ZbrZXUF1aor2x1xc8koOKrUpGqW2WHBe+PutBpncdzV7gIrRZF+BQuWMB3P/eB0OFQ+ERVX1QNaHZXxgVj3J2VGbB89QhPLWMRzZQprdjk+WV9HAzb0WR264Vse8upL/JMR7uT4d54tDcZ7eNXHDqTwS2z/n//lTd8ZG88ufJUdzw+38XrONqYymMM+BrVpNO+kWW3ffX3lg9epSUMISkUoIkvVBaDFiNCMhSq0bE1RleUq6HBKhGhgoIsmBDbnNiq3G4UA7wEvVGHWwYruhst7jQQWRYVSxElQzlDA4gFFYFWh5A0XxBSxmNKqcayJ03sgt2uiPZ12UMKtR1TVjWIYkohuMzqzOoQv1uAstFZXZts4XUWeNB4iPut8lUeeaNyjBEkZsfj4X2f+Lfwykip6eu0rF/YBnCxLN83kp9VgB2zXsy25c3PApIL0bggrV9HwlbtSAOXX7b2r0KnIdR4bAtXni9noycefBOcg+tP4tL15OqN7a3e9nZPZtbTtjzEhZdTTqf4ArF2J0rkEx5kHwZmwdVZF4MWI+LOxWjXYoUpjojLAZp3NpiAE2uot3hdOqZuc8oU4E051ivW3XDqqOevAQTBjVABlJ/L6tu1pDVIzZR/m3duFnNCjDSXnTCtHMJgtIagYg6m6itGKcjOyga0ctA3VNEhAMMAEYCLxTu4JQujPhKN11bZCgwsnWzSkx9uAECC5O6utOIWS2iVQlkCZLoLpzyeBUmF0uu8GEnk4jNUFiFQYgFocpfnrT/z9L/3VaMZZuezj7zj159Q6yd9x7/6yyeuznDlOst25dtHU7xBui0/iIhoiLD8+LAu8McdNGO+nefLUaWSjCJdKhIVQAdChEZCsjxNMAGUW0NEKFTjEquryC0hTcXr0oG9s12gAJ/t4yujC9Ib/5NvNuw0Iq1VZlgNJE6dZrRa8WxXrMfxlWWdD8+LinxRMT/NRiqLBlCDpBlQyrBoxewGyGO9ZMpYDIeCG6aEoWipsIMYQxp7MKoYYyvzYl2kFf1jsZpAU4ZkPo+6BCv6i8egIbTyZSKZ0yIJEoveIrVOf9Gcr7mGsPv4b79ZAZpJzeemeH0I3ieCFG188QkOvKUDvzos/5eQYaMNKLAbR57IlQCvc5WwDQ151zSgIv1yiIoE1pM4TQ6qtpb7HnB5KECJVSqqxLg9LPfguZxhBijAZ/jgOukN/7obDzWKiIp14ccGCR1Ai9XnLyC8o4jRs5x3AgdBcXPWkDYqlKNzZ5REWkuqol6iqmqXnVYdxNU1k82rrRlscyV2XgnEeVlc0gT+yLeGdIqq818djoxCAYrJT+NmE7XWErb6H4Q2xiyLCK0+JI0r0pJacPiD6SveeIUpMpr+8GM20fXZpQM2CgCRYPauN/5w56v+CSbOWKDleJALfnHgGWqR+Glb/qcAQ90iLsdLAqmyeUA5XS26AK3AxYjl3dal6hzBWpHWDyWhJseFUOBalOHA1pktUIDP4KHFlNf+Icf/nBeNM8JGxbqow0IaxNc1bXZLkJ+5ArrWERChAGhFguBOC4IMaBTiulNc1UlXNskDTHUr32hSk35rXvVOrEiocuoaEa8ryslav8qrGDzPPNGXWWoqidKCZcCss+K2MSakeK2HvOtKvuQLocRONVhevIUpr81VIc3aeVH5eJH8STOoCOTCbIB71aLZ+BVDyScLpBdrZzq62BrZe6zNrhGuOHcXRiMorRS6k0QnaO+pCIhxC9zIUkQsiLZ2AyiPDqaKnL6zsq/GeavNhgHjhDgm7WyU3T+bszEYjsIY8P9ym/ABrK1+Pzc4Qtclr4cEz9wm6vJW2mszaVtlb9GiiofMid1VEltl6zjT6ipCWVxF50RBsYXC6QugpSoXePU+Kf7hqVGEy1b1iF6H1Ro1AxLBrknbrd4O3tSBmge4gryKSuay6YIWulv6VWCoIy47QyChmdjhyWep4Pu++msM8iVfPAUNjcY2pPj4X/5+KBcK1976s+cm+63JYDoZjv2KMiw708GTb/7pBI+UYVVH6H8Ciyq+EyHMChGiprggYIEbSWNEsY3gKzpCPSBQyJdqa+73pYDzhqg7uYmlM8IAZ8Bn5EAuOQx/bvD7OeGHgtQE15hFX5oteQK7llsdZajGSZEEER7u95o6VKTg/7pG1Seq6RXXJFYtKqhqF7BgwvNWUvDD0BSWTky+qnvD2AxYfJjA4gs/rXP4Si6+dGuCC6DMfS1D2OLbTF28zxKXrrHohWORVylD+2FAKggwLiDDpJNgVxCIX6x1Xyvuh2//+Utf9s17rd4EMi89y7qz6flsvPe2XyhCo7ofXmRKi3MbLTgXJgskuzaKAXG+og8hte5aRzyWalCwVrQXohuBApqF08kABfh0Hre5vR5ef3Qr/a6Rh/t/1H7v7RX7RZB6f5Wnyra4UT0/LQwVaYnOZFHRTp+pRMdgKSMayrHMAnR5RQI3R5X5rqQERue7atcWVH+lJbvsjNZR0K3Io1wd1iyyDSd+UUmtyk4uDkt/scUDx1s7s962vHhSX02l8eoTLcQ9WXyd2IVqvEYJVXL9WRJoJr0c7f5TgLJ128K0Wb9BnCxu54tS3X/wl4G/60u/dpi18bDYE+/4lV1x50uczfUod1aUojYqvCVTAR63VsKqYV5A7KvIVOuudcRdCKA8czABl1vjIJQNhH/UBTurZ4ABCvAZOIgVQ4g02P8j9/sKtDcdHFITWWP27VXv86BQqj05+QyGVFhVEGxRirTmUxxib7qFJtCIrE59ZforE0Ot6l7bwB1ZPavCjIK73Csot4iKqpJKXYq6iEXwwMlWn6VC0Kzby2Z4DFkscCtYdppNCi5cDHIF2pLZznIDIuHit4YQ7INgkDd4LF4ef8ev1oGQS/JrE1HeOvgh7YUW0OyCJQ5I0LUOSxjcSRB8tY7QkYCAJY8O1twUIqi+gYozVqAAn7EDmg9HNfiO/HyQe4ql8E+/6MjrNZAqc5UtT1RVWhwREBUnp6qMakuDrFaKh7lmEiyeKHeh6pxAGMgKkDG9FKtzX725C4u4nAajrCIqp2mncnh6GKmhiJg3y9zUtNOSWm64sZjuiohaVREQXaRCdnmWCnnkGWaBStFgKAoEFTShwSijKZFioCDh6sZ7KAWEsrRj+qyZNEvtxhqpdatDctrwNT9seVRecjlKhjQ3ci23xPkWB9eiax3oTa2v1hEPIYDy3gUTcGKl+saEnbEyBfiMHdBkOMPrj21dvCMx+Ur8r9zbCvsaSJW5ylbIFleXhEehFpmfrCIXivBWueyqrbpqEPWxtUkRIm1pe9YotrKq2GAjz15ZGVvVObgB0CGI6OoqBdFC/PHSqyiIJbLrYtmBEY0UpySJpFeqXoPV46NMerVJFEVi8c3fNl757K52K841I30QHZd++Aat+dAPq8q2wpQ78xJ6ilTyN1rycUXGpsW6htMmarIVghfEBHQRV+tAs8GHchIXHIk17mg1YoZ/wjGK5TPGAP4vzOUsMzC8kfwDxj9zW+vHXAOpMlfZ6hIHLAqHXeaksGZKDRTNcQYpF2TBTyBLeXJDOJNaATKDQl52VRFeUWK9H2yXo02YdSteXXHP1hWwgwWL7OMFuQ3qvYJQnHgMj7do4RFrtWoK2diigOzR9/+/eOuzXInW55/xyDPKqGG4stOaVnxY6dNS5DEHJiVpzl8AyB0aLL1b+WLdCttG+QMahXlLLa7WYdmCO0kerChULwEhc9/kH281ntbTzAAF+DQfvWZ9hwZH/6jrYqogwYaCX6ps3lexD/AKX4UpwBcVoJgF0YyzIbq8OGOlT9HmqffnKWW6qovJiRMV3WHjVlVMUVadDUMtvRKLctpqXsGLRe2Kt7JLZDtBCEywhraidENcWpMtWsFXlLDVtBKhAQ7y6Pv/oyiuX1SIVX6FziDIGJ2unmJfl/xzFrSFEeGpa/3NJbQb4uxoWbU2AdyrWaJm/YGanzgOmIesxQVHRXStr9ahSai+FVyeORMvQZ+5Q1o1oNGNx3rV16JxEigtTW2lQGeoiq/ENgZWRsMIgVDpUX9emgMHXtXTS2geJLnymqZA/wqWusyCk9Vkz8reIloodvsjigAkGpM7raKlUtWLyIJAXVkRm8CiLsDrq9AzidXx6w6XjeUKNcLdVh7Jck9q+SR6nRppH/vA70B/73zuS6UFezNl1AoAyaK9cRbpVMUCs1srAXEGiS7WQ0ZEq68yS0AtXyg0uCB9jJ4HDbgEVG21PgcfqguCCheulh8zI04HAxTg03GcDt/LVIPjc4HmLhmsxRpzZXeaYZuhKhuoNIZ8Mt3C4s9saa0ytGSELqkiigPxTqkDTE2h5gu+wbwOS8UqYofFJFaKWtUnobCJDCiKjKpf9NkvfkThfx1OdYPu6mPQpsSizqrFMhDgvHJrQTqRPfb+34Hnzk96qbxDEij/34/qQVofrAe+P4iTGbwbl7c6EfXVNMRbq/ce6/cJKiIisS9fidMvyBqg83ABhK7kuGpr6G2126z4pxpwLJxtBvAviMumMKD/sPFvPPrHb7XIAC6CLTXXsRTgdYClM9YnmudxvbXueGB5CCJtIkpFGizCTqBRlBYV7lMmgXEUYm3FTmTJr1L1LpMrX0UNMJFkt5UgLFYXX7IqSiEao3kVaiHaCupSszSyAxT/yO3qN6qQWzGKWbaYDcvLr/Q2cH5hWuTaOJKtrkKYLQjHFWb8bGLPrnVLttql0lVpRIo6u2ZH+4U1abTgK1QTaFyJcbG9WF4alyQI0Yk1VBI31TfwsgkFzoA34SiXxoh/8qWlylYC5YYG8EWQgn/u+TdveE4JCV0SS718xmQO7CeFeYt5AyIHJnPmjZuKy/CiaqvvnOsljDbNlSmqLE48raRNuVm9evONBtr0V43SE6ikfeFIRm7pLMAzgeTSTBiBTXkx5X/8A78Lkb1DrkgjEplEfvP/cmgAArGKiuusN85s5XhrrYhF286rMaiqrPAqR7VN4FEI2qldIphgqqExqBph+RvhAijJVG0N3Q7uYGHhjDNAAT7jB7gwvNGNx3sXbo+NS/6jXwSv99d7XHfKAHc/NO5udTk/yyFJoWJpc6MTIQWKbDl8Epi2ErmiYoOrtnmjvoS9v8rtxBXtq5CbmsMvBSfMWra+SMN2JTnqm2a16arqK0BYFBfEVprRjOoUHyBmU7BKbaslV6RFhr9Q+TD9nT30/t8z0cWbPrQtidA8GlpTFh+WgLNqutUepaYla6X0sSF0tjrpYmhANM1UiwuZ0JUcVG3N8M+zuse0nlEGeAn6jB7Y+mGNduUfOc4AttYDgydg49NG8GohQFIzavWeElQMAS6FuFKJ9kYDuhoq+eIrfh9jnK3oMkUzoCgR/CZI5azaX99p787z5SXvY59BlwAAIABJREFUS/f5CVlLUGIVOtkWV3WJ0Qq6R1Cw6MndotAGzJJCjLaqLS2L38EwAoG1Wo+//3f1GWlQP33sA/9pp5PttLMtvYgtaF1CAbW47Ny2WzTyRf4kWbmyKBz+sJajE0vAVecM7iSoXGmEqwZ5K9W3TOuZt7Ruv+u+Mz9IDrDMQDedB5cBTluqHLkN546apd5TDlgGO+eknyd2upDLg5byqkcGs4qRWA3jtEmrKJvR3T01bXPPH7nv78JlM0X5Gq7eZ5UvAuEn+pxdRVMETltw387B1LSF3+PF4CfyRLSt8jIsTJG1Cg2Rq8YASEH/KyBMoWD/MxGHLGaS/67YqgjZWEFCJM62itdA9Vs+BVruCKZfStJA+N0yp6CpclxAmqlQTcB5kC/N3ZdTzYXHTjuSsaW6vAC3wB1yLsYFhP23OESysCEM8BL0hhzo4jDHu4/XaPCi81u9v95TbB2n+bKpocUiw5mrKspBsHMwNYSrzWmI+KBwhsxDpId5I5BdUTEYDApxEyWGzQK1bqPSIGBV9QQgSI1NMgLgkL4V2eMv0LKVDBqLrXQYG/0ekSRx16JdEThLJTAsVkGz8EeL1TSXjU0ySgppyOUUuXejQjz+FyEQLHpjWBNYliithUcGTZfUG1VKiedGldHS14VLHDYvYAEuuOflQGcW4wyBf4wLu07AmWSAAnwmD2ujQaUaHE4WNbH1/npPOVUDbAMI8gbJqT8HIpEJn++GU01f1ROkhovumMyZL+iqNORcaNA1FdLksEgCAcfq8pi8iYJJLP6aK2B8wYmuSa9Ngk21YQlRmtPVJJ1kQwIpplqrkm0tqVYLV07GxSqdVYsMyaeQRGJUxlRvDSLJMU23bug4MBqQol44V7ZUJLQhpC1U2RRR50De6iUOqAUhNOAqQPN8casBB2MxDdU3ZmrTyhTgTTviyXhVg29LTIVKfOpIXfWeFCe1udi5znIuZ/FRuTBWQAUE6cnPeSI+pVOgdi+BaRhwiM9jkUrrIlp5Ep0fahVOkSaJkK1WNbXY1acip0lSrzYEkZMokTrZSsvStrWvJdNFnaHCEXwoaL+kEbdYEUHokE+h/dKeq1cH4fGKRMXAhS3s5hclFg3W7sk4RYsR5KMVpslDCApLLz5DObDeU8Z6SyEGfa1YYlA1AkHzQPN8hfYCVBqi+hbY2bQqH8LatCNeHO9494miCXWcJWwt+eo9JWiTLOF0VI5uaFHRUyWoC0idaYv5KKEm6jK/L7o9dqpl0oSZYrAaxYC/0SoJbcULlqdSlB8fdDADazZVa5VkOSc79RWhww1lUTv9gaWoYHb5f4VbRflUJSPx8EWBeF+5YGHpVgQ1t/g8aos2Yg8dsMTqrcNHodVF4UXXaveKrKEVFKqXgKh2m3UeaJ4vzjmj+sZ0bGaZM+DNPO7JqKHB3Qs6D649K5nqJFE1lRWkqMm8wAx9M1Gowon42YwSXqmgulAqNEbwALuy6qdMBMU0xW1SeKUGk+RU7ZIqarZCd6Gf4oNFcFoQLzBhlUBUJalsxC5bRcuMU8OxE6/7K4lcm7CEmmtL+6lRbiOBghegBlpBumDZI7vAdJ4tQdotC3Tta5IoSCMlnYxBFutvipBU6qzY1DoSbDNUErKgEmd0dMQRC9wGDaB5CSp8mPtW/cc3bp/lDWCAM+ANOMgNhiing3AuifCw2RrZ6oo1wGVS1KVuaJemanqBDInUaL2U1s2CkcP5pZRnNLs6ZRNEBY0qyKHxkme8VUpmvZrPCjb31bKCXYj8FqHGioh6SUZqL8CttsiwXyHGoYyCLAjTjcZIl3SFSR3ittWUXctmhENd8VbCzCi6Wxhuyp86A0binMUS+IYlX/2iI693H6PHeqJDqGp1gRsh8xAlH9W3iuRNtHEGvIlHfeGYa09Exch6YL2nmMOdunOzqkBeXbYkLeu8TdQmXaAhkcTkfuusg4eJqu+Y2c2syZFdpMeeWBLJ10kw9ihDUNvY67QVFq1KIkGhM/JXKgYQVVarImX6a3Lr1RI+ccvGxVtRK9gIXH0I0HmnoiXCxQjGhycmc6hXO+Rb0KRAoicK8XbXPmzOIoAkictV2Bm6YJSqMlJhDyZE5kuDlnLwoUqhpaT9kHKBG7h5iOAL+VjYbAYowJt9/KPRj/ee6Jyf+0BWDq4/kdR78ujoJBUbQ7mQo/pMGNA1BSSxS6EmYQEldq9mUBCb8wUvCgrwCK1Lf/TasKpP7hJxxUwXt2T1Fq9ooDQpf1WJpYxLTLgKrVNVCVRZk9khJseWFEnErKuV8RS0JRG7DF4JMBZcULjq7XTSVFiRGiEp/YJAadicfuuc5tCtwnKgimsI9SlcmOwUENULRctUMMZVnSILyiFLASWDRBsLcZ5G5XKuxYnimAr0Aje6FRCFaPxDa9RpgjaAAQrwBhzkxkOcLNbgcFZJk9aYU1B+SirY51fj3IVz2cJAwSM+DdOEJlSqZMAUAPo1GxPnKFrAQAIrkz/V2zgQTlMlFKb6pg4RVEkl+qgtiBI7jP4vwBIK3o1Ef6MQQXYD2OIK/0cAGtlU6SW55BUZloK5XCqDOaOM1nuxB9i6EbBi9BUFStUXrJuuqijz+ADsc0NeEndaiwK0KG1Is3Omw2mCtObShY4X01eiDVRw1aYooKtxIdkCN5Lhn1ixl6xvMAOd8xdv3uDhc+hFBmaj/XbvfNFadx4NZ55SQDA0gARsZaE6gepgJb7C6M6L6enR12Tv/0qs2b1FdM0s2ElZr/maRYp5Sdt1bokSrG0EJkWItqwqrloWiBkxVZa3YgmyjV880IJGKUAbloyyWIsIE+0S5ZKCSKRImRoFghVXwq0gWdWFHQpuq5FW1bzYCNVi0YLsXdWKoarzfG9TvK9EgWKKDl1UDOAAUBGOzHExzR976sryf5MDL02bW4CrdlN9D3xczmogZ8Bn9cgefFzRPLjmVFZjLjTZDHXAoDBn0lNd9fkupEZPBOF2zuxrxb25xVrywOBERZXMVVHGjBgqpxeiESdyiPdQYl4r6mgrSqKlYTHNgcFsckVa/QGiBYsOQZJbA6Q1i5RxqRlqa+orVbFJAkEr0iroAAowRlUpxosRa2mRxNySwwGLeImtdFUB44bijL65xJ8nLprn1cMHw4Pqcnt/ug+9XhC2AFfhpvqmTLMmDHAGzM9BBQM6Dz5XdISzStGR1Juh4pDlI+JoX47OmFHRe7F31tTpa6JosujOG12ITWvFaTNIKXiI7H3NcK5miVzFhBgSiaFi1QvOKAtGtrBLQjc5dlUzhiYB9YuJMATMFBd6LwXZIpdtpYD/AWi0WrTn4rV+CVIXt0O59igESCgUQ+tjDVnaNnp+C1GFFkt5ckNt73OIlZqndJFNA+biJntPFjvCOhnIMs6A+SmoZgCnjM75W8XX7NzWDBW3VYooGWJ0dTk661m0GqJiFOasoRUPtT2EMEoWhQkBiBGvzAJVyeICHJjp4scYsMCvt4chnpA9ewLL5ZVpMRZVZIFpTjVJiAmjppWK6KfLB6g2KVUsqFhQECdYtAyU6byDaVcNK113VnQDRbmI7NKIXSJRDTAUpewQHljca2QOc1XbeWxilErabsldMNSmSXENYRoUYzHIxUsIWICux1F9F7O8qQjOgDf1yDcYt8yDu6V5cBoYTjupeU4tjUhrc8IWu6ITZHUxSuEAHuf3ghC507oZ3VZ2okryVxc3t3UWq6nP4nWyicGZJsooZforCeRVz7r6ebBNSyUszIOtBYAlxDcp2ZUuyaLqKBEi16LBuOOLR7LFhYL9WJMYJVoB0hfJgEUsskp6rcpWlzny6GIt0OOr95q15FJrvin5S4Y5aWJsNSxGoBx6X7Dn1cWIgG0KVRzVN/DGQpkBCnCZE1pyBmZjPJNVocGNznpRmryI0pLBSWyTij9B+j1ioqLP4Eze4/cGFY1KLaZkYsPfoIm+oHAXYDvdqvohxKQXYfoVI5dDZFhzqVeSOou2YBvZGhx+4U0UF3NTiRNBFcUUxVVxhQuKi0e4RHe9+lpZOyKd1YIegCDD2oKkxh8s2mJBiaWhysXPkiud3uhj/d7bG+/rA+s9DZLrSEu4amsJJoaF0Mk+rzxXMkejY4ACzI/CAgZiDV7yfJfC09qCVlfi1hNkepZMaq7ibX5vJ9YKDfZn3FicJUiULeysAosWTFxt6LIV2RTdlemvACRSMKK+kcVlhEkWlx4lSK9OeV1B1VcFWObE2qZps8x9MQ+2BuzyuG9ZjWEEllpbCZvSgYrkOPflpRAohaJZ6v5vhb8IF4gsTZS9LtYyLLet4sETvzhTZTTVdzFxG4/gPeCN/wg0IGDJM10KT2sNWlsdRJsWRcpPpdYbd8JERUre5qpqkDkfxC4IlXYqB0D5NIfeUY3SCwxKKK/mkHhDOaTTUUsCn4sV6cUfNctWU8f6g3CYbTGAajDMoqmyapuuqpedYZSs4pWJs/RI4hGNApLhpjVqEGa5e53N8L8BGau2ArRiQ5uhbcngFwf1Vb/PsfEAkN0D0n21GT1IYZW1JpjKwGpjSGeDd6BqazlDU1w5kpbNZoAz4M0+/s1Gj0lwq+pCdCk6nIhqz7mlkOMzVM0qpfXklBspbm73kbBYMUdJyddU7hzWz2hRhepJIyio+KHFiCaLVe3zka4NJUb6oGjrjE1/ZetXKL3Nfe0qtG5FQZFRJsE6Om1eO2FZzOjKUXbfsdC9UNC+yEaDymb1qznfhJgauM8WcL75yFBXrE9ZF3Egu6crDa62pphsyovPBUZYrWKAAlzFCm0lBuZqcHQ+jIqlHCfD4OXS98adT/PTagTwxvDEVR7klNNraqSaFlRUVpVhCQdDMiEVhZYZtmwtqwiwxsrG/9UI75BJquh4rr6SwEQXWylIOim457DsaSzpi6qy5HWzYdem7cIWbi27Luk81pUdxtf8PoT6Quqon84muKgSFX3KdL8QkMJXUdPDUkpUbQWM6lviioZqBijA1bzQWmagpMHRmTAqlgNPoMXNNvOexYIX6aArApdrsDvv+l2eyj8KDRFUo2mwtGGiJ+IIh/qEsKTNAJZCXlEJhKbKZWRRX6xOgJ3uqhjj+WeZCqsG+1u/ps3SmsyDpS09SNpt09mofXGpOxRQVQMcziXSrjXZaJpQM0TudY7UkNZ8htSa1qL8vrgQ4IFHti+OHA0lJqrvkVF/BhNTgM/gQT26IXkN9qdBv19ViwfIl5z8lumHBBaDVadCEi+DHpVqsPMGp6bTGnA2ENFEWEz9sPUyCK+teQ/yli2FdMKyWAOSRlZVX1xbhu5mU9mK9OqUV1xyQ1ddsNhDWDothsvCrTs2QMlb5Nv3yjlSd1JLKqU80oIiUpg17J11vhyVlJaEJ7FHUhECC0uL6ltghNX5DFCA5/NDb5EB0eBFXw4uxsytH8WJteLcWNMHQaZoJ6yG95UACSJsgWpX8dSSjMVJqWmdWGG0uauOFJawil29ISqP9+3LRFR0160yDfUyHNRXjSbD2GrLOj9294DNogl9F/IKSjKx1VW9UnbPh4W6+q1HSaQEuz+RF0YXmRiVIWdx/0NJ/NKHU7n4gU33r5zK/rPT62OAArw+7k9ty7Nx//AafDxnW39uXMC1wCKol12N8pXID5GNahqsG8shd3ZlMYyps1dlnYqGWFdwLWjN+yzAq68KtUivqK/qscqtWqbYysTXrTIJBkYfv8IFb5kKW0g0wJx7lHxF9lY1S7S1og6quJEehsWFRJaCS6pJRPAvKFSlXBByzO5pn+p7zJSfheYowGfhKB7/GA6swes6k3phq6VKAClIa87kBDRARDO9Kw/UeZ25zOmfhZZWkcJnERKiqnixeK8U8ddmzVBTQeOvSS9cJsOqslP8hJJYRHRtZqyxJsZIor3QQOsPMuWCaYfCttqANaMAaU/AOTov5RGKKGyct2C1nsTpAkACaoIcRr35AELksoXKVlaQF09dUX2XPRjEKwMUYH4QDsjAUhpcee47YMOHCJt/tnXeCKTFvG4SGWAlDVZ/5HYKiCvEEMm425ZILtQCnQuzJbQEurXZooqrXifWKa8pcVDc6KavKLHeBnZ5DYOGpXHXBd1ZZ7D1qxlcJ71RAp0j7ryUxez/Fn2hHsdG4NgcsLWFerQjujZSHfXhFXGNMpbiqL4lSmhoygAFuClTxJUZWKjBS53+yvnrLXMSLz6LLkQIIAIFoRWzt3tMMJirqMESqyF61VrLIQIF/IFXZc7h3JhlgPBALjED1oLeLnbzYKes8OoFZ60iHkhoPabCePLZXaxGGhNsl9dprFNWVXWVUrQnTdpPNXiLGnxgvq8mX8NzUFLyvsrISqOFz3El+YWhZGkcmESFSjFdcJQKVN8SJTQswQDfhLUEWYQ2ZOCQp7+qVprfOUwbd6fS5IwaEIk1ahUAufDr3WjbF6FuYkfVYZx4BhlVtYQC2nxTIvEHIRIoF6SlpnVpTtJqQkuPF1IhDgDZAiVYTawRvjtONK27qCCbrthIjNojjKb2du+2YGyd19Ut2DsliV+0KJuSUWyGiuC5UbsUPDJeAzfYNkfGWTXK+GzQRg0kNH3YRDX5aSYDxgAFmJ+EQzGAGUB757KlCKetQ2WMg+PTfWxvXnZ9Cqfl5IwKa1KP0orLYhXhkboXaZRA8yMI6iqzTs0mXXY+EWPRX61CUa2OYJVjiXdpLZu4nUUmoiLiFiSZFWyZpHGE6qoITayh1iPdSi7JKE2YWYq6RFVvch7ZRd7Iqu0Hp3eUw82iWx2eR9q+Dp+ipFZGljEFSxQSFYXUgy/zE3H6e3BmGakM8BI0PwiHZQAXorMVfjEJsnHUizsn56fmvFTVtHgjhMqlswSzYlwtlLXgg1WhfSJDqsRaOhm1GnX45nbTTbFAxqcuRrRJlBjaKlebraC3fsWi2VR2HY1aRoRWZaPpsJnJi6Ch9JJOVinIS6EVYkYp4q96badlKTqHw6slsklXNdLCzR2X6ywuUd0OKZA6TZTUpOH5y2LE/Hh4LQXVdyFRBCxkgAK8kCICGjBw+C8myfn/2Bd3Nk53Vb0QhEOJ22mwNwaP3ugVAJa8HEooWCINcIrs85p0wuOSGyEmscYNymoUTCS9orsShbVQsGm5gNEf/FXBlb5pWasoq1XEOGAUIVX8la3upOgWQ/qa7D1C9r4sdvSqbolhBUwxS8EdVeckiVBaLHalWC/i59ZnfOx5Lj90NmSAAtyQKMIWMXAADW5+ol3U+GH97mwsu7oTcwTJW3NiqT4PkL0ro2Aya8IbedSe170ye0HRy9Fwax4YoaxeXFV61QKvN+JpLBNwtcABl/UyFExHJZeb9Yqu6uoLqsTeKNEoC1y26WIOs6lyO6xapM8+xu/T8Nwf2T3U7yNXVbEhrCpUbcqs9yYVb6zdU31rqaFjSQYowEsSRvgcBpprcNVZfU7iY3K587Ds5pySC+5Yg62fCohQfqorWe2P4Azloi3QrCaZcAsCW6e4FuBu6MbSK0i50ezFWMKkHMmcqBUoV4VV0ZWS+MWIa9EKVYPareqCJJEsUtUlFNK6mSWtX6JiHu2d0d7j/D5y1RSbI2sSpGYjWmx5KUXkNapvzgVLh2aAAnxoCpkgZmC+Bsen5zhqReU55+XFZ9a4Dw6dK2fstHLqsxlugnJzX1FH2H3GvOAc4vPQqJOqoF56TRXh1cepnLhKVVa77+vV10uvSyVibn/Qjsx8QZHMgJUpKWtqsStKLWryLgmQsl81g5iwWBYr21Yn7rHBmxObplRLXrJ2ElhdJQqqgxzUHlirSUD1rSGG5gMyQAE+IHEMq2WgrMFyyjyq0+YB8rrTbO0AvMOfjuvwBQ22sNjohVU8edlKmjQqmk67pq1FbONVkqjigkwPUPXVh53F5abT6jWE0q70u2Ng6ouKewLLSS9wosoqw9IHLbrOuEhXM68AFKa76OiKNV3KFvGn1rSWxvtaE4zHHnrv2HM7S0f1PTStTFBkgAJcZIT1FTAQNLg8SVpB9sLZ++AZk/NrXRp/Lp4DjkVXdDCGxrVQjoVX2w1Xor2IitbqYrqTz3pNfeFVAB7LcrqrllyYXbRTOjkMKq6qslbWabDYpaoALaPu/0hdmtetFHQxmzqk7vtpwQYJTleNd+VPRMgcwwrlJphCyGqqbngtqu9q+GSWlAEKcMoHa6tiABrc2VlVMuQ50lNwriJzeiygRFtjbOrI7/Q6jLr9yTxgzRqqIt2GCQLtqprF3eWFyT0CreInTYnu2gqfhMhfLI4z2wVZhdraM886CQbIy7PiXFWDfaBlcxLuKj570kbwVRYcNPFV2RIAKk0wxZiV1meDp1aaj8nIgGOAL+LgR+HkMnBsZ15ryMlWHR8A2Rd6ROCKWBGx3AoV09u1ipIN3PIeLA2DAJrASkFu64odyoudaqGlVqPGeQUCQiHyvwCEoiwY3UoZ3xSW3wNWBVagjUPTuyHBjD+6lVxYp1b1IEsrIOmLbJEzD7aS2oNZgFqJLT5G8whCDJWAgKwrHCyqLhvtZOBEMcAZ8Ik6HGerMxP8auFBJsFrP+eaBM47GILIZ64FpHf4NEGY1WFWP9e1LJpOswBr4QqToq3Snq5W8NtwzRleoU2jsLdFLPjrVxVtq8pbOEQ3RYadRasaAAus5vWJTGTFGBZXjk3Bpzml5r1+HyFyZ2IMlcqQ4D22Aqe/x0b1BjZEAd7Ag36MQ15Gg0/ICdfYSZWsijGPCPKagBKrVDwcIukEOsixuDzEq68HmabixxU0O7wAWyophBm5mnQjLBoABU+p7K2siusmwdGFaFXfIMYKDrEh2Arerq1oiHbNbYJX6kklRi1wzo0r5jnSOtX3SOllcgowPwNHzEADDT45J9wCF0HJCvak6rUzMaISi65W4mxBYMXoMxTUFy7vldwhPNjNqHY/FQ4giXAXwlV0tQqLTXylIPqot4Ej9fUTX3wzGG78kUOjRtn742T7UFUINuniwbBGRYcpW0LwHFfALCzMT5KSVJuM6ltLDR0rYoACvCIimWYOAzUaPP8sOSff8bsWnLJzrS0Bcxd6HWRXRmAzYBfgYX4vcisudYeNFszuFVfzGJOm37ne2VVpFU4ATE0FqYIK+ZT3b6ge21QYFoGZ3KpdsJZagmTxtdyeGBUjloCLQrwzTxIsoRDFBdsShWXDjc/KBqi+lbTQuFoGKMCr5ZPZahiINHjZs2RNxuM2zzlZW1e8/qGWYKXiDU5ftepsYvIQL7/Or9UI5oZsFr81wXQtgFuH98oHN4yyOqAriF0tYQs99o9c+RBt0I6XmKIqit7g7PnOOar91VaXOfQ9T9akNCdnk3BgCg1TfRvyRtghGaAAH5JAhjdmYIIfTTrIM1mNG5gLDCfpwrl2blDB2STUy3CClUpk0GpuCyEGQdUVQvPeImnM5/PFVQzROfURbBsxtmFFScup9HptVolV6Y2kGi1KHvlrGylEpbyosIBVWAIsxDlA2GkLoVYo+DGn5rkhKbRxDS1RfRuzReBhGaAAH5ZBxi/BwLFpsDs3L3mK9vI1Z0TVUpAGBFFUc5pUa3mS6Jq0GeNYc8Lu8KkM29jgglw6gLYndj9u7KPViav5UXEueSJabFKNjJpMM3ljCLSCAZLG8oo4JatfUI476c1uHyMLrnJVwXOSlSOWsfArv8uwRewhGaAAH5JAhi/JwBFpcH4Kz0tL9iyF52f4vBQQFabg04IAiqBIW2MptUCx+KDIG7IiOOSLEjkjLBg2AG7wCvVEuD12VjKVRWYr2PeRpBqteVXV17ohEp0vUgkJzRz74zK8ed/yDK5UQJb8iaEKHIhJkAepUH0PwhpjDs4ABfjg3DHygAysSoOTk3FSOWDH6sLyM3xeAjaplGKdNwJpMa9X6qimFYz9xTYPUMGzKBut6W7oibocD7YL27ggZT+pxcVoVN2aG6uUVVOYHGvRYfwu7JG9YrGQsqPOXkA2hKVsFXIsqlJ9FzFE/8oZ4JuwVk4pEx49A+583Pi0fMgehXb03qpP5t9s5euFPYJEOy1WVVQtea7Y5WId2GN0j+vLpsH61mcVTGRWEy4dY48Vz0/ZFnnsG8PSMkyawcDShJ/OYp/Pg2EO0qtlBbpYJLDe+NBQlXxRQq36jYVYLS57v9vPccXIhjANCVgMngsZOOkMcAZ80o/Q2ezfwSbB4ezqVGCt3PgzvO59pdSjosOrqQHzWG83vItKg6GjscHIgDFnRYUZ1dgSeqR28diV5ABDVb71q/ZgNGUVtCyJWptJzRUN+RCHKlRDbJ29ELYAFtKFQkyQM1aYAjwvcPqbc8HS8TFAAT4+rtlSwsBSGuzOxEufkJMWj6iS6qLORYstFUQgn5KmaMkUZbMobGO8S60wuHJGIiW2QJnmKlq+7+t7hIKt2JndXGESDKAvi0fAhvAZzJhnVIw5C8BCtRIjxipclc0SNN4aCzm8WM89VN+cC5aOlQEK8LHSzcYSBhZqcH4azktJhpNUKclkcsZPKtrtGG/egJGCV2I1GlauOHszEFBGe1BayAkESSES49huX/M1C7auoDubBCMUz2SFbKbEeRUli9IQF65GZ/flctU8FiLlvGSeZDvXmSCbVgKzoKawUH0LhLB6jAxQgI+RbDZVZqBOg905ePWn4nIXVmhxZ/fSSd4mumVzwAdXoWDCa0ZsXcGDsDeCsPUSnY8GxuCFNZTzgpawcRY/1RWLd8WBUjZoCMlbS0oelRorrRFkkT+CHrjoqXNcUn0PzCQDV8EABXgVLDLHYRgoaLA7DR/H2fgwvZ4T607y+bk+x3pbBURMqdtqbqu7Iil+OgwnXFgNbGWrWIhtrR82r43s7sGuYKlW3/AUVpX6Jvnz4WpJfTGg4He9qrQekdFoGlw9ovRMSwYaMkABbkgUYUfJADS4Yy/JWniiPspurDS3neQlZV4q1+DM3a6kOyvDfTS+AAANMklEQVTHW8sUz4lhMb6wDTNglIPRCtKqX9QiG+fysoqqWc0etlaAL1gsk7Nrpa7s2wh734nSPs5Qch6NYUj1PRpimXUZBijAy7BF7NExIBq8fXTpLXPDE70TwkP3ppjH1/3eNRBXo7Lc342qedmMsRLDgqHZ6MxuqQ1p6mlex4DugiUYC5ayHWmd0ZMTV/NyXirifZzbR8CC5yirVN+jZJe5mzPA7wE354rII2YAp8Wtm1fexgFO8XFILIHL9g15knCf114dGVwxLCr7r/xaq4V3XcHos4U2kBA2u4BsyQ3i7FFECJWCVsxS3JZcBQYMb0Ypx3W1lgx5gjmuHHQUJarvUbDKnAdiIHxr/0DRDCIDq2VgRSdHnNzDesgOHjJPtcxoUlFK7/Z76Wyh7FC6M1fYmgt58Hgztq6qA47LeMLZHnKOjVJOowpe6weMoUsGUENutKrADOrdBbA3u32KLTiPsrqiD9hRdpG5N4gBzoA36GCf+aEe6Wk9JA8z14Z8WmBlFFzh5VrhjVdIG4ck7arK4iKziLdeoA5IKXioOl3vnM1CfI89UOpWDhYpaCWxeJglCC5XTetpzSD5dr43x7FEBjaAAc6AN+Agn64hLj9HwTnd1uMZ6MHaqouC3S02H83rQU/Fb+HmtMkuTK7g1THBRCFiV+WOAXFOSysWQ/iEhgnbEIKCLKUOq01dNZvQUI3/iM3Lf7SOuENMv+kMcAa86Z+Akzh+nCib3Qxe4wk9NF05ta1jFVFlfMEIFRSM4mKXlYMFBUGpsmpJ6xpnLlev2hUBXp5jbMCUC/Zfg2APUWVLE1fAHG2B6nu0/DL7QRigAB+ENcYcOQNzNXjOif7IO1ZqwDpTltUS0Bkq8TDGGQRjMox99Cy0weIMoSyTV10MI8U4o/nireItyIeKe14ZPuQMkh9nSwNjT5wwth+yXEg7f6wZ1feQdDP8aBigAB8Nr8x6eAaqNLhw2j18I6vKEDq2QAl8e8AXkJYhNjqLCZ46sAkNWSbDB2NSDVaFlmNTv4DMUrC7qvdVe603pW0BXPI3MjRJUsAYDy471bcRzQStgQHeA14D6WyyKQP+1InTq61NA9eHKyjBnI5UIstGZ8EOShy5rajmnJxCNW49dlk5eIMLFpTjRarqNnuFN0b7skYUU3lno33IUGixUbD/tEis/wg1DCSMDBwnAxTg42SbbS3PwPDqwU7By7e0soggHgszViLNGMfGDECDbQUgIA0QqhZr1Xgb5wzhcayVxRVaUVPAxBkCODZa2oKlYRUJw9owZD6sRfWdTxC962aAArzuI8D2FzFwek+jdRJVHnEZaVIUkGVlimUYsIAPyIWFEAVkWEJas4S0AYBCpXGOPY4tl0M/y67DWE7vx+Ywo2bs6WKA94BP1/Ha0N7iZDpr9lz0SSMoaFtyV7Kql0CWMRYe2wsW6KUtgol+hbCqhXqb3WYu+X3u3FG2mK/OnkdWlQ4WVZWpaKP6Fhlh/UQyQAE+kYeFnSoxcHo12IZiYhNLaWmIMrO0pQArx5aRYlFrIVYSxibFWDjMVrBGbVu2HMwe5yyX61opIw9gofoegDSGrIUBCvBaaGejG8pAUL754wcsFk0DV8aWjWZJ8leYxF8wF6ohw7L2EFgu1KUqI2khA5vAAAV4E47yGRnjyZoENxeTkpZaaMmcHKaQvgCrtAcjUhTwSdKoEoekZktg17ZdWQGhHN6eGcXNLda0NTfmoE5Ofw/KHOPWwAAFeA2ks8kDM7AeDT6kgFSGR/drvWRW43B/1r/1GUBgHDygfbgjNdjnklyNUmvsSsq+4vdzG4DTv0pkEW51fqrv6rhkpuNggAJ8HCyzjRUycOQa3FRfGo6pJl1kjt91VUoqOP+MFIBaS0FRJi/OKWBhLc5QCV4IiKMicFSMEQfsZpKiXKH6ljmh5YQzQAE+4QeI3atgYMUaXCcTFS03MS2fzgsssuOXjuYsIXUdKgDmJGnuWirbMuACtm40zXuaUX2XIIvQE8MABfjEHAp2ZBkGVqPBBSFYpgMRdjVZLGHytSKYarQpbrIGEnVwmWKcuUlcBb7CVJPJdT0EHHAoVN8afmk+6QxQgE/6EWL/6hg4lAaHc35d9gX2w8YvSO8fUc6fd6rXprgrQKFaj61oNg6vcJdNGrB0VDkPLIUsTUZbykP1LVFCw6lhgAJ8ag4VO1pmYGkNLpzxyxlrLQePrE3ZwBFazbXJomo01vAhqkELiyBprrS2KHZZf549+kXGuUmovnPpofOkM0ABPulHiP2bz0BTDc5P7vPzxd6DxMTxKyzHXRHxjetxMzXCHENqyzU5a8y1aVbjkFa1ZRlR9aiovquhmlnWxwAFeH3cs+UVMbBAg5cTkOXQKxrBcmkKXUzUqeBbLnGOXlGaPOHBS9KVigkx1ffglDLyxDBAAT4xh4IdWTkDS8vI0gEr7/IBEpY7DUmGMRHmqryGKYdXYddtk15qT2VUC0e27t6yfTLQjAH+GlIznog62QwU50M4Vy8nLEsHnGQ+bOg2pDlbDMGQJ3ksxb7JeGbFw10EsU4GTgcDFODTcZzYy4UMyEk5qM1CtAMsHdA0MXFHxkBrdO3IcjMxGThWBijAx0o3GztSBlqjq8vkP33Tv2VGdzaxVN+zeVw3dVQU4E098md03M002Ca+Z5SCszssqu/ZPbYbOjIK8IYe+DM87LkaTOk9rUee6ntajxz7Xc8ABbieG3pOLQNVGkzpPbWHE889877vKT567HotAxTgWmroONUMRBpM6T3VR5Lqe7oPH3s/hwEK8Bxy6DrdDKgGQ325nGIGOPc9xQePXV/EAAV4EUP0n2YGePo+zUePc99TffTY+cUMUIAXc0QEGSADZIAMkIGVM0ABXjmlTHiyGOAk+GQdj8a94YFrTBWBp5UBCvBpPXLsd3MGTuapPNydtkKo2riOuhryh0JzPo8BeTIP2TEMnE1sFAP8MYaNOtybO1ic0Ge9m1Y1/lWJVshjhVC1fh51NeQPhUPys6ofSaD6HvJAMPy0MMAZ8Gk5UuznYRlYyWkdWrUquTrseE5evJFzSIpWcphOHjfsERmoYIACXEEKTWeVgQOf3IO0nFVmVj6uwBgKzZcDH6DmTRBJBk4OAxTgk3Ms2JPjYGDZU/wh53PHMaQT30ZDMV720Jz4cbODZGABAxTgBQTRffYYaHiip/QexaEPYlxI3vCgFKJYJQOnmgEK8Kk+fOz8ARmYf7qn9B6Q1mXCYpLnH45lshJLBk4TAxTg03S02NcVMlB50o9VYYVtMVUdAyC88kDU4WknA2eJAX4N6SwdTY7l4AxACbiQATJABo6TAc6Aj5NttnWyGLC5F2e9azwqbf7O4BrZZ9PrZoACvO4jwPbXygCvf66RfqrvGsln0yeBAQrwSTgK7MM6GaAMrIV90r4W2tnoiWKAAnyiDgc7sx4GKAbHzDsJP2bC2dzJZIACfDKPC3t13AxQEo6NcVJ9bFSzoRPOAAX4hB8gdu/4GKAwHAPXJPkYSGYTp4UBCvBpOVLs53EwQHk4UpZJ75HSy+SnjgEK8Kk7ZOzw0TJAkTgifknsERHLtKeXAQrw6T127PlRMUCpWDmzpHTllDLhGWCAAnwGDiKHQAbIABkgA6ePAQrw6Ttm7PExMMAZ2wpJJpkrJJOpzhIDFOCzdDQ5llUyQNlYCZukcSU0MsmZZIACfCYPKwe1GgYoHofkkQQekkCGn20GKMBn+/hydIdlgBJyYAZJ3YGpY+CGMEAB3pADzWEenAEKyQG4I2kHII0hm8YABXjTjjjHexAGKCdLsUa6lqKL4I1lgAK8sYeeA1+OAYpKQ75IVEOiCCMDFGB+BshAUwYoLQuZIkULKSKADAQGKMCBChbIwGIGKDBzOCI5c8ihiwyUGaAAlzmhhQyQATJABsjAkTNAAT5yitnAGWOA87zKA0paKmmhkQzMYYACPIccushANQMUmwIvJKRACKtkoAkDFOAmLBFDBooMUHICI6QiUMECGViKAQrwUnQRTAZyBig84IIk5B8IlsjAkgxQgJckjHAyEDGw4fKz4cOPPggskoGDMEABPghrjCEDgYGNFaGNHXg49CyQgUMyQAE+JIEMJwObeBmW6svPPRk4PAMU4MNzyAxkYLM0mOrLTzwZWAkDFOCV0MgkZGBTNJjqy886GVgVAxTgVTHJPGSADJABMkAGlmCAArwEWYSSgfkMnPnZ4Zkf4PzjSy8ZWC0DFODV8slsm87AGZaoMzy0Tf/UcvxrYoACvCbi2ezZZeBMCtWZHNTZ/QxyZKeDAQrw6ThO7OXpYuCMydUZG87p+iyxt2eYAQrwGT64HNo6GTgq0Zpl2fx11YM+qoGsup/MRwZOHQMU4FN3yNjhU8PA6qUL0rtwieV5IXgRYPVDWNQi/WRgcxigAG/OseZI18DAygTMZHXZERxOjFfW+WW7TTwZ2AwGKMCbcZw5yvUxcFgZO5j0lscbxLjsqrIctttVOWkjA2QgZuD/Bxtv23Z0DMsZAAAAAElFTkSuQmCC"
        }
    ],
    "visionAudit": {
        "provider": "LocalHeuristicCV",
        "summary": "Local CV analyzed 2 view(s): mean luminance 0.36, visual comfort 88/100.",
        "visualComfortScore": 88.0,
        "findings": [
            "Highlight Control Healthy (0.0% clipped whites in primary view).",
            "Shadow Fill Balanced (0.0% deep shadows, mean luminance 0.36).",
            "Clean Spatial Contrast (0.4% edge density) suitable for HMD optics."
        ]
    }
};
