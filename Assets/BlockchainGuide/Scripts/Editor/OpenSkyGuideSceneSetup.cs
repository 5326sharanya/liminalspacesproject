using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace BlockchainGuide.Editor
{
    /// <summary>
    /// Editor utility that configures the active Unity scene under a bright dreamy open sky
    /// with a floating companion robot and a 4-step interactive holographic speech bubble.
    /// </summary>
    public static class OpenSkyGuideSceneSetup
    {
        [MenuItem("Tools/Blockchain Guide/Setup Open Sky Beginner Guide Scene")]
        public static void SetupCurrentScene()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogWarning("Exit Play Mode before running OpenSkyGuideSceneSetup.");
                return;
            }

            ConfigureOpenSkyAtmosphere();
            EnsureEventSystem();
            SetupCompanionRobotAndSpeechBubble();

            var activeScene = EditorSceneManager.GetActiveScene();
            EditorSceneManager.MarkSceneDirty(activeScene);
            EditorSceneManager.SaveScene(activeScene);
            AssetDatabase.SaveAssets();
        }

        private static void ConfigureOpenSkyAtmosphere()
        {
            // Hide enclosed hall/cyber dome shells if present so the open sky is clearly visible
            string[] enclosedContainers = { "FirstHandHall", "Unit1_CyberSkyDome", "Unit1_BlockchainChamber" };
            foreach (string containerName in enclosedContainers)
            {
                var go = GameObject.Find(containerName);
                if (go != null) go.SetActive(false);
            }

            // Build dreamy procedural skybox material
            Shader skyShader = Shader.Find("Skybox/Procedural");
            if (skyShader != null)
            {
                System.IO.Directory.CreateDirectory("Assets/BlockchainGuide/Materials");
                const string skyMatPath = "Assets/BlockchainGuide/Materials/M_DreamyOpenSky.mat";
                var skyMat = AssetDatabase.LoadAssetAtPath<Material>(skyMatPath);
                if (skyMat == null)
                {
                    skyMat = new Material(skyShader);
                    AssetDatabase.CreateAsset(skyMat, skyMatPath);
                }
                skyMat.SetFloat("_SunDisk", 2f); // High Quality
                skyMat.SetFloat("_SunSize", 0.045f);
                skyMat.SetFloat("_SunSizeConvergence", 5f);
                skyMat.SetFloat("_AtmosphereThickness", 0.90f);
                skyMat.SetColor("_SkyTint", new Color(0.45f, 0.76f, 1.00f));
                skyMat.SetColor("_GroundColor", new Color(0.68f, 0.84f, 0.96f));
                skyMat.SetFloat("_Exposure", 1.25f);
                EditorUtility.SetDirty(skyMat);
                RenderSettings.skybox = skyMat;
            }

            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.58f, 0.78f, 0.98f);
            RenderSettings.ambientEquatorColor = new Color(0.75f, 0.86f, 0.96f);
            RenderSettings.ambientGroundColor = new Color(0.32f, 0.42f, 0.54f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.76f, 0.88f, 0.98f);
            RenderSettings.fogDensity = 0.0045f;

            // Warm sunlight
            var sunLight = GameObject.Find("Directional Light")?.GetComponent<Light>()
                        ?? GameObject.Find("KeyDirectionalLight")?.GetComponent<Light>();
            if (sunLight == null)
            {
                var sunGo = new GameObject("Directional Light");
                sunLight = sunGo.AddComponent<Light>();
            }
            sunLight.type = LightType.Directional;
            sunLight.color = new Color(1.0f, 0.94f, 0.82f);
            sunLight.intensity = 1.55f;
            sunLight.shadows = LightShadows.Soft;
            sunLight.transform.eulerAngles = new Vector3(36f, -32f, 0f);
            RenderSettings.sun = sunLight;

            // Clean open-air platform beneath the player & robot
            if (GameObject.Find("OpenSkyPlatform") == null)
            {
                var deck = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                deck.name = "OpenSkyPlatform";
                deck.transform.position = new Vector3(0f, -0.10f, 0.8f);
                deck.transform.localScale = new Vector3(14f, 0.10f, 14f);
                var oldCap = deck.GetComponent<CapsuleCollider>();
                if (oldCap != null) Object.DestroyImmediate(oldCap);
                var mc = deck.AddComponent<MeshCollider>();
                mc.sharedMesh = deck.GetComponent<MeshFilter>()?.sharedMesh;
                mc.convex = true;

                var floorMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/BlockchainGuide/Materials/FH_DarkMetalFloor.mat");
                if (floorMat != null) deck.GetComponent<Renderer>().sharedMaterial = floorMat;
            }
        }

        private static void EnsureEventSystem()
        {
            var es = Object.FindFirstObjectByType<EventSystem>();
            if (es == null)
            {
                var esGo = new GameObject("EventSystem");
                es = esGo.AddComponent<EventSystem>();
            }
            if (es.GetComponent<InputSystemUIInputModule>() == null)
            {
                var oldStandalone = es.GetComponent<StandaloneInputModule>();
                if (oldStandalone != null) Object.DestroyImmediate(oldStandalone);
                es.gameObject.AddComponent<InputSystemUIInputModule>();
            }
        }

        private static void SetupCompanionRobotAndSpeechBubble()
        {
            GameObject bot = GameObject.Find("BlockchainGuideBot") ?? GameObject.Find("Unit1GuideBot");
            if (bot == null)
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/BlockchainGuide/Prefabs/HoloRobotSphere.prefab");
                if (prefab != null)
                {
                    bot = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                    bot.name = "OpenSkyCompanionBot";
                }
            }
            if (bot == null) return;

            var oldFloat = bot.GetComponent<FloatingRobotGuide>();
            if (oldFloat != null) Object.DestroyImmediate(oldFloat);
            var oldUnit1 = bot.GetComponent<Unit1RobotGuide>();
            if (oldUnit1 != null) Object.DestroyImmediate(oldUnit1);

            bot.transform.position = new Vector3(0f, 1.44f, 1.65f);
            if (Camera.main != null)
            {
                Vector3 toCam = Camera.main.transform.position - bot.transform.position;
                toCam.y = 0f;
                if (toCam.sqrMagnitude > 0.001f)
                    bot.transform.rotation = Quaternion.LookRotation(toCam.normalized, Vector3.up);
            }

            // Build clean holographic speech bubble with Next & Back buttons
            var oldBubble = bot.transform.Find("DialogCloudCanvas");
            if (oldBubble != null) Object.DestroyImmediate(oldBubble.gameObject);
            var existingSpeech = bot.transform.Find("HologramSpeechBubble");
            if (existingSpeech != null) Object.DestroyImmediate(existingSpeech.gameObject);

            var bubbleGo = new GameObject("HologramSpeechBubble");
            bubbleGo.transform.SetParent(bot.transform, false);
            bubbleGo.transform.localPosition = new Vector3(0f, 0.80f, 0f);
            bubbleGo.transform.localRotation = Quaternion.Euler(355f, 180f, 0f);
            bubbleGo.transform.localScale = Vector3.one * 0.00138f;

            var canvas = bubbleGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.worldCamera = Camera.main;
            bubbleGo.AddComponent<GraphicRaycaster>();
            var rt = bubbleGo.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(860f, 410f);

            // Translucent glass panel background
            var bgImg = bubbleGo.AddComponent<Image>();
            bgImg.color = new Color(0.05f, 0.11f, 0.22f, 0.84f);

            // Glowing accent border frame
            var borderGo = new GameObject("AccentBar");
            borderGo.transform.SetParent(bubbleGo.transform, false);
            var borderImg = borderGo.AddComponent<Image>();
            borderImg.color = new Color(0.16f, 0.90f, 1.0f, 0.90f);
            var bRt = borderImg.rectTransform;
            bRt.anchorMin = new Vector2(0f, 1f);
            bRt.anchorMax = new Vector2(1f, 1f);
            bRt.pivot = new Vector2(0.5f, 1f);
            bRt.sizeDelta = new Vector2(0f, 8f);
            bRt.anchoredPosition = Vector2.zero;

            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            // Step badge
            var badgeGo = new GameObject("StepBadgeText");
            badgeGo.transform.SetParent(bubbleGo.transform, false);
            var badgeTxt = badgeGo.AddComponent<Text>();
            badgeTxt.font = font;
            badgeTxt.fontSize = 28;
            badgeTxt.fontStyle = FontStyle.Bold;
            badgeTxt.alignment = TextAnchor.MiddleLeft;
            badgeTxt.color = new Color(0.45f, 0.95f, 1.0f);
            badgeTxt.text = "STEP 1 / 4  •  WELCOME";
            var badgeRt = badgeTxt.rectTransform;
            badgeRt.anchorMin = new Vector2(0f, 1f);
            badgeRt.anchorMax = new Vector2(1f, 1f);
            badgeRt.offsetMin = new Vector2(36f, -68f);
            badgeRt.offsetMax = new Vector2(-36f, -18f);

            // Dialogue text
            var bodyGo = new GameObject("DialogueBodyText");
            bodyGo.transform.SetParent(bubbleGo.transform, false);
            var bodyTxt = bodyGo.AddComponent<Text>();
            bodyTxt.font = font;
            bodyTxt.fontSize = 34;
            bodyTxt.lineSpacing = 1.22f;
            bodyTxt.alignment = TextAnchor.UpperLeft;
            bodyTxt.color = new Color(0.94f, 0.98f, 1.0f);
            bodyTxt.text = "Hey there! Welcome beneath the open sky.";
            var bodyRt = bodyTxt.rectTransform;
            bodyRt.anchorMin = Vector2.zero;
            bodyRt.anchorMax = Vector2.one;
            bodyRt.offsetMin = new Vector2(36f, 92f);
            bodyRt.offsetMax = new Vector2(-36f, -76f);

            // Back & Next buttons
            Button CreateButton(string btnName, string label, Vector2 anchorPos, out Text labelComp)
            {
                var bGo = new GameObject(btnName);
                bGo.transform.SetParent(bubbleGo.transform, false);
                var img = bGo.AddComponent<Image>();
                img.color = new Color(0.12f, 0.34f, 0.52f, 0.95f);
                var btn = bGo.AddComponent<Button>();
                var btnRt = bGo.GetComponent<RectTransform>();
                btnRt.anchorMin = new Vector2(0.5f, 0f);
                btnRt.anchorMax = new Vector2(0.5f, 0f);
                btnRt.sizeDelta = new Vector2(210f, 60f);
                btnRt.anchoredPosition = anchorPos;

                var tGo = new GameObject("Label");
                tGo.transform.SetParent(bGo.transform, false);
                labelComp = tGo.AddComponent<Text>();
                labelComp.font = font;
                labelComp.fontSize = 27;
                labelComp.fontStyle = FontStyle.Bold;
                labelComp.alignment = TextAnchor.MiddleCenter;
                labelComp.color = Color.white;
                labelComp.text = label;
                var lRt = labelComp.rectTransform;
                lRt.anchorMin = Vector2.zero;
                lRt.anchorMax = Vector2.one;
                lRt.offsetMin = Vector2.zero;
                lRt.offsetMax = Vector2.zero;
                return btn;
            }

            Button backBtn = CreateButton("BackButton", "←  Back", new Vector2(-130f, 46f), out _);
            Button nextBtn = CreateButton("NextButton", "Next  →", new Vector2(130f, 46f), out Text nextLabel);

            // Wire OpenSkyBeginnerGuide component
            var guide = bot.GetComponent<OpenSkyBeginnerGuide>() ?? bot.AddComponent<OpenSkyBeginnerGuide>();
            var so = new SerializedObject(guide);
            so.FindProperty("baseHoverPosition").vector3Value = new Vector3(0f, 1.44f, 1.65f);
            so.FindProperty("robotVisual").objectReferenceValue = bot.transform.Find("RobotSphereVisual");
            so.FindProperty("robotAnimator").objectReferenceValue = bot.transform.Find("RobotSphereVisual")?.GetComponent<Animator>();
            so.FindProperty("visorRenderer").objectReferenceValue = bot.transform.Find("RobotSphereVisual/main_jt/body/eyeDome")?.GetComponent<Renderer>();
            so.FindProperty("mouthCoreRenderer").objectReferenceValue = bot.transform.Find("RobotSphereVisual/main_jt/body/RobotMouthRig/MouthVoiceCoreGlow")?.GetComponent<Renderer>();
            so.FindProperty("hoverLight").objectReferenceValue = bot.transform.Find("HoverCyanGlow")?.GetComponent<Light>();
            so.FindProperty("hoverRingVisual").objectReferenceValue = bot.transform.Find("HoverThrusterFX/HoverHoloRing");
            so.FindProperty("upperLip").objectReferenceValue = bot.transform.Find("RobotSphereVisual/main_jt/body/RobotMouthRig/UpperLipPlate");
            so.FindProperty("lowerJawPivot").objectReferenceValue = bot.transform.Find("RobotSphereVisual/main_jt/body/RobotMouthRig/LowerJawPivot");

            var vbProp = so.FindProperty("voiceBars");
            vbProp.arraySize = 5;
            for (int i = 0; i < 5; i++)
                vbProp.GetArrayElementAtIndex(i).objectReferenceValue = bot.transform.Find($"RobotSphereVisual/main_jt/body/RobotMouthRig/VoiceBar_{i}");

            so.FindProperty("speechBubbleRoot").objectReferenceValue = bubbleGo.transform;
            so.FindProperty("stepBadgeText").objectReferenceValue = badgeTxt;
            so.FindProperty("dialogueBodyText").objectReferenceValue = bodyTxt;
            so.FindProperty("backButton").objectReferenceValue = backBtn;
            so.FindProperty("nextButton").objectReferenceValue = nextBtn;
            so.FindProperty("nextButtonLabel").objectReferenceValue = nextLabel;
            so.FindProperty("bubbleBorderAccent").objectReferenceValue = borderImg;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
