using UnityEngine;
using UnityEngine.UI;

namespace BlockchainGuide
{
    /// <summary>
    /// Grounded pit-like console that enforces placing shapes in order (NODE -> BLOCK -> LEDGER).
    /// When NODE is placed (and for subsequent steps), reveals a holographic explanation screen
    /// with spoken voiceover in simple beginner terms.
    /// </summary>
    public class PitConsoleSocket : MonoBehaviour
    {
        [Header("Pit Socket References")]
        [SerializeField] private Transform[] slotAnchors = new Transform[3];
        [SerializeField] private Renderer pitRingRenderer;
        [SerializeField] private Light pitLight;
        [SerializeField] private PatientRobotGuide patientGuide;

        [Header("Explanation Screen & Voiceover")]
        [SerializeField] private GameObject explanationScreenRoot;
        [SerializeField] private Text screenTitleText;
        [SerializeField] private Text screenBodyText;
        [SerializeField] private AudioClip nodeVoiceClip;
        [SerializeField] private AudioClip blockVoiceClip;
        [SerializeField] private AudioClip ledgerVoiceClip;
        [SerializeField] private float voiceVolume = 0.92f;

        public int CurrentStepIndex => _currentStep;
        public PitShapeKind ExpectedKind => (PitShapeKind)Mathf.Clamp(_currentStep, 0, 2);
        public bool IsComplete => _currentStep >= 3;
        public Transform ActiveDropTarget => slotAnchors != null && _currentStep < slotAnchors.Length && slotAnchors[_currentStep] != null
            ? slotAnchors[_currentStep]
            : transform;

        private int _currentStep;
        private bool _isHovered;
        private bool _playerHoldingShape;
        private float _errorFlashTimer;
        private Material _ringMat;
        private AudioSource _voiceSource;

        private static readonly Color IdleColor = new Color(0.18f, 0.85f, 1.0f);
        private static readonly Color ReadyColor = new Color(0.28f, 1.0f, 0.65f);
        private static readonly Color WarnColor = new Color(1.0f, 0.62f, 0.16f);
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

        public void Configure(
            Transform[] slots,
            Renderer ringRend,
            Light lightComp,
            PatientRobotGuide guide,
            GameObject screenRoot,
            Text titleTxt,
            Text bodyTxt,
            AudioClip nodeClip,
            AudioClip blockClip,
            AudioClip ledgerClip)
        {
            slotAnchors = slots;
            pitRingRenderer = ringRend;
            pitLight = lightComp;
            patientGuide = guide;
            explanationScreenRoot = screenRoot;
            screenTitleText = titleTxt;
            screenBodyText = bodyTxt;
            nodeVoiceClip = nodeClip;
            blockVoiceClip = blockClip;
            ledgerVoiceClip = ledgerClip;
        }

        private void Awake()
        {
            if (pitRingRenderer != null && pitRingRenderer.sharedMaterial != null)
            {
                _ringMat = new Material(pitRingRenderer.sharedMaterial);
                pitRingRenderer.sharedMaterial = _ringMat;
            }
            _voiceSource = gameObject.GetComponent<AudioSource>();
            if (_voiceSource == null) _voiceSource = gameObject.AddComponent<AudioSource>();
            _voiceSource.playOnAwake = false;
            _voiceSource.loop = false;
            _voiceSource.spatialBlend = 0.15f;
            _voiceSource.volume = voiceVolume;

            if (explanationScreenRoot != null)
                explanationScreenRoot.SetActive(false);
        }

        private void OnDestroy()
        {
            if (_ringMat != null) Destroy(_ringMat);
        }

        public void SetHovered(bool hovered)
        {
            _isHovered = hovered;
        }

        public void NotifyHoldingShape(PitShapeItem held)
        {
            _playerHoldingShape = held != null;
        }

        /// <summary>
        /// Attempts to place <paramref name="shape"/> into the pit console in strict order:
        /// NODE -> BLOCK -> LEDGER.
        /// </summary>
        public bool TryPlaceShape(PitShapeItem shape)
        {
            if (shape == null || IsComplete) return false;
            _playerHoldingShape = false;

            if (shape.Kind != ExpectedKind)
            {
                _errorFlashTimer = 1.1f;
                shape.ReturnToCradle();
                if (patientGuide != null)
                    patientGuide.OnWrongOrder(shape.Kind, ExpectedKind);
                return false;
            }

            Transform slot = ActiveDropTarget;
            shape.PlaceInPit(slot);
            ShowExplanationFor(shape.Kind);

            _currentStep++;
            if (patientGuide != null)
                patientGuide.OnStepCompleted(shape.Kind, _currentStep);

            return true;
        }

        private void ShowExplanationFor(PitShapeKind kind)
        {
            if (explanationScreenRoot != null)
                explanationScreenRoot.SetActive(true);

            AudioClip clipToPlay = null;
            if (kind == PitShapeKind.Node)
            {
                if (screenTitleText != null) screenTitleText.text = "WHAT IS A NODE IN BLOCKCHAIN?";
                if (screenBodyText != null)
                    screenBodyText.text = "A node is simply a computer connected to the blockchain network.\n\nEvery node keeps its own copy of the shared record and helps double-check new entries—so no single person or company controls the truth.";
                clipToPlay = nodeVoiceClip;
            }
            else if (kind == PitShapeKind.Block)
            {
                if (screenTitleText != null) screenTitleText.text = "WHAT IS A BLOCK?";
                if (screenBodyText != null)
                    screenBodyText.text = "A block is like a digital page that bundles together recent records and seals them with a unique fingerprint before locking onto the chain.";
                clipToPlay = blockVoiceClip;
            }
            else if (kind == PitShapeKind.Ledger)
            {
                if (screenTitleText != null) screenTitleText.text = "WHAT IS A LEDGER?";
                if (screenBodyText != null)
                    screenBodyText.text = "A ledger is the complete shared notebook made of all connected blocks.\n\nBecause every node holds the exact same ledger, nobody can quietly erase or alter history.";
                clipToPlay = ledgerVoiceClip;
            }

            if (_voiceSource != null && clipToPlay != null)
            {
                _voiceSource.Stop();
                _voiceSource.clip = clipToPlay;
                _voiceSource.volume = voiceVolume;
                _voiceSource.Play();
            }
        }

        private void Update()
        {
            if (_errorFlashTimer > 0f) _errorFlashTimer -= Time.deltaTime;

            Color c = _errorFlashTimer > 0f
                ? WarnColor
                : (_isHovered && _playerHoldingShape ? ReadyColor : IdleColor);
            float pulse = 0.85f + 0.15f * Mathf.Sin(Time.time * 3.4f);
            float boost = _isHovered && _playerHoldingShape ? 2.4f : (_playerHoldingShape ? 1.7f : 1.3f);

            if (_ringMat != null)
            {
                if (_ringMat.HasProperty(BaseColorId)) _ringMat.SetColor(BaseColorId, c);
                if (_ringMat.HasProperty(EmissionColorId)) _ringMat.SetColor(EmissionColorId, c * (boost * pulse));
            }
            if (pitLight != null)
            {
                pitLight.color = c;
                pitLight.intensity = 1.6f * boost;
            }
        }
    }
}
