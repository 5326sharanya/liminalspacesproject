using UnityEngine;
using UnityEngine.UI;

namespace BlockchainGuide
{
    /// <summary>
    /// Controls the welcoming spherical guide robot inside Unit 1: Introduction to Blockchain.
    /// Smoothly hovers closer upon arrival, types floating glowing writing (no dialog box),
    /// animates its articulated mouth and voice equalizer bars, and faces the visitor.
    /// </summary>
    public class Unit1RobotGuide : MonoBehaviour
    {
        [Header("Floating Hover & Arrival")]
        [SerializeField] private Vector3 restHoverPos = new Vector3(0f, 1.48f, 2.35f);
        [SerializeField] private Vector3 arriveOffset = new Vector3(0.45f, 0.85f, 2.25f);
        [SerializeField] private float arrivalDuration = 1.35f;
        [SerializeField] private float hoverAmplitude = 0.11f;
        [SerializeField] private float hoverFrequency = 2.0f;
        [SerializeField] private float swayAmplitudeX = 0.24f;
        [SerializeField] private float swayFrequencyX = 0.55f;
        [SerializeField] private float tiltDegrees = 6.5f;

        [Header("References")]
        [SerializeField] private Transform robotVisual;
        [SerializeField] private Transform floatingTextRoot;
        [SerializeField] private Animator robotAnimator;
        [SerializeField] private Transform hoverRingVisual;
        [SerializeField] private Light hoverLight;

        [Header("Articulated Mouth Rig")]
        [SerializeField] private Transform upperLip;
        [SerializeField] private Transform lowerJawPivot;
        [SerializeField] private Renderer mouthCoreRenderer;
        [SerializeField] private Transform[] voiceBars;
        [SerializeField] private float maxJawAngle = 26f;
        [SerializeField] private float maxLipLift = 0.0045f;

        [Header("Welcome Voice & Writing")]
        [SerializeField] private AudioClip voiceAudioClip;
        [SerializeField] private float voiceVolume = 0.80f;
        [SerializeField] private Text welcomeTextLabel;
        [SerializeField] private string fullGreeting = "This is Unit 1:\nIntroduction to Blockchain.";
        [SerializeField] private float speechStartDelay = 0.45f;
        [SerializeField] private float charsPerSecond = 20f;
        [SerializeField] private float clausePauseSeconds = 0.35f;

        public string CurrentText => welcomeTextLabel != null ? welcomeTextLabel.text : string.Empty;
        public bool IsSpeaking => _voiceStarted && _voiceAudio != null && _voiceAudio.isPlaying;

        private Vector3 _entryStartPos;
        private Vector3 _baseTextLocalPos = new Vector3(0f, 0.58f, 0f);
        private Quaternion _baseVisualRot = Quaternion.identity;
        private Vector3 _upperLipBasePos;
        private Quaternion _jawBaseRot = Quaternion.identity;
        private float[] _voiceBarBaseHeights;
        private Material _mouthCoreMat;
        private Color _mouthBaseColor = new Color(0.16f, 0.88f, 1.0f);
        private CanvasGroup _textCanvasGroup;
        private AudioSource _voiceAudio;

        private float _elapsed;
        private float _mouthOpen;
        private int _spokenChars;
        private float _charAccum;
        private float _pauseTimer;
        private int _newlineIndex = -1;
        private bool _pausedForClause;
        private bool _voiceStarted;
        private bool _initialized;
        private readonly float[] _audioSamples = new float[256];

        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

        private void EnsureBaseline()
        {
            if (_initialized) return;
            _initialized = true;

            _entryStartPos = restHoverPos + arriveOffset;
            if (Application.isPlaying)
                transform.localPosition = _entryStartPos;

            if (robotVisual != null)
                _baseVisualRot = robotVisual.localRotation;

            if (floatingTextRoot != null)
            {
                _baseTextLocalPos = floatingTextRoot.localPosition.sqrMagnitude > 1e-6f
                    ? floatingTextRoot.localPosition
                    : new Vector3(0f, 0.58f, 0f);
                _textCanvasGroup = floatingTextRoot.GetComponent<CanvasGroup>();
                if (_textCanvasGroup == null && Application.isPlaying)
                    _textCanvasGroup = floatingTextRoot.gameObject.AddComponent<CanvasGroup>();
            }

            if (upperLip != null) _upperLipBasePos = upperLip.localPosition;
            if (lowerJawPivot != null) _jawBaseRot = lowerJawPivot.localRotation;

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
            if (welcomeTextLabel != null)
                welcomeTextLabel.text = string.Empty;
            if (_textCanvasGroup != null)
                _textCanvasGroup.alpha = 0f;
        }

