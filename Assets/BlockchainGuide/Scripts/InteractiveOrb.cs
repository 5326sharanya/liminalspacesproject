using UnityEngine;

namespace BlockchainGuide
{
    public enum OrbLocationState
    {
        Cradle,
        Held,
        Socketed
    }

    /// <summary>
    /// Interactive glowing portal orb that sits down near the console, can be picked up and dragged
    /// or carried by the player's 3D hand, and inserted into the central ConsoleOrbSocket.
    /// </summary>
    public class InteractiveOrb : MonoBehaviour
    {
        [Header("Identity")]
        [SerializeField] private string orbTitle = "Unit 1 Orb";
        [SerializeField] private string linkedWorldTitle = "UNIT 1: INTRO TO BLOCKCHAIN";
        [SerializeField] private Color orbColor = new Color(0.18f, 0.88f, 1.0f);
        [SerializeField] private int[] linkedPortalIndices = new[] { 1, 2 };

        [Header("World Destination")]
        [SerializeField] private string targetSceneName = string.Empty;
        [SerializeField] private bool triggerExplosionTransition;

        [Header("References")]
        [SerializeField] private Transform cradleAnchor;
        [SerializeField] private Transform innerCore;
        [SerializeField] private Renderer shellRenderer;
        [SerializeField] private Renderer coreRenderer;
        [SerializeField] private Light orbLight;
        [SerializeField] private Collider interactionCollider;

        public string OrbTitle => orbTitle;
        public string LinkedWorldTitle => linkedWorldTitle;
        public Color OrbColor => orbColor;
        public int[] LinkedPortalIndices => linkedPortalIndices;
        public string TargetSceneName => targetSceneName;
        public bool TriggerExplosionTransition => triggerExplosionTransition;
        public OrbLocationState State { get; private set; } = OrbLocationState.Cradle;

        public void SetDestination(string sceneName, bool explodeOnInsert)
        {
            targetSceneName = sceneName;
            triggerExplosionTransition = explodeOnInsert;
        }

        private Transform _followTarget;
        private Material _shellMat;
        private Material _coreMat;
        private bool _isHovered;
        private float _hoverWeight;
        private float _spinPhase;

        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

        public void Configure(
            string title,
            string worldLabel,
            Color color,
            int[] portalIndices,
            Transform cradle,
            Transform core,
            Renderer shellRend,
            Renderer coreRend,
            Light lightComp,
            Collider col)
        {
            orbTitle = title;
            linkedWorldTitle = worldLabel;
            orbColor = color;
            linkedPortalIndices = portalIndices;
            cradleAnchor = cradle;
            innerCore = core;
            shellRenderer = shellRend;
            coreRenderer = coreRend;
            orbLight = lightComp;
            interactionCollider = col;
        }

        private void Start()
        {
            if (shellRenderer != null) _shellMat = shellRenderer.material;
            if (coreRenderer != null) _coreMat = coreRenderer.material;
            _followTarget = cradleAnchor;
            _spinPhase = Random.Range(0f, 10f);
        }

        public void SetHovered(bool hovered)
        {
            _isHovered = hovered;
        }

        public void Grab(Transform handSocket)
        {
            State = OrbLocationState.Held;
            _followTarget = handSocket;
            _isHovered = false;
            if (interactionCollider != null) interactionCollider.enabled = false;
        }

        public void PlaceInSocket(Transform socketPoint)
        {
            State = OrbLocationState.Socketed;
            _followTarget = socketPoint;
            _isHovered = false;
            if (interactionCollider != null) interactionCollider.enabled = true;
        }

        public void ReturnToCradle()
        {
            State = OrbLocationState.Cradle;
            _followTarget = cradleAnchor;
            _isHovered = false;
            if (interactionCollider != null) interactionCollider.enabled = true;
        }

        private void Update()
        {
            if (_followTarget != null)
            {
                float hoverY = State == OrbLocationState.Held
                    ? 0f
                    : Mathf.Sin(Time.time * 2.1f + _spinPhase) * 0.020f;
                Vector3 targetPos = _followTarget.position + new Vector3(0f, hoverY, 0f);
                float lerpRate = State == OrbLocationState.Held ? 24f : 12f;
                transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * lerpRate);
            }

            if (innerCore != null)
            {
                float speed = State == OrbLocationState.Socketed ? 95f : (_isHovered ? 70f : 32f);
                innerCore.Rotate(new Vector3(0.4f, 1f, 0.25f), speed * Time.deltaTime, Space.Self);
            }

            _hoverWeight = Mathf.Lerp(_hoverWeight, _isHovered ? 1f : 0f, Time.deltaTime * 12f);
            float targetScale = State == OrbLocationState.Held
                ? 0.72f
                : (State == OrbLocationState.Socketed ? 1.15f + _hoverWeight * 0.08f : 1f + _hoverWeight * 0.16f);
            float curScale = Mathf.Lerp(transform.localScale.x, targetScale, Time.deltaTime * 14f);
            transform.localScale = new Vector3(curScale, curScale, curScale);

            float emissionBoost = State == OrbLocationState.Socketed
                ? 3.2f
                : Mathf.Lerp(1.6f, 3.0f, _hoverWeight);
            if (_coreMat != null)
                _coreMat.SetColor(EmissionColorId, orbColor * emissionBoost);
            if (_shellMat != null)
                _shellMat.SetColor(EmissionColorId, orbColor * (0.48f * emissionBoost));
            if (orbLight != null)
                orbLight.intensity = Mathf.Lerp(0.8f, 1.8f, State == OrbLocationState.Socketed ? 1f : _hoverWeight);
        }
    }
}
