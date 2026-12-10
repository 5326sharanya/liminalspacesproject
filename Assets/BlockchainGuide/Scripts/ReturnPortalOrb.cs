using UnityEngine;

namespace BlockchainGuide
{
    /// <summary>
    /// Interactive return portal orb inside sub-worlds that smoothly warps the player back to the main hub.
    /// </summary>
    public class ReturnPortalOrb : MonoBehaviour
    {
        [SerializeField] private string destinationScene = "Assets/Scenes/SampleScene.unity";
        [SerializeField] private string promptTitle = "Return to Main Hub";
        [SerializeField] private Color portalColor = new Color(1.0f, 0.62f, 0.22f);
        [SerializeField] private Renderer orbRenderer;
        [SerializeField] private Transform visualRoot;

        public string PromptTitle => promptTitle;

        private Material _mat;
        private bool _hovered;
        private bool _activated;
        private Vector3 _basePos;

        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

        public void Configure(string scenePath, string label, Color color, Renderer rend, Transform visual)
        {
            destinationScene = scenePath;
            promptTitle = label;
            portalColor = color;
            orbRenderer = rend;
            visualRoot = visual;
        }

        private void Start()
        {
            _basePos = transform.localPosition;
            if (orbRenderer != null && orbRenderer.sharedMaterial != null)
            {
                _mat = new Material(orbRenderer.sharedMaterial);
                orbRenderer.sharedMaterial = _mat;
            }
        }

        public void SetHovered(bool hovered)
        {
            _hovered = hovered;
        }

        public void ActivateReturn()
        {
            if (_activated || !Application.isPlaying) return;
            _activated = true;
            OrbPortalTransitionFX.TriggerTransition(transform.position, portalColor, destinationScene);
        }

        private void Update()
        {
            float hoverY = Mathf.Sin(Time.time * 2.2f) * 0.045f;
            transform.localPosition = _basePos + new Vector3(0f, hoverY, 0f);
            if (visualRoot != null)
                visualRoot.Rotate(Vector3.up, (_hovered ? 95f : 32f) * Time.deltaTime, Space.Self);

            if (_mat != null)
            {
                float boost = _hovered ? 3.2f : 1.7f + 0.35f * Mathf.Sin(Time.time * 3.0f);
                _mat.SetColor(EmissionColorId, portalColor * boost);
            }
        }
    }
}