        private void Start()
        {
            if (robotAnimator != null)
            {
                robotAnimator.SetBool("Open_Anim", true);
                robotAnimator.Play("anim_Idle_Loop_S", 0, 0f);
                robotAnimator.Update(0f);
            }

            FaceCameraImmediate();
            SetupAudioSource();
        }

        private void FaceCameraImmediate()
        {
            if (Camera.main == null) return;
            Vector3 toCam = Camera.main.transform.position - transform.position;
            toCam.y = 0f;
            if (toCam.sqrMagnitude > 0.001f)
                transform.rotation = Quaternion.LookRotation(toCam.normalized, Vector3.up);
        }

        private void SetupAudioSource()
        {
            _voiceAudio = gameObject.GetComponent<AudioSource>();
            if (_voiceAudio == null) _voiceAudio = gameObject.AddComponent<AudioSource>();
            _voiceAudio.clip = voiceAudioClip != null ? voiceAudioClip : SynthesizeGreetingToneClip();
            _voiceAudio.loop = false;
            _voiceAudio.playOnAwake = false;
            _voiceAudio.spatialBlend = 0.15f;
            _voiceAudio.volume = voiceVolume;
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            _elapsed += dt;
            UpdateHover(dt);
            UpdateSpeechAndMouth(dt);
        }

        private void UpdateHover(float dt)
        {
            EnsureBaseline();

            float arriveT = arrivalDuration > 0.01f ? Mathf.Clamp01(_elapsed / arrivalDuration) : 1f;
            float smoothArrive = arriveT * arriveT * (3f - 2f * arriveT);

            Vector3 idleDrift = new Vector3(
                Mathf.Sin(_elapsed * swayFrequencyX) * swayAmplitudeX * smoothArrive,
                Mathf.Sin(_elapsed * hoverFrequency) * hoverAmplitude + Mathf.Sin(arriveT * Mathf.PI) * 0.18f,
                Mathf.Cos(_elapsed * 1.15f) * 0.05f
            );
            transform.localPosition = Vector3.Lerp(_entryStartPos, restHoverPos, smoothArrive) + idleDrift;

            if (Camera.main != null)
            {
                Vector3 toCam = Camera.main.transform.position - transform.position;
                toCam.y = 0f;
                if (toCam.sqrMagnitude > 0.001f)
                {
                    Quaternion target = Quaternion.LookRotation(toCam.normalized, Vector3.up);
                    transform.rotation = Quaternion.Slerp(transform.rotation, target, dt * 6f);
                }
            }

            if (robotVisual != null)
            {
                float rollZ = Mathf.Sin(_elapsed * swayFrequencyX * 1.4f) * tiltDegrees;
                float pitchX = Mathf.Cos(_elapsed * hoverFrequency * 1.1f) * (tiltDegrees * 0.65f);
                robotVisual.localRotation = Quaternion.Slerp(
                    robotVisual.localRotation,
                    _baseVisualRot * Quaternion.Euler(pitchX, 0f, rollZ),
                    dt * 7f);
            }

            if (hoverRingVisual != null)
            {
                float ringPulse = 1.0f + Mathf.Sin(_elapsed * 5.0f) * 0.13f;
                hoverRingVisual.localScale = new Vector3(ringPulse, 1f, ringPulse);
                hoverRingVisual.Rotate(Vector3.up, 165f * dt, Space.Self);
            }

            if (hoverLight != null)
                hoverLight.intensity = 1.75f + Mathf.Sin(_elapsed * 4.2f) * 0.35f;

            if (_textCanvasGroup != null)
                _textCanvasGroup.alpha = Mathf.Clamp01((_elapsed - (speechStartDelay * 0.7f)) / 0.35f);

            if (floatingTextRoot != null)
            {
                float textBob = Mathf.Sin(_elapsed * hoverFrequency - 0.5f) * 0.012f;
                floatingTextRoot.localPosition = _baseTextLocalPos + new Vector3(0f, textBob, 0f);
            }
        }

