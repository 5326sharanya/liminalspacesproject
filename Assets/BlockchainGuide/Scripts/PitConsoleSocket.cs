using System.IO;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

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
        private enum BlockAnimPhase { None, Emerging, Playing, Submerging }

        private Material _ringMat;
        private Material _waterVideoMat;
        private AudioSource _voiceSource;
        private RawImage _screenMediaImage;
        private Texture _nodePhotoTexture;
        private VideoPlayer _videoPlayer;
        private RenderTexture _videoRT;
        private bool _blockVideoPlaying;
        private float _voiceStartGraceTimer;
        private BlockAnimPhase _blockAnimPhase;
        private float _animTimer;
        private Vector3 _screenHomePos;
        private Vector3 _screenHomeScale;
        private bool _screenHomeCached;

        private const float WaterTransitionSeconds = 1.15f;
        private static readonly int WaveProgressId = Shader.PropertyToID("_WaveProgress");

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
            _voiceSource.spatialBlend = 0.72f;
            _voiceSource.minDistance = 1.5f;
            _voiceSource.maxDistance = 18f;
            _voiceSource.volume = voiceVolume;

            var echo = gameObject.GetComponent<AudioEchoFilter>();
            if (echo == null) echo = gameObject.AddComponent<AudioEchoFilter>();
            echo.delay = 240f;
            echo.decayRatio = 0.28f;
            echo.wetMix = 0.34f;
            echo.dryMix = 1.0f;

            var rev = gameObject.GetComponent<AudioReverbFilter>();
            if (rev == null) rev = gameObject.AddComponent<AudioReverbFilter>();
            rev.reverbPreset = AudioReverbPreset.Auditorium;
            rev.dryLevel = 0f;
            rev.room = -900f;
            rev.decayTime = 1.55f;

            if (explanationScreenRoot != null)
            {
                _screenHomePos = explanationScreenRoot.transform.position;
                _screenHomeScale = explanationScreenRoot.transform.localScale;
                _screenHomeCached = true;
                EnsureScreenMediaImage();
                if (_screenMediaImage != null)
                    _screenMediaImage.gameObject.SetActive(false);
                explanationScreenRoot.SetActive(false);
            }

            SpawnMysteriousConsoleGlitter();
        }

        private void SpawnMysteriousConsoleGlitter()
        {
            var shader = Shader.Find("Universal Render Pipeline/Particles/Unlit") ?? Shader.Find("Particles/Standard Unlit");
            if (shader == null) return;

            var tex = new Texture2D(32, 32, TextureFormat.RGBA32, false);
            float half = 15.5f;
            for (int y = 0; y < 32; y++)
            {
                for (int x = 0; x < 32; x++)
                {
                    float dx = (x - half) / half;
                    float dy = (y - half) / half;
                    float d = Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy));
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Pow(d, 2.4f)));
                }
            }
            tex.Apply();

            var mat = new Material(shader);
            mat.SetFloat("_Surface", 1f);
            mat.SetTexture("_BaseMap", tex);
            mat.SetColor("_BaseColor", Color.white);
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", new Color(0.88f, 0.96f, 1.0f) * 4.2f);

            CreateGlitterEmitter(transform, new Vector3(0f, 0.20f, 0f), 0.28f, mat);
            var proj = GameObject.Find("HoloProjectorPad");
            if (proj != null)
                CreateGlitterEmitter(proj.transform, new Vector3(0f, 0.06f, 0f), 0.50f, mat);
        }

        private static void CreateGlitterEmitter(Transform parent, Vector3 localPos, float radius, Material mat)
        {
            if (parent.Find("ConsoleMysteriousGlitter") != null) return;
            var go = new GameObject("ConsoleMysteriousGlitter");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;

            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.loop = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.75f, 1.35f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.02f, 0.09f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.005f, 0.014f);
            main.maxParticles = 320;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var grad = new Gradient();
            grad.SetKeys(
                new[]
                {
                    new GradientColorKey(new Color(0.45f, 0.98f, 1.00f), 0f),
                    new GradientColorKey(new Color(0.82f, 0.62f, 1.00f), 0.5f),
                    new GradientColorKey(new Color(1.00f, 0.94f, 0.72f), 1f)
                },
                new[]
                {
                    new GradientAlphaKey(0f, 0f),
                    new GradientAlphaKey(1f, 0.2f),
                    new GradientAlphaKey(0.9f, 0.75f),
                    new GradientAlphaKey(0f, 1f)
                }
            );
            main.startColor = new ParticleSystem.MinMaxGradient(grad);

            var em = ps.emission;
            em.rateOverTime = 95f;

            var sh = ps.shape;
            sh.shapeType = ParticleSystemShapeType.Circle;
            sh.radius = radius;
            sh.rotation = new Vector3(-90f, 0f, 0f);

            // Keep glitter strictly within ~1 foot (~0.30m) above the console
            var vel = ps.velocityOverLifetime;
            vel.enabled = true;
            vel.x = new ParticleSystem.MinMaxCurve(-0.04f, 0.04f);
            vel.y = new ParticleSystem.MinMaxCurve(0.10f, 0.24f);
            vel.z = new ParticleSystem.MinMaxCurve(-0.04f, 0.04f);
            vel.orbitalX = new ParticleSystem.MinMaxCurve(0f, 0f);
            vel.orbitalY = new ParticleSystem.MinMaxCurve(0.5f, 1.2f);
            vel.orbitalZ = new ParticleSystem.MinMaxCurve(0f, 0f);

            // Twinkling shimmer curve
            var sol = ps.sizeOverLifetime;
            sol.enabled = true;
            var curve = new AnimationCurve(
                new Keyframe(0f, 0.2f),
                new Keyframe(0.25f, 1.0f),
                new Keyframe(0.5f, 0.35f),
                new Keyframe(0.75f, 1.0f),
                new Keyframe(1f, 0.0f)
            );
            sol.size = new ParticleSystem.MinMaxCurve(1f, curve);

            var rend = go.GetComponent<ParticleSystemRenderer>();
            rend.sharedMaterial = mat;
        }

        private void OnDestroy()
        {
            if (_ringMat != null) Destroy(_ringMat);
            if (_waterVideoMat != null) Destroy(_waterVideoMat);
            if (_videoRT != null)
            {
                _videoRT.Release();
                Destroy(_videoRT);
            }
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
            _blockVideoPlaying = false;
            _blockAnimPhase = BlockAnimPhase.None;
            if (_screenHomeCached && explanationScreenRoot != null)
            {
                explanationScreenRoot.transform.position = _screenHomePos;
                explanationScreenRoot.transform.localScale = _screenHomeScale;
            }
            if (_videoPlayer != null && _videoPlayer.isPlaying)
                _videoPlayer.Stop();

            if (kind == PitShapeKind.Node)
            {
                if (screenTitleText != null) screenTitleText.text = "WHAT IS A NODE IN BLOCKCHAIN?";
                if (screenBodyText != null)
                {
                    screenBodyText.gameObject.SetActive(true);
                    screenBodyText.text = "A node is simply a computer connected to the blockchain network.\n\nEvery node keeps its own copy of the shared record and helps double-check new entries—so no single person or company controls the truth.";
                }
                if (_screenMediaImage != null)
                    _screenMediaImage.gameObject.SetActive(false);
                clipToPlay = nodeVoiceClip;
            }
            else if (kind == PitShapeKind.Block)
            {
                if (screenTitleText != null) screenTitleText.text = "WHAT IS A BLOCK?";
                if (screenBodyText != null)
                    screenBodyText.gameObject.SetActive(false);
                clipToPlay = blockVoiceClip;
            }
            else if (kind == PitShapeKind.Ledger)
            {
                if (screenTitleText != null) screenTitleText.text = "WHAT IS A LEDGER?";
                if (screenBodyText != null)
                {
                    screenBodyText.gameObject.SetActive(true);
                    screenBodyText.text = "A ledger is the complete shared notebook made of all connected blocks.\n\nBecause every node holds the exact same ledger, nobody can quietly erase or alter history.";
                }
                if (_screenMediaImage != null)
                    _screenMediaImage.gameObject.SetActive(false);
                clipToPlay = ledgerVoiceClip;
            }

            if (_voiceSource != null && clipToPlay != null)
            {
                _voiceSource.Stop();
                _voiceSource.clip = clipToPlay;
                _voiceSource.volume = voiceVolume;
                _voiceSource.Play();
            }

            if (kind == PitShapeKind.Block)
            {
                StartBlockVideo();
            }
        }

        private void EnsureScreenMediaImage()
        {
            if (_screenMediaImage != null || explanationScreenRoot == null) return;

            var mediaTr = explanationScreenRoot.transform.Find("ReferencePhotoDisplay")
                          ?? explanationScreenRoot.transform.Find("BlockVideoDisplay");
            _screenMediaImage = mediaTr != null
                ? mediaTr.GetComponent<RawImage>()
                : explanationScreenRoot.GetComponentInChildren<RawImage>(true);

            if (_screenMediaImage == null)
            {
                var go = new GameObject("BlockVideoDisplay");
                go.transform.SetParent(explanationScreenRoot.transform, false);
                var rt = go.AddComponent<RectTransform>();
                rt.anchorMin = new Vector2(0.04f, 0.05f);
                rt.anchorMax = new Vector2(0.96f, 0.84f);
                rt.offsetMin = Vector2.zero;
                rt.offsetMax = Vector2.zero;
                _screenMediaImage = go.AddComponent<RawImage>();
                _screenMediaImage.color = Color.white;
            }

            if (_waterVideoMat == null)
            {
                var waterShader = Shader.Find("BlockchainGuide/WaterWaveVideoUI");
                if (waterShader != null)
                    _waterVideoMat = new Material(waterShader);
            }
            if (_waterVideoMat != null && _screenMediaImage != null)
                _screenMediaImage.material = _waterVideoMat;
        }

        private void StartBlockVideo()
        {
            EnsureScreenMediaImage();
            if (_screenMediaImage == null) return;

            if (_videoRT == null)
            {
                _videoRT = new RenderTexture(1280, 720, 0, RenderTextureFormat.Default);
                _videoRT.Create();
            }

            if (_videoPlayer == null)
            {
                _videoPlayer = gameObject.AddComponent<VideoPlayer>();
                _videoPlayer.playOnAwake = false;
                _videoPlayer.isLooping = true;
                _videoPlayer.audioOutputMode = VideoAudioOutputMode.None;
                _videoPlayer.renderMode = VideoRenderMode.RenderTexture;
                _videoPlayer.prepareCompleted += vp =>
                {
                    if (_blockVideoPlaying) vp.Play();
                };
            }

            _videoPlayer.targetTexture = _videoRT;
            var clip = Resources.Load<VideoClip>("BlockExplanation");
            if (clip != null)
            {
                _videoPlayer.source = VideoSource.VideoClip;
                _videoPlayer.clip = clip;
            }
            else
            {
                _videoPlayer.source = VideoSource.Url;
                _videoPlayer.url = new System.Uri(Path.Combine(Application.streamingAssetsPath, "BlockExplanation.mp4")).AbsoluteUri;
            }

            _screenMediaImage.gameObject.SetActive(true);
            _screenMediaImage.texture = _videoRT;
            _blockVideoPlaying = true;
            _voiceStartGraceTimer = 0.5f;
            _blockAnimPhase = BlockAnimPhase.Emerging;
            _animTimer = 0f;
            ApplyWaterScreenPose(0f);
            _videoPlayer.Prepare();
        }

        private void ApplyWaterScreenPose(float progress)
        {
            float p = Mathf.Clamp01(progress);
            float ease = 1f - Mathf.Pow(1f - p, 3f);

            if (_waterVideoMat != null)
                _waterVideoMat.SetFloat(WaveProgressId, ease);

            if (_screenHomeCached && explanationScreenRoot != null)
            {
                Vector3 pitOrigin = transform.position + new Vector3(0f, 0.24f, 0f);
                float rippleX = Mathf.Sin(p * Mathf.PI * 3f) * (1f - ease) * 0.06f;
                Vector3 pos = Vector3.Lerp(pitOrigin, _screenHomePos, ease) + new Vector3(rippleX, 0f, 0f);
                Vector3 scl = Vector3.Lerp(
                    new Vector3(_screenHomeScale.x * 0.35f, _screenHomeScale.y * 0.12f, _screenHomeScale.z),
                    _screenHomeScale,
                    ease);
                explanationScreenRoot.transform.position = pos;
                explanationScreenRoot.transform.localScale = scl;
            }
        }

        private void Update()
        {
            if (_voiceStartGraceTimer > 0f) _voiceStartGraceTimer -= Time.deltaTime;
            if (_blockVideoPlaying && _videoPlayer != null && _videoPlayer.isPrepared && !_videoPlayer.isPlaying)
            {
                _videoPlayer.Play();
            }

            if (_blockAnimPhase == BlockAnimPhase.Emerging)
            {
                _animTimer += Time.deltaTime;
                float p = Mathf.Clamp01(_animTimer / WaterTransitionSeconds);
                ApplyWaterScreenPose(p);
                if (p >= 1f) _blockAnimPhase = BlockAnimPhase.Playing;
            }
            else if (_blockAnimPhase == BlockAnimPhase.Playing)
            {
                if (_voiceStartGraceTimer <= 0f && _voiceSource != null && !_voiceSource.isPlaying)
                {
                    _blockVideoPlaying = false;
                    if (_videoPlayer != null && _videoPlayer.isPlaying)
                        _videoPlayer.Pause();
                    _blockAnimPhase = BlockAnimPhase.Submerging;
                    _animTimer = 0f;
                }
            }
            else if (_blockAnimPhase == BlockAnimPhase.Submerging)
            {
                _animTimer += Time.deltaTime;
                float p = 1f - Mathf.Clamp01(_animTimer / WaterTransitionSeconds);
                ApplyWaterScreenPose(p);
                if (p <= 0f)
                {
                    _blockAnimPhase = BlockAnimPhase.None;
                    if (explanationScreenRoot != null)
                        explanationScreenRoot.SetActive(false);
                }
            }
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
