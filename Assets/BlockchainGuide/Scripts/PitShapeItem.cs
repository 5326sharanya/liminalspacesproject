using UnityEngine;

namespace BlockchainGuide
{
    public enum PitShapeKind
    {
        Node = 0,
        Block = 1,
        Ledger = 2
    }

    public enum PitShapeState
    {
        Cradle,
        Held,
        LockedInPit
    }

    /// <summary>
    /// Floating interactive 3D shape (NODE sphere, BLOCK cube, or LEDGER notebook) that the
    /// player can grab with the cyber hand and place into the grounded PitConsole.
    /// </summary>
    public class PitShapeItem : MonoBehaviour
    {
        [Header("Shape Identity")]
        [SerializeField] private PitShapeKind shapeKind = PitShapeKind.Node;
        [SerializeField] private string displayName = "NODE";
        [SerializeField] private Color themeColor = new Color(0.18f, 0.90f, 1.0f);

        [Header("References")]
        [SerializeField] private Transform cradleAnchor;
        [SerializeField] private Transform visualRoot;
        [SerializeField] private Renderer[] glowRenderers;
        [SerializeField] private Light itemLight;
        [SerializeField] private Collider interactionCollider;

        public PitShapeKind Kind => shapeKind;
        public string DisplayName => displayName;
        public Color ThemeColor => themeColor;
        public PitShapeState State { get; private set; } = PitShapeState.Cradle;

        private Transform _followTarget;
        private Material[] _mats;
        private bool _isHovered;
        private float _phase;
        private Vector3 _baseScale;

        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

        public void Configure(
            PitShapeKind kind,
            string label,
            Color color,
            Transform cradle,
            Transform visual,
            Renderer[] renderers,
            Light lightComp,
            Collider col)
        {
            shapeKind = kind;
            displayName = label;
            themeColor = color;
            cradleAnchor = cradle;
            visualRoot = visual;
            glowRenderers = renderers;
            itemLight = lightComp;
            interactionCollider = col;
        }

        private void Awake()
        {
            _baseScale = transform.localScale;
            _followTarget = cradleAnchor;
            _phase = (int)shapeKind * 1.9f;

            if (glowRenderers != null && glowRenderers.Length > 0)
            {
                _mats = new Material[glowRenderers.Length];
                for (int i = 0; i < glowRenderers.Length; i++)
                {
                    if (glowRenderers[i] != null && glowRenderers[i].sharedMaterial != null)
                    {
                        _mats[i] = new Material(glowRenderers[i].sharedMaterial);
                        glowRenderers[i].sharedMaterial = _mats[i];
                    }
                }
            }
        }

        private void OnDestroy()
        {
            if (_mats == null) return;
            foreach (var m in _mats)
                if (m != null) Destroy(m);
        }

        public void SetHovered(bool hovered)
        {
            _isHovered = hovered;
        }

        public void Grab(Transform handSocket)
        {
            if (State == PitShapeState.LockedInPit) return;
            State = PitShapeState.Held;
            _followTarget = handSocket;
            _isHovered = false;
            if (interactionCollider != null) interactionCollider.enabled = false;
        }

        public void PlaceInPit(Transform pitSlotAnchor)
        {
            State = PitShapeState.LockedInPit;
            _followTarget = pitSlotAnchor;
            _isHovered = false;
            if (interactionCollider != null) interactionCollider.enabled = false;
        }

        public void ReturnToCradle()
        {
            if (State == PitShapeState.LockedInPit) return;
            State = PitShapeState.Cradle;
            _followTarget = cradleAnchor;
            _isHovered = false;
            if (interactionCollider != null) interactionCollider.enabled = true;
        }

        private void Update()
        {
            if (_followTarget != null)
            {
                float bob = State == PitShapeState.Held ? 0f : Mathf.Sin(Time.time * 2.0f + _phase) * 0.045f;
                Vector3 targetPos = _followTarget.position + new Vector3(0f, bob, 0f);
                float rate = State == PitShapeState.Held ? 24f : 10f;
                transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * rate);
            }

            if (visualRoot != null)
            {
                float spin = State == PitShapeState.Held ? 45f : (_isHovered ? 62f : 22f);
                visualRoot.Rotate(Vector3.up, spin * Time.deltaTime, Space.Self);
            }

            float targetScale = State == PitShapeState.LockedInPit ? 0.82f : (_isHovered ? 1.12f : 1.0f);
            transform.localScale = Vector3.Lerp(transform.localScale, _baseScale * targetScale, Time.deltaTime * 10f);

            float emit = _isHovered ? 2.8f : (State == PitShapeState.LockedInPit ? 2.4f : 1.35f + 0.3f * Mathf.Sin(Time.time * 2.8f + _phase));
            if (_mats != null)
            {
                foreach (var m in _mats)
                {
                    if (m != null && m.HasProperty(EmissionColorId))
                        m.SetColor(EmissionColorId, themeColor * emit);
                }
            }
            if (itemLight != null)
            {
                itemLight.color = themeColor;
                itemLight.intensity = _isHovered ? 2.6f : 1.5f;
            }
        }
    }
}