        private void UpdateSpeechAndMouth(float dt)
        {
            EnsureBaseline();

            float typingOpen = 0f;
            bool activelyTyping = false;

            if (_elapsed >= speechStartDelay)
            {
                if (!_voiceStarted && _voiceAudio != null && _voiceAudio.clip != null)
                {
                    _voiceStarted = true;
                    _voiceAudio.Play();
                }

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
                            float syllWave = 0.45f + 0.55f * Mathf.Abs(Mathf.Sin(_elapsed * 18f) * 0.7f + Mathf.Cos(_elapsed * 11f) * 0.3f);
                            typingOpen = Mathf.Clamp01(syllWave);
                        }
                    }
                }
                else if (welcomeTextLabel != null && welcomeTextLabel.text != fullGreeting)
                {
                    welcomeTextLabel.text = fullGreeting;
                }
            }

            float audioOpen = 0f;
            bool audioPlaying = _voiceAudio != null && _voiceAudio.isPlaying;
            if (audioPlaying)
            {
                _voiceAudio.GetOutputData(_audioSamples, 0);
                float sumSq = 0f;
                for (int i = 0; i < _audioSamples.Length; i++)
                    sumSq += _audioSamples[i] * _audioSamples[i];
                audioOpen = Mathf.Clamp01(Mathf.Sqrt(sumSq / _audioSamples.Length) * 5.8f);
            }

            bool speaking = activelyTyping || (audioPlaying && audioOpen > 0.04f);
            _mouthOpen = Mathf.Lerp(_mouthOpen, Mathf.Clamp01(Mathf.Max(audioOpen, typingOpen * 0.85f)), dt * (speaking ? 26f : 12f));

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
                    float fallback = speaking ? (0.35f + 0.65f * Mathf.Abs(Mathf.Sin(_elapsed * (14f + i * 5f) + i))) : 0.16f;
                    float factor = Mathf.Lerp(0.22f, 1.38f, Mathf.Max(bandEnergy, _mouthOpen * fallback));
                    float baseH = (_voiceBarBaseHeights != null && i < _voiceBarBaseHeights.Length) ? _voiceBarBaseHeights[i] : 0.022f;
                    Vector3 s = voiceBars[i].localScale;
                    voiceBars[i].localScale = new Vector3(s.x, baseH * factor, s.z);
                }
            }

            if (_mouthCoreMat != null)
            {
                float emit = speaking ? (1.7f + _mouthOpen * 3.0f) : (0.95f + Mathf.Sin(_elapsed * 2.4f) * 0.22f);
                _mouthCoreMat.SetColor(EmissionColorId, _mouthBaseColor * emit);
            }
        }

        private static AudioClip SynthesizeGreetingToneClip()
        {
            const int sampleRate = 44100;
            // Expressive futuristic melodic cadence matching syllable rhythm
            float[] notes = { 523.25f, 659.25f, 783.99f, 587.33f, 698.46f, 880.00f, 783.99f, 1046.50f };
            float noteDur = 0.24f;
            float totalDur = notes.Length * noteDur + 0.35f;
            int totalSamples = Mathf.RoundToInt(sampleRate * totalDur);
            float[] data = new float[totalSamples];

            for (int n = 0; n < notes.Length; n++)
            {
                int startIdx = Mathf.RoundToInt(n * noteDur * sampleRate);
                int len = Mathf.RoundToInt(noteDur * 0.88f * sampleRate);
                float freq = notes[n];
                for (int j = 0; j < len && startIdx + j < totalSamples; j++)
                {
                    float u = (float)j / len;
                    float env = Mathf.Sin(u * Mathf.PI);
                    float tone = Mathf.Sin(2f * Mathf.PI * freq * (j / (float)sampleRate)) * 0.36f
                               + Mathf.Sin(2f * Mathf.PI * (freq * 1.5f) * (j / (float)sampleRate)) * 0.14f;
                    data[startIdx + j] += tone * env * 0.6f;
                }
            }

            var clip = AudioClip.Create("Unit1RobotChime", totalSamples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
