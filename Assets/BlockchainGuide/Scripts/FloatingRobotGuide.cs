using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace BlockchainGuide
{
    /// <summary>
    /// Controls semicircular airborne patrolling around the central workstation console,
    /// player attention detection (head turn or mouse hover), smooth approach and stop,
    /// floating holographic writing (no dialog box), and voice-synced jaw animation.
    /// </summary>
    public class FloatingRobotGuide : MonoBehaviour
    {
        [Header("Semicircle Console Orbit & Hover")]
        [SerializeField] private Vector3 orbitCenter = new Vector3(0f, 1.24f, 1.28f);
        [SerializeField] private float orbitRadiusX = 1.82f;
        [SerializeField] private float orbitRadiusZ = 1.40f;
        [SerializeField] private float orbitArcHalfDegrees = 96f;
        [SerializeField] private float orbitSpeed = 0.60f;
        [SerializeField] private float centerArcLift = 0.34f;
        [SerializeField] private float startPhaseRadians = 1.18f;
        [SerializeField] private float hoverAmplitude = 0.12f;
        [SerializeField] private float hoverFrequency = 2.25f;
        [SerializeField] private float bankStrength = 14f;
        [SerializeField] private float tiltDegrees = 8f;
        [SerializeField] private Vector3 arriveFromOffset = new Vector3(0.35f, 1.15f, 2.05f);
        [SerializeField] private float arrivalDuration = 1.8f;

        [Header("Attention Trigger & Approach")]
        [SerializeField] private float headEngageAngle = 18f;
        [SerializeField] private float headDisengageAngle = 32f;
        [SerializeField] private float mouseEngageAngle = 11f;
        [SerializeField] private float mouseDisengageAngle = 18f;
        [SerializeField] private float disengageGraceSeconds = 1.6f;
        [SerializeField] private float approachDistance = 2.05f;
        [SerializeField] private float approachMinY = 1.36f;
        [SerializeField] private float approachMaxY = 1.64f;
        [SerializeField] private float stopSmoothTime = 0.35f;
        [SerializeField] private float approachSmoothTime = 0.45f;

        [Header("References")]
        [SerializeField] private Transform robotVisual;
        [SerializeField] private Transform dialogCloud;
        [SerializeField] private Graphic dialogVoicePulse;
        [SerializeField] private Animator robotAnimator;
        [SerializeField] private Transform hoverRingVisual;
        [SerializeField] private Light hoverLight;

        [Header("Articulated Mouth Rig")]
        [SerializeField] private Transform upperLip;
        [SerializeField] private Transform lowerJawPivot;
        [SerializeField] private Renderer mouthCoreRenderer;
        [SerializeField] private Transform[] voiceBars;
        [SerializeField] private float maxJawAngle = 27f;
        [SerializeField] private float maxLipLift = 0.005f;

        [Header("Audio & Floating Holographic Writing")]
        [SerializeField] private AudioClip voiceAudioClip;
        [SerializeField] private float voiceVolume = 0.85f;
        [SerializeField] [Range(0f, 1f)] private float audioSpatialBlend = 0.18f;
        [SerializeField] private Text welcomeTextLabel;
        [SerializeField] private string fullGreeting = "Welcome to the world of blockchain!\nPlace an orb to get to a concept!";
        [SerializeField] private float speechStartDelay = 0.25f;
        [SerializeField] private float charsPerSecond = 21f;
        [SerializeField] private float clausePauseSeconds = 0.42f;
        [SerializeField] private bool openOnStart = true;
        [SerializeField] private bool faceMainCamera = true;
        [SerializeField] private float turnSpeed = 6.5f;
        [SerializeField] private float cloudBobOffset = 0.012f;

        public bool IsEngaged => _engaged;
        public bool IsSpeaking => _voiceStarted && _voiceAudio != null && _voiceAudio.isPlaying;
        public float ApproachWeight => _approachWeight;

        private Vector3 _entryStartPos;
        private Vector3 _prevHoverPos;
        private Quaternion _baseVisualRot = Quaternion.identity;
        private Vector3 _baseCloudLocalPos = new Vector3(0f, 0.44f, 0f);
        private Vector3 _baseCloudScale = new Vector3(0.00078f, 0.00078f, 0.00078f);
        private CanvasGroup _dialogCanvasGroup;
        private Vector3 _upperLipBasePos;
        private Quaternion _jawBaseRot = Quaternion.identity;
        private float[] _voiceBarBaseHeights;
        private Material _mouthCoreMat;
        private Color _mouthBaseColor = new Color(0.16f, 0.88f, 1.0f);

        private float _totalElapsed;
        private float _patrolTime;
        private float _speechElapsed;
        private float _orbitMoveWeight = 1f;
        private float _orbitWeightVel;
        private float _approachWeight;
        private float _approachWeightVel;
        private float _dialogFade;
        private Vector3 _stoppedOrbitPos;
        private Vector3 _convergeTargetPos;

        private bool _engaged;
        private float _disengageTimer;
        private bool _hasHeadMoved;
        private bool _hasMouseMoved;
        private Vector3 _initialCamForward = Vector3.forward;
        private Vector3 _initialCamPos;
        private Vector2 _initialMousePos;

        private float _mouthOpen;
        private int _spokenChars;
        private float _pauseTimer;
        private float _charAccum;
        private int _newlineIndex = -1;
        private bool _pausedForClause;
        private bool _voiceStarted;
        private bool _initialized;
        private AudioSource _voiceAudio;
        private readonly float[] _audioSamples = new float[256];

        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

        private void EnsureBaseline()
        {
            if (_initialized) return;
            _initialized = true;

            _entryStartPos = ComputeSemicirclePoint(0f) + arriveFromOffset;
            if (Application.isPlaying)
                transform.localPosition = _entryStartPos;
            _prevHoverPos = Application.isPlaying ? _entryStartPos : transform.localPosition;
            _stoppedOrbitPos = ComputeSemicirclePoint(0f);
            _convergeTargetPos = _stoppedOrbitPos;

            if (robotVisual != null)
                _baseVisualRot = robotVisual.localRotation;
            if (dialogCloud != null)
            {
                _baseCloudLocalPos = dialogCloud.localPosition.sqrMagnitude > 1e-6f
                    ? dialogCloud.localPosition
                    : new Vector3(0f, 0.44f, 0f);
                _baseCloudScale = dialogCloud.localScale.sqrMagnitude > 1e-10f
                    ? dialogCloud.localScale
                    : new Vector3(0.00078f, 0.00078f, 0.00078f);
                _dialogCanvasGroup = dialogCloud.GetComponent<CanvasGroup>();
                if (_dialogCanvasGroup == null && Application.isPlaying)
                    _dialogCanvasGroup = dialogCloud.gameObject.AddComponent<CanvasGroup>();
            }
            if (upperLip != null)
                _upperLipBasePos = upperLip.localPosition;
            if (lowerJawPivot != null)
                _jawBaseRot = lowerJawPivot.localRotation;
            if (voiceBars != null && voiceBars.Length > 0)
            {
                _voiceBarBaseHeights = new float[voiceBars.Length];
                for (int i = 0; i < voiceBars.Length; i++)
                    _voiceBarBaseHeights[i] = voiceBars[i] != null ? voiceBars[i].localScale.y : 0.022f;
            }
            if (Application.isPlaying && mouthCoreRenderer != null && mouthCoreRenderer.sharedMaterial != null)
            {
                _mouthCoreMat = new Material(mouthCoreRenderer.sharedMaterial);
                mouthCoreRenderer.sharedMaterial = _mouthCoreMat;
                if (_mouthCoreMat.HasProperty("_BaseColor"))
                    _mouthBaseColor = _mouthCoreMat.GetColor("_BaseColor");
            }

            _newlineIndex = fullGreeting.IndexOf('\n');
        }

        private void Awake()
        {
            EnsureBaseline();
            ResetDialogVisuals();
        }

        private void Start()
        {
            if (openOnStart && robotAnimator != null)
            {
                robotAnimator.SetBool("Open_Anim", true);
                robotAnimator.Play("anim_Idle_Loop_S", 0, 0f);
                robotAnimator.Update(0f);
            }

            if (Camera.main != null)
            {
                Transform camT = Camera.main.transform;
                _initialCamForward = camT.forward;
                _initialCamPos = camT.position;

                if (faceMainCamera)
                {
                    Vector3 toCam = camT.position - transform.position;
                    toCam.y = 0f;
                    if (toCam.sqrMagnitude > 0.001f)
                        transform.rotation = Quaternion.LookRotation(toCam.normalized, Vector3.up);
                }
            }

            if (Mouse.current != null)
                _initialMousePos = Mouse.current.position.ReadValue();

            SetupAudioSource();
        }

        /// <summary>
        /// Engages the robot immediately (useful for external interaction triggers or testing).
        /// </summary>
        public void EngageNow()
        {
            if (!_engaged)
                BeginEngagement();
            _disengageTimer = disengageGraceSeconds;
        }

        /// <summary>
        /// Replays the robot's welcome speech, floating writing, and attached voice clip.
        /// </summary>
        public void ReplayGreeting()
        {
            EnsureBaseline();
            _engaged = true;
            _disengageTimer = disengageGraceSeconds;
            _spokenChars = 0;
            _charAccum = 0f;
            _pauseTimer = 0f;
            _pausedForClause = false;
            _voiceStarted = false;
            _speechElapsed = speechStartDelay;
            if (welcomeTextLabel != null)
                welcomeTextLabel.text = string.Empty;
            StartVoicePlayback();
        }

        private void ResetDialogVisuals()
        {
            _spokenChars = 0;
            _charAccum = 0f;
            _pauseTimer = 0f;
            _pausedForClause = false;
            _speechElapsed = 0f;
            _dialogFade = 0f;
            if (welcomeTextLabel != null)
                welcomeTextLabel.text = string.Empty;
            if (_dialogCanvasGroup != null)
                _dialogCanvasGroup.alpha = 0f;
        }

        private Vector3 ComputeSemicirclePoint(float patrolTime)
        {
            float phase = startPhaseRadians + patrolTime * orbitSpeed;
            float arcRad = Mathf.Sin(phase) * orbitArcHalfDegrees * Mathf.Deg2Rad;
            float cosA = Mathf.Cos(arcRad);
            float sinA = Mathf.Sin(arcRad);

            float x = orbitCenter.x + sinA * orbitRadiusX;
            float z = orbitCenter.z + cosA * orbitRadiusZ;
            float y = orbitCenter.y
                    + Mathf.Max(0f, cosA) * centerArcLift
                    + Mathf.Sin(patrolTime * hoverFrequency) * hoverAmplitude
                    + Mathf.Cos(patrolTime * hoverFrequency * 2.1f) * (hoverAmplitude * 0.20f);
            return new Vector3(x, y, z);
        }

        private void SetupAudioSource()
        {
            if (voiceAudioClip == null) return;
            _voiceAudio = gameObject.GetComponent<AudioSource>();
            if (_voiceAudio == null) _voiceAudio = gameObject.AddComponent<AudioSource>();
            _voiceAudio.clip = voiceAudioClip;
            _voiceAudio.loop = false;
            _voiceAudio.playOnAwake = false;
            _voiceAudio.spatialBlend = audioSpatialBlend;
            _voiceAudio.volume = voiceVolume;
        }

        private void StartVoicePlayback()
        {
            if (_voiceStarted || _voiceAudio == null || voiceAudioClip == null) return;
            _voiceStarted = true;
            _voiceAudio.clip = voiceAudioClip;
            _voiceAudio.volume = voiceVolume;
            _voiceAudio.Play();
        }

        private void StopVoicePlayback()
        {
            _voiceStarted = false;
            if (_voiceAudio != null && _voiceAudio.isPlaying)
                _voiceAudio.Stop();
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            _totalElapsed += dt;

            UpdateAttentionState(dt);
            UpdateFloatingTransform(dt);
            UpdateSpeechAndMouth(dt);
        }

        private void UpdateAttentionState(float dt)
        {
            Camera cam = Camera.main;
            if (cam == null) return;

            Transform camT = cam.transform;
            if (!_hasHeadMoved)
            {
                if (Vector3.Angle(camT.forward, _initialCamForward) > 3.5f
                    || Vector3.Distance(camT.position, _initialCamPos) > 0.30f)
                {
                    _hasHeadMoved = true;
                }
            }

            Vector3 botCenter = transform.position + new Vector3(0f, 0.08f, 0f);
            Vector3 toBot = botCenter - camT.position;
            float gazeAngle = toBot.sqrMagnitude > 0.001f ? Vector3.Angle(camT.forward, toBot.normalized) : 0f;
            bool headLooking = _hasHeadMoved && gazeAngle <= (_engaged ? headDisengageAngle : headEngageAngle);

            bool mousePointing = false;
            Mouse mouse = Mouse.current;
            if (mouse != null && Cursor.lockState != CursorLockMode.Locked)
            {
                Vector2 mp = mouse.position.ReadValue();
                if (!_hasMouseMoved && (mp - _initialMousePos).sqrMagnitude > 25f)
                    _hasMouseMoved = true;

                bool insideView = mp.x >= 0f && mp.x <= Screen.width && mp.y >= 0f && mp.y <= Screen.height;
                if (_hasMouseMoved && insideView)
                {
                    Ray mouseRay = cam.ScreenPointToRay(mp);
                    Vector3 toBotFromRay = botCenter - mouseRay.origin;
                    if (toBotFromRay.sqrMagnitude > 0.001f)
                    {
                        float pointerAngle = Vector3.Angle(mouseRay.direction, toBotFromRay.normalized);
                        mousePointing = pointerAngle <= (_engaged ? mouseDisengageAngle : mouseEngageAngle);
                    }
                }
            }

            bool attendingNow = headLooking || mousePointing;
            if (!_engaged && attendingNow)
            {
                BeginEngagement();
            }
            else if (_engaged)
            {
                if (attendingNow)
                    _disengageTimer = disengageGraceSeconds;
                else
                    _disengageTimer -= dt;

                if (_disengageTimer <= 0f)
                    EndEngagement();
            }
        }

        private void BeginEngagement()
        {
            _engaged = true;
            _disengageTimer = disengageGraceSeconds;
            _speechElapsed = 0f;
            _spokenChars = 0;
            _charAccum = 0f;
            _pauseTimer = 0f;
            _pausedForClause = false;
            _voiceStarted = false;
            _stoppedOrbitPos = transform.localPosition;
            _convergeTargetPos = ComputeApproachTarget(_stoppedOrbitPos);
            if (welcomeTextLabel != null)
                welcomeTextLabel.text = string.Empty;
        }

        private void EndEngagement()
        {
            _engaged = false;
            StopVoicePlayback();
        }

        private Vector3 ComputeApproachTarget(Vector3 currentPos)
        {
            Camera cam = Camera.main;
            if (cam == null) return currentPos;

            Vector3 camPos = cam.transform.position;
            Vector3 flatDir = currentPos - camPos;
            flatDir.y = 0f;
            if (flatDir.sqrMagnitude < 0.01f)
                flatDir = new Vector3(cam.transform.forward.x, 0f, cam.transform.forward.z);
            flatDir.Normalize();

            // Keep robot from cutting straight through the vertical energy tube behind center console
            if (Mathf.Abs(flatDir.x) < 0.28f && flatDir.z > 0.5f)
                flatDir = new Vector3(currentPos.x >= 0f ? 0.30f : -0.30f, 0f, flatDir.z).normalized;

            float dist = Vector3.Distance(new Vector3(camPos.x, 0f, camPos.z), new Vector3(currentPos.x, 0f, currentPos.z));
            float targetDist = Mathf.Min(approachDistance, Mathf.Max(1.65f, dist * 0.72f));
            Vector3 nearPos = camPos + flatDir * targetDist;
            nearPos.y = Mathf.Clamp(camPos.y - 0.24f, approachMinY, approachMaxY);
            return nearPos;
        }

        private void UpdateFloatingTransform(float dt)
        {
            EnsureBaseline();

            _orbitMoveWeight = Mathf.SmoothDamp(_orbitMoveWeight, _engaged ? 0f : 1f, ref _orbitWeightVel, stopSmoothTime, Mathf.Infinity, dt);
            _approachWeight = Mathf.SmoothDamp(_approachWeight, _engaged ? 1f : 0f, ref _approachWeightVel, approachSmoothTime, Mathf.Infinity, dt);
            _patrolTime += dt * _orbitMoveWeight;

            float arriveT = arrivalDuration > 0.01f ? Mathf.Clamp01(_totalElapsed / arrivalDuration) : 1f;
            float smoothT = arriveT * arriveT * (3f - 2f * arriveT);

            Vector3 orbitPos = ComputeSemicirclePoint(_patrolTime);
            float arriveArcLift = Mathf.Sin(arriveT * Mathf.PI) * 0.28f;
            Vector3 patrolWorldPos = Vector3.Lerp(_entryStartPos, orbitPos, smoothT) + new Vector3(0f, arriveArcLift, 0f);

            if (_engaged)
                _convergeTargetPos = ComputeApproachTarget(patrolWorldPos);

            Vector3 nearBob = new Vector3(
                Mathf.Sin(_totalElapsed * 1.35f) * 0.025f,
                Mathf.Sin(_totalElapsed * hoverFrequency) * 0.042f,
                Mathf.Cos(_totalElapsed * 1.1f) * 0.018f
            );
            Vector3 newPos = Vector3.Lerp(patrolWorldPos, _convergeTargetPos + nearBob, _approachWeight);
            Vector3 velocity = dt > 0.0001f ? (newPos - _prevHoverPos) / dt : Vector3.zero;
            _prevHoverPos = newPos;
            transform.localPosition = newPos;

            if (faceMainCamera && Camera.main != null)
            {
                Vector3 toCam = Camera.main.transform.position - transform.position;
                toCam.y = 0f;
                if (toCam.sqrMagnitude > 0.001f)
                {
                    Quaternion targetRot = Quaternion.LookRotation(toCam.normalized, Vector3.up);
                    transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, dt * turnSpeed);
                }
            }

            if (robotVisual != null)
            {
                Vector3 localVel = transform.InverseTransformDirection(velocity);
                float swayScale = Mathf.Lerp(1f, 0.35f, _approachWeight);
                float bankRoll = Mathf.Clamp(-localVel.x * bankStrength, -18f, 18f);
                float pitchVel = Mathf.Clamp(localVel.z * bankStrength * 0.55f, -12f, 12f);
                float swayZ = Mathf.Sin(_totalElapsed * hoverFrequency * 0.9f) * (tiltDegrees * swayScale) + bankRoll;
                float nodX = Mathf.Cos(_totalElapsed * hoverFrequency * 1.15f) * (tiltDegrees * 0.65f * swayScale) + pitchVel;
                float peekYaw = Mathf.Sin(_patrolTime * orbitSpeed * 1.2f) * (tiltDegrees * 0.7f * _orbitMoveWeight);
                Quaternion targetVisRot = _baseVisualRot * Quaternion.Euler(nodX, peekYaw, swayZ);
                robotVisual.localRotation = Quaternion.Slerp(robotVisual.localRotation, targetVisRot, dt * 8f);
            }

            if (hoverRingVisual != null)
            {
                float ringPulse = 1.0f + Mathf.Sin(_totalElapsed * 5.2f) * 0.14f + Mathf.Abs(velocity.y) * 0.18f;
                hoverRingVisual.localScale = new Vector3(ringPulse, 1f, ringPulse);
                hoverRingVisual.Rotate(Vector3.up, Mathf.Lerp(155f, 215f, _approachWeight) * dt, Space.Self);
            }

            if (hoverLight != null)
                hoverLight.intensity = Mathf.Lerp(1.55f, 2.05f, _approachWeight) + Mathf.Sin(_totalElapsed * 4.5f) * 0.35f;

            float targetFade = (_engaged && _approachWeight > 0.25f) ? 1f : 0f;
            _dialogFade = Mathf.MoveTowards(_dialogFade, targetFade, dt * (_engaged ? 4.0f : 5.5f));
            if (_dialogCanvasGroup != null)
                _dialogCanvasGroup.alpha = _dialogFade;

            if (dialogCloud != null)
            {
                float scaleFactor = Mathf.Lerp(0.86f, 1f, _dialogFade);
                dialogCloud.localScale = _baseCloudScale * scaleFactor;
                float cloudBob = Mathf.Sin(_totalElapsed * hoverFrequency - 0.55f) * cloudBobOffset;
                dialogCloud.localPosition = _baseCloudLocalPos + new Vector3(0f, cloudBob, 0f);
            }
        }

        private void UpdateSpeechAndMouth(float dt)
        {
            EnsureBaseline();

            float typingOpen = 0f;
            bool activelyTyping = false;

            if (_engaged && _approachWeight > 0.25f)
            {
                _speechElapsed += dt;

                if (_speechElapsed >= speechStartDelay)
                {
                    StartVoicePlayback();

                    if (_spokenChars < fullGreeting.Length)
                    {
                        if (_pauseTimer > 0f)
                        {
                            _pauseTimer -= dt;
                        }
                        else
                        {
                            _charAccum += dt * charsPerSecond;
                            while (_charAccum >= 1f && _spokenChars < fullGreeting.Length)
                            {
                                _charAccum -= 1f;
                                _spokenChars++;

                                if (welcomeTextLabel != null)
                                    welcomeTextLabel.text = fullGreeting.Substring(0, _spokenChars);

                                if (!_pausedForClause && _newlineIndex > 0 && _spokenChars == _newlineIndex + 1)
                                {
                                    _pausedForClause = true;
                                    _pauseTimer = clausePauseSeconds;
                                    break;
                                }
                            }

                            if (_pauseTimer <= 0f && _spokenChars < fullGreeting.Length)
                            {
                                activelyTyping = true;
                                char cur = fullGreeting[Mathf.Clamp(_spokenChars - 1, 0, fullGreeting.Length - 1)];
                                float vowelBoost = IsVowel(cur) ? 1.0f : (char.IsWhiteSpace(cur) ? 0.15f : 0.65f);
                                float syllWave = 0.45f + 0.55f * Mathf.Abs(Mathf.Sin(_speechElapsed * 19f) * 0.7f + Mathf.Cos(_speechElapsed * 11.5f) * 0.3f);
                                typingOpen = Mathf.Clamp01(vowelBoost * syllWave);
                            }
                        }
                    }
                    else if (welcomeTextLabel != null && welcomeTextLabel.text != fullGreeting)
                    {
                        welcomeTextLabel.text = fullGreeting;
                    }
                }
            }
            else if (!_engaged && _dialogFade <= 0.01f)
            {
                _speechElapsed = 0f;
                if (welcomeTextLabel != null && welcomeTextLabel.text.Length > 0)
                    welcomeTextLabel.text = string.Empty;
            }

            float audioOpen = 0f;
            bool audioPlaying = _engaged && _voiceAudio != null && _voiceAudio.isPlaying;
            if (audioPlaying)
            {
                _voiceAudio.GetOutputData(_audioSamples, 0);
                float sumSq = 0f;
                for (int i = 0; i < _audioSamples.Length; i++)
                    sumSq += _audioSamples[i] * _audioSamples[i];
                float rms = Mathf.Sqrt(sumSq / _audioSamples.Length);
                audioOpen = Mathf.Clamp01(rms * 5.8f);
            }

            bool activelySpeaking = activelyTyping || (audioPlaying && audioOpen > 0.04f);
            float targetOpen = Mathf.Clamp01(Mathf.Max(audioOpen, typingOpen * 0.85f));
            float lerpSpeed = activelySpeaking ? 28f : 12f;
            _mouthOpen = Mathf.Lerp(_mouthOpen, targetOpen, dt * lerpSpeed);

            if (lowerJawPivot != null)
                lowerJawPivot.localRotation = _jawBaseRot * Quaternion.Euler(_mouthOpen * maxJawAngle, 0f, 0f);

            if (upperLip != null)
                upperLip.localPosition = _upperLipBasePos + new Vector3(0f, _mouthOpen * maxLipLift, 0f);

            if (voiceBars != null)
            {
                int sliceLen = _audioSamples.Length / Mathf.Max(1, voiceBars.Length);
                for (int i = 0; i < voiceBars.Length; i++)
                {
                    if (voiceBars[i] == null) continue;
                    float bandEnergy = 0f;
                    if (audioPlaying)
                    {
                        float peak = 0f;
                        int start = i * sliceLen;
                        for (int k = 0; k < sliceLen; k++)
                            peak = Mathf.Max(peak, Mathf.Abs(_audioSamples[start + k]));
                        bandEnergy = Mathf.Clamp01(peak * 4.5f);
                    }
                    float fallbackWave = activelySpeaking ? (0.35f + 0.65f * Mathf.Abs(Mathf.Sin(_totalElapsed * (14f + i * 5.2f) + i))) : 0.16f;
                    float factor = Mathf.Lerp(0.22f, 1.38f, Mathf.Max(bandEnergy, _mouthOpen * fallbackWave));
                    float baseH = (_voiceBarBaseHeights != null && i < _voiceBarBaseHeights.Length) ? _voiceBarBaseHeights[i] : 0.022f;
                    Vector3 s = voiceBars[i].localScale;
                    voiceBars[i].localScale = new Vector3(s.x, baseH * factor, s.z);
                }
            }

            if (_mouthCoreMat != null)
            {
                float emit = activelySpeaking ? (1.7f + _mouthOpen * 3.0f) : (0.95f + Mathf.Sin(_totalElapsed * 2.4f) * 0.22f);
                _mouthCoreMat.SetColor(EmissionColorId, _mouthBaseColor * emit);
            }

            if (dialogVoicePulse != null)
            {
                float p = activelySpeaking ? (0.55f + 0.45f * _mouthOpen) : (0.35f + 0.18f * Mathf.Sin(_totalElapsed * 3.0f));
                dialogVoicePulse.color = new Color(0.18f, 0.92f, 1.0f, p);
            }
        }

        private static bool IsVowel(char ch)
        {
            char c = char.ToLowerInvariant(ch);
            return c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u';
        }
    }
}
