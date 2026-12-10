using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace BlockchainGuide
{
    /// <summary>
    /// Orchestrates a smooth radiant energy convergence, shockwave explosion, particle burst,
    /// harmonic portal audio, and luminous crossfade transition into a destination world scene.
    /// </summary>
    public class OrbPortalTransitionFX : MonoBehaviour
    {
        private static OrbPortalTransitionFX _instance;

        [Header("Timing")]
        [SerializeField] private float chargeDuration = 0.30f;
        [SerializeField] private float fadeStartTime = 0.92f;
        [SerializeField] private float totalTransitionDuration = 1.85f;

        private bool _active;
        private float _elapsed;
        private Vector3 _origin;
        private Color _themeColor;
        private string _targetScene;

        private bool _explosionFired;
        private Camera _cam;
        private float _baseFov = 60f;
        private Vector3 _camBaseLocalPos;

        private Transform _coreSphere;
        private Transform _shockwaveRing;
        private Transform _outerDome;
        private Material _coreMat;
        private Material _ringMat;
        private Material _domeMat;
        private Light _burstLight;
        private ParticleSystem _radialSparks;
        private ParticleSystem _risingMotes;
        private CanvasGroup _screenFadeGroup;
        private Image _screenFadeImage;
        private AudioSource _sfxSource;
        private Texture2D _softGlowTex;

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int ColorId = Shader.PropertyToID("_Color");

        /// <summary>
        /// Triggers a smooth energy explosion from <paramref name="origin"/> and loads <paramref name="targetSceneName"/>.
        /// </summary>
        public static void TriggerTransition(Vector3 origin, Color themeColor, string targetSceneName)
        {
            if (string.IsNullOrEmpty(targetSceneName)) return;
            if (_instance == null)
            {
                var go = new GameObject("OrbPortalTransitionFX");
                _instance = go.AddComponent<OrbPortalTransitionFX>();
            }
            _instance.Begin(origin, themeColor, targetSceneName);
        }

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
        }

        private void OnDestroy()
        {
            if (_instance == this) _instance = null;
            if (_coreMat != null) Destroy(_coreMat);
            if (_ringMat != null) Destroy(_ringMat);
            if (_domeMat != null) Destroy(_domeMat);
            if (_softGlowTex != null) Destroy(_softGlowTex);
        }

        private void Begin(Vector3 origin, Color themeColor, string targetSceneName)
        {
            if (_active) return;
            _active = true;
            _elapsed = 0f;
            _explosionFired = false;
            _origin = origin;
            _themeColor = themeColor;
            _targetScene = targetSceneName;

            _cam = Camera.main;
            if (_cam != null)
            {
                _baseFov = _cam.fieldOfView;
                _camBaseLocalPos = _cam.transform.localPosition;
            }

            BuildVisualRig();
            PlayPortalSound();
        }

        private void BuildVisualRig()
        {
            transform.position = _origin;

            _softGlowTex = CreateRadialGlowTexture(64);
            Shader particleShader = FindAdditiveParticleShader();

            _coreMat = CreateAdditiveMaterial(particleShader, Color.Lerp(_themeColor, Color.white, 0.55f));
            _ringMat = CreateAdditiveMaterial(particleShader, _themeColor);
            _domeMat = CreateAdditiveMaterial(particleShader, Color.Lerp(_themeColor, new Color(0.45f, 0.52f, 1.0f), 0.45f));

            _coreSphere = CreatePrimitiveShell("CorePlasmaSphere", PrimitiveType.Sphere, _coreMat, 0.14f);
            _shockwaveRing = CreatePrimitiveShell("ShockwaveRingDisc", PrimitiveType.Cylinder, _ringMat, 0.18f);
            _shockwaveRing.localScale = new Vector3(0.20f, 0.015f, 0.20f);
            _shockwaveRing.localRotation = Quaternion.Euler(7f, 0f, -5f);
            _outerDome = CreatePrimitiveShell("OuterEnergyDome", PrimitiveType.Sphere, _domeMat, 0.16f);

            var lightGo = new GameObject("ExplosionBurstLight");
            lightGo.transform.SetParent(transform, false);
            _burstLight = lightGo.AddComponent<Light>();
            _burstLight.type = LightType.Point;
            _burstLight.color = Color.Lerp(_themeColor, Color.white, 0.35f);
            _burstLight.range = 24f;
            _burstLight.intensity = 1.5f;

            _radialSparks = CreateBurstParticles("RadialPlasmaSparks", particleShader, 160, 5.5f, 12.5f, 0.16f, 0.02f, false);
            _risingMotes = CreateBurstParticles("OrbitalPortalEmbers", particleShader, 90, 2.2f, 5.2f, 0.24f, 0.05f, true);

            BuildScreenFadeOverlay();
        }

        private Transform CreatePrimitiveShell(string goName, PrimitiveType type, Material mat, float initScale)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = goName;
            go.transform.SetParent(transform, false);
            go.transform.localScale = Vector3.one * initScale;
            var col = go.GetComponent<Collider>();
            if (col != null) Destroy(col);
            var rend = go.GetComponent<Renderer>();
            if (rend != null)
            {
                rend.sharedMaterial = mat;
                rend.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                rend.receiveShadows = false;
            }
            return go.transform;
        }

        private ParticleSystem CreateBurstParticles(
            string goName,
            Shader shader,
            int count,
            float minSpeed,
            float maxSpeed,
            float startSize,
            float endSize,
            bool upwardDrift)
        {
            var go = new GameObject(goName);
            go.transform.SetParent(transform, false);
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = ps.main;
            main.playOnAwake = false;
            main.loop = false;
            main.duration = 1.6f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.85f, 1.45f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(minSpeed, maxSpeed);
            main.startSize = new ParticleSystem.MinMaxCurve(startSize * 0.65f, startSize * 1.35f);
            main.startColor = new ParticleSystem.MinMaxGradient(
                Color.Lerp(_themeColor, Color.white, 0.6f),
                Color.Lerp(_themeColor, new Color(0.55f, 0.72f, 1.0f), 0.45f));
            main.gravityModifier = upwardDrift ? -0.35f : 0f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = count + 32;

            var emission = ps.emission;
            emission.enabled = true;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)count) });

            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = upwardDrift ? ParticleSystemShapeType.Hemisphere : ParticleSystemShapeType.Sphere;
            shape.radius = 0.22f;

            var limitVel = ps.limitVelocityOverLifetime;
            limitVel.enabled = true;
            limitVel.dampen = 0.08f;

            var sizeCurve = new AnimationCurve(
                new Keyframe(0f, 0.35f),
                new Keyframe(0.18f, 1.0f),
                new Keyframe(1f, endSize / Mathf.Max(0.01f, startSize)));
            var sol = ps.sizeOverLifetime;
            sol.enabled = true;
            sol.size = new ParticleSystem.MinMaxCurve(1f, sizeCurve);

            var colOverLife = ps.colorOverLifetime;
            colOverLife.enabled = true;
            var grad = new Gradient();
            grad.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(_themeColor, 0.55f), new GradientColorKey(new Color(0.5f, 0.8f, 1f), 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.12f), new GradientAlphaKey(0.6f, 0.6f), new GradientAlphaKey(0f, 1f) });
            colOverLife.color = new ParticleSystem.MinMaxGradient(grad);

            var psRend = go.GetComponent<ParticleSystemRenderer>();
            if (psRend != null)
            {
                var pMat = CreateAdditiveMaterial(shader, Color.white);
                pMat.mainTexture = _softGlowTex;
                psRend.sharedMaterial = pMat;
                psRend.renderMode = upwardDrift ? ParticleSystemRenderMode.Billboard : ParticleSystemRenderMode.Stretch;
                psRend.lengthScale = 2.4f;
                psRend.velocityScale = 0.12f;
                psRend.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                psRend.receiveShadows = false;
            }
            return ps;
        }

        private void BuildScreenFadeOverlay()
        {
            var canvasGo = new GameObject("PortalScreenFadeCanvas");
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 500;
            canvasGo.AddComponent<CanvasScaler>();

            _screenFadeGroup = canvasGo.AddComponent<CanvasGroup>();
            _screenFadeGroup.alpha = 0f;
            _screenFadeGroup.blocksRaycasts = true;

            var imgGo = new GameObject("PortalWhiteout");
            imgGo.transform.SetParent(canvasGo.transform, false);
            _screenFadeImage = imgGo.AddComponent<Image>();
            _screenFadeImage.color = Color.Lerp(_themeColor, Color.white, 0.78f);
            var rt = _screenFadeImage.rectTransform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private void PlayPortalSound()
        {
            _sfxSource = gameObject.AddComponent<AudioSource>();
            _sfxSource.spatialBlend = 0f;
            _sfxSource.volume = 0.75f;
            _sfxSource.clip = SynthesizeSmoothExplosionClip();
            _sfxSource.Play();
        }

        private void Update()
        {
            if (!_active) return;

            float dt = Time.deltaTime;
            _elapsed += dt;

            if (_elapsed < chargeDuration)
            {
                float u = Mathf.Clamp01(_elapsed / chargeDuration);
                float smoothU = u * u * (3f - 2f * u);
                SetShellState(_coreSphere, _coreMat, Mathf.Lerp(0.14f, 0.44f, smoothU), Mathf.Lerp(0.45f, 0.95f, smoothU));
                SetShellState(_shockwaveRing, _ringMat, new Vector3(0.22f, 0.015f, 0.22f), smoothU * 0.4f);
                SetShellState(_outerDome, _domeMat, 0.18f, smoothU * 0.25f);
                if (_burstLight != null) _burstLight.intensity = Mathf.Lerp(1.5f, 8.5f, smoothU);
                if (_cam != null) _cam.fieldOfView = Mathf.Lerp(_baseFov, _baseFov - 2.2f, smoothU);
            }
            else
            {
                if (!_explosionFired)
                {
                    _explosionFired = true;
                    if (_radialSparks != null) _radialSparks.Play();
                    if (_risingMotes != null) _risingMotes.Play();
                }

                float tPost = _elapsed - chargeDuration;
                float waveDur = Mathf.Max(0.2f, totalTransitionDuration - chargeDuration);
                float u = Mathf.Clamp01(tPost / waveDur);
                float easeOut = 1f - Mathf.Pow(1f - u, 3f);

                // Expanding core plasma flash
                float coreScale = Mathf.Lerp(0.45f, 10.5f, easeOut);
                float coreAlpha = Mathf.Clamp01(1f - Mathf.Pow(u, 0.68f)) * 0.90f;
                SetShellState(_coreSphere, _coreMat, coreScale, coreAlpha);

                // Horizontal shockwave ring sweeping past the hall
                float ringRad = Mathf.Lerp(0.35f, 24.0f, easeOut);
                float ringAlpha = Mathf.Clamp01(1f - Mathf.Pow(u, 0.78f)) * 0.78f;
                SetShellState(_shockwaveRing, _ringMat, new Vector3(ringRad, 0.025f, ringRad), ringAlpha);
                if (_shockwaveRing != null) _shockwaveRing.Rotate(Vector3.up, 72f * dt, Space.Self);

                // Secondary outer iridescent dome wave
                float domeU = Mathf.Clamp01((tPost - 0.05f) / waveDur);
                float domeEase = 1f - Mathf.Pow(1f - domeU, 2.6f);
                SetShellState(_outerDome, _domeMat, Mathf.Lerp(0.30f, 16.5f, domeEase), Mathf.Clamp01(1f - domeU) * 0.55f);

                if (_burstLight != null)
                    _burstLight.intensity = Mathf.Lerp(14.5f, 3.0f, easeOut);

                if (_cam != null)
                {
                    float fovWave = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(tPost / 0.85f));
                    _cam.fieldOfView = Mathf.Lerp(_baseFov - 2.2f, _baseFov + 9.5f, fovWave);
                    float shakeMag = 0.024f * Mathf.Exp(-tPost * 4.5f);
                    _cam.transform.localPosition = _camBaseLocalPos + new Vector3(
                        Mathf.Sin(tPost * 42f) * shakeMag,
                        Mathf.Cos(tPost * 53f) * shakeMag,
                        0f);
                }
            }

            if (_screenFadeGroup != null && _elapsed >= fadeStartTime)
            {
                float fadeDur = Mathf.Max(0.15f, totalTransitionDuration - fadeStartTime - 0.10f);
                float f = Mathf.Clamp01((_elapsed - fadeStartTime) / fadeDur);
                _screenFadeGroup.alpha = f * f * (3f - 2f * f);
            }

            if (_elapsed >= totalTransitionDuration)
            {
                _active = false;
                if (_cam != null)
                {
                    _cam.fieldOfView = _baseFov;
                    _cam.transform.localPosition = _camBaseLocalPos;
                }
                SceneManager.LoadScene(_targetScene);
            }
        }

        private static void SetShellState(Transform t, Material m, float uniformScale, float alpha)
        {
            SetShellState(t, m, Vector3.one * uniformScale, alpha);
        }

        private static void SetShellState(Transform t, Material m, Vector3 scale, float alpha)
        {
            if (t != null) t.localScale = scale;
            if (m == null) return;
            if (m.HasProperty(BaseColorId))
            {
                Color c = m.GetColor(BaseColorId);
                c.a = alpha;
                m.SetColor(BaseColorId, c);
            }
            if (m.HasProperty(ColorId))
            {
                Color c = m.GetColor(ColorId);
                c.a = alpha;
                m.SetColor(ColorId, c);
            }
        }

        private static Shader FindAdditiveParticleShader()
        {
            Shader s = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (s == null) s = Shader.Find("Universal Render Pipeline/Unlit");
            if (s == null) s = Shader.Find("Sprites/Default");
            return s;
        }

        private static Material CreateAdditiveMaterial(Shader shader, Color col)
        {
            var m = new Material(shader);
            col.a = 0f;
            if (m.HasProperty(BaseColorId)) m.SetColor(BaseColorId, col);
            if (m.HasProperty(ColorId)) m.SetColor(ColorId, col);
            if (m.HasProperty("_Surface")) m.SetFloat("_Surface", 1f);
            if (m.HasProperty("_Blend")) m.SetFloat("_Blend", 1f); // Additive
            if (m.HasProperty("_SrcBlend")) m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            if (m.HasProperty("_DstBlend")) m.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.One);
            if (m.HasProperty("_ZWrite")) m.SetFloat("_ZWrite", 0f);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.EnableKeyword("_BLENDMODE_ADD");
            m.renderQueue = 3100;
            return m;
        }

        private static Texture2D CreateRadialGlowTexture(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            float half = (size - 1) * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x - half) / half;
                    float dy = (y - half) / half;
                    float r = Mathf.Clamp01(Mathf.Sqrt(dx * dx + dy * dy));
                    float a = Mathf.Pow(1f - r, 2.2f);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }
            tex.Apply();
            return tex;
        }

        private static AudioClip SynthesizeSmoothExplosionClip()
        {
            const int sampleRate = 44100;
            const float duration = 2.0f;
            int totalSamples = Mathf.RoundToInt(sampleRate * duration);
            float[] data = new float[totalSamples];

            float phase1 = 0f;
            float phase2 = 0f;
            float phase3 = 0f;
            System.Random rng = new System.Random(101);

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / sampleRate;
                float val = 0f;

                if (t < 0.30f)
                {
                    // Charge riser
                    float u = t / 0.30f;
                    float f = Mathf.Lerp(72f, 220f, u * u);
                    phase1 += 2f * Mathf.PI * f / sampleRate;
                    phase2 += 2f * Mathf.PI * (f * 2.0f) / sampleRate;
                    val = (Mathf.Sin(phase1) * 0.35f + Mathf.Sin(phase2) * 0.18f) * u;
                }
                else
                {
                    // Smooth sub-bass bloom + airy shimmer chord (no harsh clipping)
                    float post = t - 0.30f;
                    float subEnv = Mathf.Exp(-post * 2.6f);
                    float subFreq = Mathf.Lerp(130f, 38f, Mathf.Clamp01(post / 0.55f));
                    phase1 += 2f * Mathf.PI * subFreq / sampleRate;

                    float chordEnv = Mathf.Clamp01(post / 0.08f) * Mathf.Exp(-post * 1.45f);
                    phase2 += 2f * Mathf.PI * 261.63f / sampleRate; // C4 shimmer
                    phase3 += 2f * Mathf.PI * 392.00f / sampleRate; // G4 harmonic

                    float noiseEnv = Mathf.Clamp01(post / 0.04f) * Mathf.Exp(-post * 3.8f);
                    float softNoise = ((float)rng.NextDouble() * 2f - 1f) * 0.16f * noiseEnv;

                    val = Mathf.Sin(phase1) * 0.55f * subEnv
                        + (Mathf.Sin(phase2) * 0.22f + Mathf.Sin(phase3) * 0.18f) * chordEnv
                        + softNoise;
                }

                data[i] = Mathf.Clamp(val * 0.72f, -0.92f, 0.92f);
            }

            var clip = AudioClip.Create("PortalSmoothExplosionSFX", totalSamples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
