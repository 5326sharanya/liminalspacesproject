using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace BlockchainGuide
{
    /// <summary>
    /// Interactive 4-step beginner companion guide explaining why blockchain is needed
    /// under the open sky, with Next/Back world-space UI buttons, typewriter speech,
    /// expressive head tilts, and reactive visor glow colors (cyan -> amber -> green).
    /// </summary>
    public class OpenSkyBeginnerGuide : MonoBehaviour
    {
        [Serializable]
        public struct GuideStep
        {
            public string badgeTitle;
            [TextArea(3, 6)] public string dialogue;
            public Color visorColor;
            public Vector3 reactionTiltEuler;
            public float hoverHeightOffset;
        }

        [Header("Dialogue Steps")]
        [SerializeField] private GuideStep[] steps = new[]
        {
            new GuideStep
            {
                badgeTitle = "STEP 1 / 4  •  WELCOME",
                dialogue = "Hey there! Welcome beneath the open sky.\nBefore any buzzwords, let's discover why the world needed a new way to trust digital records.",
                visorColor = new Color(0.16f, 0.90f, 1.00f),
                reactionTiltEuler = new Vector3(-4f, 0f, 3f),
                hoverHeightOffset = 0.00f
            },
            new GuideStep
            {
                badgeTitle = "STEP 2 / 4  •  ONE MIDDLEMAN",
                dialogue = "Think of sending money or keeping a shared class or club record.\nNormally we rely on one central authority—like a bank or a single admin—to hold the master ledger.",
                visorColor = new Color(0.24f, 0.78f, 1.00f),
                reactionTiltEuler = new Vector3(3f, -8f, -5f),
                hoverHeightOffset = 0.04f
            },
            new GuideStep
            {
                badgeTitle = "STEP 3 / 4  •  WHAT GOES WRONG",
                dialogue = "When all trust sits in one place, that single record can be hacked, silently edited, lost, or frozen—without anyone else being able to prove what really happened.",
                visorColor = new Color(1.00f, 0.64f, 0.12f),
                reactionTiltEuler = new Vector3(9f, 6f, 9f),
                hoverHeightOffset = -0.04f
            },
            new GuideStep
            {
                badgeTitle = "STEP 4 / 4  •  SHARED TRUTH",
                dialogue = "Blockchain replaces that secret notebook with shared truth: everyone keeps an identical, tamper-proof ledger that no single boss can quietly alter.\nStep forward and see it in action!",
                visorColor = new Color(0.22f, 0.96f, 0.48f),
                reactionTiltEuler = new Vector3(-7f, 0f, -4f),
                hoverHeightOffset = 0.10f
            }
        };

        [Header("Hover & Expressive Motion")]
        [SerializeField] private Vector3 baseHoverPosition = new Vector3(0f, 1.48f, 2.35f);
        [SerializeField] private float hoverAmplitude = 0.10f;
        [SerializeField] private float hoverFrequency = 1.9f;
        [SerializeField] private float swayAmplitudeX = 0.16f;
        [SerializeField] private float swayFrequencyX = 0.65f;
        [SerializeField] private float tiltDegrees = 5.5f;

        [Header("Robot Visuals & Visor Glow")]
        [SerializeField] private Transform robotVisual;
        [SerializeField] private Animator robotAnimator;
        [SerializeField] private Renderer visorRenderer;
        [SerializeField] private Renderer mouthCoreRenderer;
        [SerializeField] private Light hoverLight;
        [SerializeField] private Transform hoverRingVisual;
        [SerializeField] private Transform upperLip;
        [SerializeField] private Transform lowerJawPivot;
        [SerializeField] private Transform[] voiceBars;

        [Header("World-Space Speech Bubble UI")]
        [SerializeField] private Transform speechBubbleRoot;
        [SerializeField] private Text stepBadgeText;
        [SerializeField] private Text dialogueBodyText;
        [SerializeField] private Button backButton;
        [SerializeField] private Button nextButton;
        [SerializeField] private Text nextButtonLabel;
        [SerializeField] private Graphic bubbleBorderAccent;
        [SerializeField] private float charsPerSecond = 34f;

        public int CurrentStepIndex => _currentStep;
        public int StepCount => steps != null ? steps.Length : 0;
        public Color CurrentVisorColor => _currentVisorColor;

        private int _currentStep;
        private float _elapsed;
        private float _stepElapsed;
        private int _spokenChars;
        private float _charAccum;
        private float _reactionImpulse;
        private float _mouthOpen;

        private Color _currentVisorColor = new Color(0.16f, 0.90f, 1.00f);
        private Quaternion _baseVisualRot = Quaternion.identity;
        private Vector3 _baseBubbleLocalPos = new Vector3(0f, 0.72f, 0f);
        private Vector3 _upperLipBasePos;
        private Quaternion _jawBaseRot = Quaternion.identity;
        private float[] _voiceBarBaseHeights;
        private Material _visorMat;
        private Material _mouthCoreMat;

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

        private void Awake()
        {
            if (robotVisual != null) _baseVisualRot = robotVisual.localRotation;
            if (speechBubbleRoot != null) _baseBubbleLocalPos = speechBubbleRoot.localPosition;
            if (upperLip != null) _upperLipBasePos = upperLip.localPosition;
            if (lowerJawPivot != null) _jawBaseRot = lowerJawPivot.localRotation;

            if (voiceBars != null && voiceBars.Length > 0)
            {
                _voiceBarBaseHeights = new float[voiceBars.Length];
                for (int i = 0; i < voiceBars.Length; i++)
                    _voiceBarBaseHeights[i] = voiceBars[i] != null ? voiceBars[i].localScale.y : 0.022f;
            }

            if (visorRenderer != null && visorRenderer.sharedMaterial != null)
            {
                _visorMat = new Material(visorRenderer.sharedMaterial);
                visorRenderer.sharedMaterial = _visorMat;
                _visorMat.EnableKeyword("_EMISSION");
            }
            if (mouthCoreRenderer != null && mouthCoreRenderer.sharedMaterial != null)
            {
                _mouthCoreMat = new Material(mouthCoreRenderer.sharedMaterial);
                mouthCoreRenderer.sharedMaterial = _mouthCoreMat;
                _mouthCoreMat.EnableKeyword("_EMISSION");
            }
        }

        private void Start()
        {
            if (robotAnimator != null)
            {
                robotAnimator.SetBool("Open_Anim", true);
                robotAnimator.Play("anim_Idle_Loop_S", 0, 0f);
                robotAnimator.Update(0f);
            }

            if (backButton != null)
                backButton.onClick.AddListener(PreviousStep);
            if (nextButton != null)
                nextButton.onClick.AddListener(NextStep);

            if (speechBubbleRoot != null)
            {
                var canvas = speechBubbleRoot.GetComponentInParent<Canvas>();
                if (canvas != null && canvas.worldCamera == null)
                    canvas.worldCamera = Camera.main;
            }

            GoToStep(0);
        }

        private void OnDestroy()
        {
            if (backButton != null) backButton.onClick.RemoveListener(PreviousStep);
            if (nextButton != null) nextButton.onClick.RemoveListener(NextStep);
            if (_visorMat != null) Destroy(_visorMat);
            if (_mouthCoreMat != null) Destroy(_mouthCoreMat);
        }

        /// <summary>
        /// Advances to the next dialogue step, wrapping cleanly back to Step 1 after Step 4.
        /// </summary>
        public void NextStep()
        {
            if (steps == null || steps.Length == 0) return;
            int next = _currentStep + 1;
            if (next >= steps.Length) next = 0;
            GoToStep(next);
        }

        /// <summary>
        /// Returns to the previous dialogue step.
        /// </summary>
        public void PreviousStep()
        {
            if (steps == null || steps.Length == 0) return;
            GoToStep(Mathf.Max(0, _currentStep - 1));
        }

        /// <summary>
        /// Transitions the robot and holographic speech bubble to the specified step index.
        /// </summary>
        public void GoToStep(int index)
        {
            if (steps == null || steps.Length == 0) return;
            _currentStep = Mathf.Clamp(index, 0, steps.Length - 1);
            _stepElapsed = 0f;
            _spokenChars = 0;
            _charAccum = 0f;
            _reactionImpulse = 1f;

            GuideStep s = steps[_currentStep];
            if (stepBadgeText != null)
            {
                stepBadgeText.text = s.badgeTitle;
                stepBadgeText.color = Color.Lerp(s.visorColor, Color.white, 0.35f);
            }
            if (dialogueBodyText != null)
                dialogueBodyText.text = string.Empty;

            if (backButton != null)
                backButton.interactable = _currentStep > 0;
            if (nextButtonLabel != null)
                nextButtonLabel.text = _currentStep >= steps.Length - 1 ? "Restart ↺" : "Next  →";
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            _elapsed += dt;
            _stepElapsed += dt;
            _reactionImpulse = Mathf.MoveTowards(_reactionImpulse, 0f, dt * 2.2f);

            var kb = Keyboard.current;
            if (kb != null)
            {
                if (kb.rightArrowKey.wasPressedThisFrame) NextStep();
                else if (kb.leftArrowKey.wasPressedThisFrame) PreviousStep();
            }

            UpdateMotionAndFeedback(dt);
            UpdateTypewriterAndMouth(dt);
        }

        private void UpdateMotionAndFeedback(float dt)
        {
            if (steps == null || steps.Length == 0) return;
            GuideStep step = steps[_currentStep];

            float bobY = Mathf.Sin(_elapsed * hoverFrequency) * hoverAmplitude;
            float swayX = Mathf.Sin(_elapsed * swayFrequencyX) * swayAmplitudeX;
            float impulseLift = Mathf.Sin(_reactionImpulse * Mathf.PI) * 0.08f;

            Vector3 targetPos = baseHoverPosition + new Vector3(swayX, step.hoverHeightOffset + bobY + impulseLift, 0f);
            transform.localPosition = Vector3.Lerp(transform.localPosition, targetPos, dt * 5.5f);

            if (Camera.main != null)
            {
                Vector3 toCam = Camera.main.transform.position - transform.position;
                toCam.y = 0f;
                if (toCam.sqrMagnitude > 0.001f)
                {
                    Quaternion faceRot = Quaternion.LookRotation(toCam.normalized, Vector3.up);
                    transform.rotation = Quaternion.Slerp(transform.rotation, faceRot, dt * 6f);
                }
            }

            if (robotVisual != null)
            {
                float idleRoll = Mathf.Sin(_elapsed * swayFrequencyX * 1.3f) * tiltDegrees;
                float idlePitch = Mathf.Cos(_elapsed * hoverFrequency * 1.1f) * (tiltDegrees * 0.65f);
                Vector3 reaction = step.reactionTiltEuler * (0.45f + 0.55f * _reactionImpulse);
                Quaternion targetVisRot = _baseVisualRot * Quaternion.Euler(
                    idlePitch + reaction.x,
                    reaction.y,
                    idleRoll + reaction.z);
                robotVisual.localRotation = Quaternion.Slerp(robotVisual.localRotation, targetVisRot, dt * 6.5f);
            }

            _currentVisorColor = Color.Lerp(_currentVisorColor, step.visorColor, dt * 6.5f);
            float glowPulse = 1.6f + 0.35f * Mathf.Sin(_elapsed * 3.4f) + _reactionImpulse * 0.9f;

            if (_visorMat != null)
            {
                if (_visorMat.HasProperty(BaseColorId))
                    _visorMat.SetColor(BaseColorId, _currentVisorColor);
                if (_visorMat.HasProperty(EmissionColorId))
                    _visorMat.SetColor(EmissionColorId, _currentVisorColor * glowPulse);
            }
            if (_mouthCoreMat != null)
            {
                if (_mouthCoreMat.HasProperty(BaseColorId))
                    _mouthCoreMat.SetColor(BaseColorId, _currentVisorColor);
                if (_mouthCoreMat.HasProperty(EmissionColorId))
                    _mouthCoreMat.SetColor(EmissionColorId, _currentVisorColor * (glowPulse * 1.25f));
            }
            if (hoverLight != null)
            {
                hoverLight.color = _currentVisorColor;
                hoverLight.intensity = 1.65f + _reactionImpulse * 0.65f;
            }
            if (bubbleBorderAccent != null)
            {
                Color accent = Color.Lerp(_currentVisorColor, Color.white, 0.25f);
                accent.a = 0.88f;
                bubbleBorderAccent.color = accent;
            }
            if (hoverRingVisual != null)
            {
                float ringPulse = 1.0f + Mathf.Sin(_elapsed * 4.5f) * 0.11f;
                hoverRingVisual.localScale = new Vector3(ringPulse, 1f, ringPulse);
                hoverRingVisual.Rotate(Vector3.up, 130f * dt, Space.Self);
            }
            if (speechBubbleRoot != null)
            {
                float bubbleBob = Mathf.Sin(_elapsed * hoverFrequency - 0.5f) * 0.012f;
                speechBubbleRoot.localPosition = _baseBubbleLocalPos + new Vector3(0f, bubbleBob, 0f);
            }
        }

        private void UpdateTypewriterAndMouth(float dt)
        {
            if (steps == null || steps.Length == 0) return;
            string fullText = steps[_currentStep].dialogue ?? string.Empty;
            bool typing = false;

            if (_spokenChars < fullText.Length)
            {
                _charAccum += dt * charsPerSecond;
                while (_charAccum >= 1f && _spokenChars < fullText.Length)
                {
                    _charAccum -= 1f;
                    _spokenChars++;
                }
                if (dialogueBodyText != null)
                    dialogueBodyText.text = fullText.Substring(0, _spokenChars);
                typing = _spokenChars < fullText.Length;
            }

            float targetOpen = typing ? (0.45f + 0.55f * Mathf.Abs(Mathf.Sin(_stepElapsed * 18f))) : 0f;
            _mouthOpen = Mathf.Lerp(_mouthOpen, targetOpen, dt * (typing ? 26f : 12f));

            if (lowerJawPivot != null)
                lowerJawPivot.localRotation = _jawBaseRot * Quaternion.Euler(_mouthOpen * 24f, 0f, 0f);
            if (upperLip != null)
                upperLip.localPosition = _upperLipBasePos + new Vector3(0f, _mouthOpen * 0.0045f, 0f);

            if (voiceBars != null)
            {
                for (int i = 0; i < voiceBars.Length; i++)
                {
                    if (voiceBars[i] == null) continue;
                    float wave = typing ? (0.35f + 0.65f * Mathf.Abs(Mathf.Sin(_elapsed * (13f + i * 4.5f) + i))) : 0.18f;
                    float baseH = (_voiceBarBaseHeights != null && i < _voiceBarBaseHeights.Length) ? _voiceBarBaseHeights[i] : 0.022f;
                    Vector3 s = voiceBars[i].localScale;
                    voiceBars[i].localScale = new Vector3(s.x, baseH * Mathf.Lerp(0.25f, 1.35f, _mouthOpen * wave), s.z);
                }
            }
        }
    }
}
