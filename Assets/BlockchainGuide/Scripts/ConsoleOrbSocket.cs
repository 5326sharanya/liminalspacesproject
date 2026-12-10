using UnityEngine;
using UnityEngine.UI;

namespace BlockchainGuide
{
    /// <summary>
    /// Central workstation console receptacle where the player places either orb to energize conduits,
    /// update the holographic display, and highlight the matching miniature world circles in the hall.
    /// </summary>
    public class ConsoleOrbSocket : MonoBehaviour
    {
        [Header("Socket References")]
        [SerializeField] private Transform socketPoint;
        [SerializeField] private Renderer socketRingRenderer;
        [SerializeField] private Renderer energyTubeRenderer;
        [SerializeField] private Light socketLight;
        [SerializeField] private Collider socketCollider;

        [Header("Linked Hall Portals & Holo UI")]
        [SerializeField] private WorldPortalRing[] portalRings;
        [SerializeField] private Text holoHeaderText;
        [SerializeField] private Text holoStatusText;
        [SerializeField] private Text holoWorldText;

        public InteractiveOrb PlacedOrb { get; private set; }
        public bool IsTransitioning { get; private set; }
        public Transform SocketPoint => socketPoint != null ? socketPoint : transform;

        private Material _ringMat;
        private Material _tubeMat;
        private bool _isHovered;
        private bool _playerHoldingOrb;

        private static readonly Color IdleRingColor = new Color(0.20f, 0.80f, 1.0f);
        private static readonly Color ReadyDropColor = new Color(0.28f, 1.0f, 0.68f);
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

        public void Configure(
            Transform socketAnchor,
            Renderer ringRend,
            Renderer tubeRend,
            Light lightComp,
            Collider col,
            WorldPortalRing[] portals,
            Text headerTxt,
            Text statusTxt,
            Text worldTxt)
        {
            socketPoint = socketAnchor;
            socketRingRenderer = ringRend;
            energyTubeRenderer = tubeRend;
            socketLight = lightComp;
            socketCollider = col;
            portalRings = portals;
            holoHeaderText = headerTxt;
            holoStatusText = statusTxt;
            holoWorldText = worldTxt;
        }

        private void Start()
        {
            if (socketRingRenderer != null) _ringMat = socketRingRenderer.material;
            if (energyTubeRenderer != null) _tubeMat = energyTubeRenderer.material;
            RefreshState(null);
        }

        public void SetHovered(bool hovered)
        {
            _isHovered = hovered;
        }

        public InteractiveOrb PlaceOrb(InteractiveOrb newOrb)
        {
            if (IsTransitioning) return PlacedOrb;

            InteractiveOrb previous = PlacedOrb;
            if (previous != null && previous != newOrb)
            {
                previous.ReturnToCradle();
            }

            PlacedOrb = newOrb;
            _playerHoldingOrb = false;
            if (PlacedOrb != null)
            {
                PlacedOrb.PlaceInSocket(SocketPoint);
            }

            RefreshState(null);

            if (Application.isPlaying && PlacedOrb != null && PlacedOrb.TriggerExplosionTransition && !string.IsNullOrEmpty(PlacedOrb.TargetSceneName))
            {
                IsTransitioning = true;
                if (holoHeaderText != null) holoHeaderText.text = "PORTAL IGNITION  //  WARP ENGAGED";
                if (holoStatusText != null) holoStatusText.text = PlacedOrb.OrbTitle.ToUpperInvariant() + " ACTIVATED";
                if (holoWorldText != null) holoWorldText.text = "ENTERING: " + PlacedOrb.LinkedWorldTitle;
                OrbPortalTransitionFX.TriggerTransition(SocketPoint.position, PlacedOrb.OrbColor, PlacedOrb.TargetSceneName);
            }

            return previous;
        }

        public void ClearOrb(InteractiveOrb heldPreview = null)
        {
            PlacedOrb = null;
            _playerHoldingOrb = heldPreview != null;
            RefreshState(heldPreview);
        }

        public void NotifyHoldingOrb(InteractiveOrb heldOrb)
        {
            _playerHoldingOrb = heldOrb != null;
            if (PlacedOrb == null)
            {
                RefreshState(heldOrb);
            }
        }

        private void Update()
        {
            Color targetCol = PlacedOrb != null
                ? PlacedOrb.OrbColor
                : (_isHovered && _playerHoldingOrb ? ReadyDropColor : IdleRingColor);
            float pulse = 0.85f + 0.15f * Mathf.Sin(Time.time * 3.5f);
            float hoverBoost = _isHovered ? 1.75f : (_playerHoldingOrb ? 1.35f : 1.0f);

            if (_ringMat != null)
            {
                _ringMat.SetColor(BaseColorId, targetCol);
                _ringMat.SetColor(EmissionColorId, targetCol * (1.9f * pulse * hoverBoost));
            }

            if (socketRingRenderer != null)
            {
                float ringScale = _isHovered && _playerHoldingOrb ? 0.34f : (_playerHoldingOrb ? 0.31f : 0.28f);
                Vector3 cur = socketRingRenderer.transform.localScale;
                float s = Mathf.Lerp(cur.x, ringScale, Time.deltaTime * 10f);
                socketRingRenderer.transform.localScale = new Vector3(s, cur.y, s);
            }

            if (_tubeMat != null)
            {
                float tubeGlow = PlacedOrb != null ? 2.8f : (_playerHoldingOrb ? 1.8f : 1.35f);
                _tubeMat.SetColor(EmissionColorId, targetCol * (tubeGlow * pulse));
            }

            if (socketLight != null)
            {
                socketLight.color = targetCol;
                socketLight.intensity = (PlacedOrb != null ? 1.9f : 1.0f) * hoverBoost;
            }
        }

        private void RefreshState(InteractiveOrb heldOrb)
        {
            if (portalRings != null)
            {
                for (int i = 0; i < portalRings.Length; i++)
                {
                    if (portalRings[i] == null) continue;
                    bool active = false;
                    if (PlacedOrb != null && PlacedOrb.LinkedPortalIndices != null)
                    {
                        foreach (int idx in PlacedOrb.LinkedPortalIndices)
                        {
                            if (idx == i) { active = true; break; }
                        }
                    }
                    portalRings[i].SetEnergized(active);
                }
            }

            if (PlacedOrb != null)
            {
                if (holoHeaderText != null) holoHeaderText.text = "ORB LINKED  //  1 / 2 ACTIVE";
                if (holoStatusText != null) holoStatusText.text = PlacedOrb.OrbTitle.ToUpperInvariant() + " INSERTED";
                if (holoWorldText != null) holoWorldText.text = "CONNECTED TO: " + PlacedOrb.LinkedWorldTitle + "\nClick / E on orb to pick up or swap";
            }
            else if (heldOrb != null)
            {
                if (holoHeaderText != null) holoHeaderText.text = "HOLDING: " + heldOrb.OrbTitle.ToUpperInvariant();
                if (holoStatusText != null) holoStatusText.text = "DROP OR CLICK ON CONSOLE SOCKET";
                if (holoWorldText != null) holoWorldText.text = "Move over the glowing central pedestal and Release / Click / E to insert";
            }
            else
            {
                if (holoHeaderText != null) holoHeaderText.text = "PLACE THE ORB";
                if (holoStatusText != null) holoStatusText.text = "0 / 2 PORTAL ORBS PLACED";
                if (holoWorldText != null) holoWorldText.text = "Put Orb 1 (Left) into the console to launch Unit 1: Intro to Blockchain";
            }
        }
    }
}
