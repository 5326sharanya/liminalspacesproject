using UnityEngine;
using UnityEngine.UI;

namespace BlockchainGuide
{
    /// <summary>
    /// Sweet, patient companion robot that gently prompts the player to place the 3 floating
    /// shapes into the pit console in order: NODE -> BLOCK -> LEDGER.
    /// </summary>
    public class PatientRobotGuide : MonoBehaviour
    {
        [Header("Floating Hover")]
        [SerializeField] private Vector3 baseHoverPos = new Vector3(1.38f, 1.38f, 2.05f);
        [SerializeField] private float hoverAmplitude = 0.09f;
        [SerializeField] private float hoverFrequency = 2.1f;

        [Header("References")]
        [SerializeField] private Transform visualRoot;
        [SerializeField] private Text promptText;
        [SerializeField] private Renderer accentGlowRenderer;
        [SerializeField] private Light guideLight;

        public string CurrentPrompt => promptText != null ? promptText.text : string.Empty;

        private Material _glowMat;
        private float _elapsed;
        private float _happyBounce;
        private Color _targetGlowColor = new Color(0.45f, 0.96f, 0.86f);
        private Color _currentGlowColor = new Color(0.45f, 0.96f, 0.86f);

        private static readonly Color SweetMintColor = new Color(0.45f, 0.96f, 0.86f);
        private static readonly Color GentleAmberColor = new Color(1.00f, 0.72f, 0.34f);
        private static readonly Color CelebrateGreenColor = new Color(0.36f, 1.00f, 0.58f);
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

        public void Configure(Vector3 hoverPos, Transform visual, Text label, Renderer glowRend, Light lightComp)
        {
            baseHoverPos = hoverPos;
            visualRoot = visual;
            promptText = label;
            accentGlowRenderer = glowRend;
            guideLight = lightComp;
        }

        private void Awake()
        {
            if (accentGlowRenderer != null && accentGlowRenderer.sharedMaterial != null)
            {
                _glowMat = new Material(accentGlowRenderer.sharedMaterial);
                accentGlowRenderer.sharedMaterial = _glowMat;
            }
            SetPrompt("Hi there! Take your time.\nPlease grab NODE (the sphere) and place it in the pit!", SweetMintColor);
        }

        private void OnDestroy()
        {
            if (_glowMat != null) Destroy(_glowMat);
        }

        public void OnStepCompleted(PitShapeKind completed, int nextStepIndex)
        {
            _happyBounce = 1f;
            if (nextStepIndex == 1)
                SetPrompt("Sweet! You placed NODE!\nNext, please grab BLOCK (the cube) and place it in the pit.", SweetMintColor);
            else if (nextStepIndex == 2)
                SetPrompt("Great job! One last step:\ngrab LEDGER (the notebook) and place it in the pit!", SweetMintColor);
            else
                SetPrompt("All done—NODE, BLOCK, and LEDGER!\nYou've learned the core building blocks!", CelebrateGreenColor);
        }

        public void OnWrongOrder(PitShapeKind attempted, PitShapeKind expected)
        {
            _happyBounce = 0.6f;
            string expectedDesc = expected == PitShapeKind.Node
                ? "NODE (the glowing sphere)"
                : (expected == PitShapeKind.Block ? "BLOCK (the cube)" : "LEDGER (the notebook)");
            SetPrompt($"No rush! Let's place {expectedDesc} first!", GentleAmberColor);
        }

        private void SetPrompt(string msg, Color moodColor)
        {
            _targetGlowColor = moodColor;
            if (promptText != null) promptText.text = msg;
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            _elapsed += dt;
            _happyBounce = Mathf.MoveTowards(_happyBounce, 0f, dt * 2.2f);

            float bob = Mathf.Sin(_elapsed * hoverFrequency) * hoverAmplitude + Mathf.Sin(_happyBounce * Mathf.PI) * 0.12f;
            float sway = Mathf.Sin(_elapsed * 0.9f) * 0.08f;
            transform.localPosition = baseHoverPos + new Vector3(sway, bob, 0f);

            if (Camera.main != null)
            {
                Vector3 toCam = Camera.main.transform.position - transform.position;
                toCam.y = 0f;
                if (toCam.sqrMagnitude > 0.001f)
                    transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(toCam.normalized, Vector3.up), dt * 6f);
            }

            if (visualRoot != null)
            {
                float tiltZ = Mathf.Sin(_elapsed * 1.4f) * 5.5f;
                float tiltX = Mathf.Cos(_elapsed * 1.8f) * 4.0f - _happyBounce * 10f;
                visualRoot.localRotation = Quaternion.Euler(tiltX, 0f, tiltZ);
            }

            _currentGlowColor = Color.Lerp(_currentGlowColor, _targetGlowColor, dt * 6f);
            if (_glowMat != null)
            {
                if (_glowMat.HasProperty(BaseColorId)) _glowMat.SetColor(BaseColorId, _currentGlowColor);
                if (_glowMat.HasProperty(EmissionColorId)) _glowMat.SetColor(EmissionColorId, _currentGlowColor * 2.0f);
            }
            if (guideLight != null) guideLight.color = _currentGlowColor;
        }
    }
}
