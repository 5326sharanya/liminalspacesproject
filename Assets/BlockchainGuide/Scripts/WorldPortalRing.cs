using UnityEngine;

namespace BlockchainGuide
{
    /// <summary>
    /// Controls visual activation state on a circular world portal ring and its energy conduit lines.
    /// </summary>
    public class WorldPortalRing : MonoBehaviour
    {
        [SerializeField] private Renderer ringRimRenderer;
        [SerializeField] private Renderer conduitRenderer;
        [SerializeField] private Renderer[] rimRenderers;
        [SerializeField] private Renderer[] conduitRenderers;
        [SerializeField] private Color baseColor = new Color(0.16f, 0.85f, 1.0f);
        [SerializeField] private Color activeColor = new Color(0.35f, 1.0f, 0.92f);
        [SerializeField] private float hoverBob = 0f;
        [SerializeField] private float hoverSpeed = 1.2f;
        [SerializeField] private float phaseOffset = 0f;

        private Vector3 _baseLocalPos;
        private Material _rimMat;
        private Material _conduitMat;
        private float _activeWeight;
        private bool _isActive;

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

        public void Configure(Renderer rim, Renderer conduit, Color idleCol, Color energizedCol, float phase)
        {
            ringRimRenderer = rim;
            conduitRenderer = conduit;
            rimRenderers = rim != null ? new[] { rim } : new Renderer[0];
            conduitRenderers = conduit != null ? new[] { conduit } : new Renderer[0];
            baseColor = idleCol;
            activeColor = energizedCol;
            phaseOffset = phase;
        }

        public void ConfigureAll(Renderer[] rims, Renderer[] conduits, Color idleCol, Color energizedCol, float phase, float bob = 0f)
        {
            rimRenderers = rims;
            conduitRenderers = conduits;
            ringRimRenderer = rims != null && rims.Length > 0 ? rims[0] : null;
            conduitRenderer = conduits != null && conduits.Length > 0 ? conduits[0] : null;
            baseColor = idleCol;
            activeColor = energizedCol;
            phaseOffset = phase;
            hoverBob = bob;
        }

        private void Start()
        {
            _baseLocalPos = transform.localPosition;
            if (ringRimRenderer != null && ringRimRenderer.sharedMaterial != null)
            {
                _rimMat = new Material(ringRimRenderer.sharedMaterial);
                if (rimRenderers != null)
                    foreach (var r in rimRenderers) if (r != null) r.sharedMaterial = _rimMat;
                ringRimRenderer.sharedMaterial = _rimMat;
            }
            if (conduitRenderer != null && conduitRenderer.sharedMaterial != null)
            {
                _conduitMat = new Material(conduitRenderer.sharedMaterial);
                if (conduitRenderers != null)
                    foreach (var c in conduitRenderers) if (c != null) c.sharedMaterial = _conduitMat;
                conduitRenderer.sharedMaterial = _conduitMat;
            }
            ApplyVisuals(0f);
        }

        public void SetEnergized(bool energized)
        {
            _isActive = energized;
        }

        private void Update()
        {
            if (hoverBob > 0.0001f)
            {
                float bob = Mathf.Sin(Time.time * hoverSpeed + phaseOffset) * hoverBob;
                transform.localPosition = _baseLocalPos + new Vector3(0f, bob, 0f);
            }

            float target = _isActive ? 1f : 0f;
            _activeWeight = Mathf.Lerp(_activeWeight, target, Time.deltaTime * 4.5f);
            ApplyVisuals(_activeWeight);
        }

        private void ApplyVisuals(float w)
        {
            float pulse = 1f + Mathf.Sin(Time.time * 2.6f + phaseOffset) * 0.14f * w;
            Color rimCol = Color.Lerp(baseColor, activeColor, w);
            float rimEmit = Mathf.Lerp(1.25f, 3.4f, w) * pulse;
            if (_rimMat != null)
            {
                _rimMat.SetColor(BaseColorId, rimCol);
                _rimMat.SetColor(EmissionColorId, rimCol * rimEmit);
            }

            if (_conduitMat != null)
            {
                Color cCol = Color.Lerp(baseColor * 0.48f, activeColor, w);
                float cEmit = Mathf.Lerp(0.65f, 2.9f, w) * pulse;
                _conduitMat.SetColor(BaseColorId, cCol);
                _conduitMat.SetColor(EmissionColorId, cCol * cEmit);
            }
        }
    }
}
