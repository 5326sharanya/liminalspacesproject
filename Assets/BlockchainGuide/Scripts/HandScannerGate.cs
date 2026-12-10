using UnityEngine;
using UnityEngine.UI;

namespace BlockchainGuide
{
    /// <summary>
    /// Biometric palm-scanner controller for the Sci-Fi twin blast doors.
    /// Slides left and right door panels apart as soon as the player shows their hand to the gate/scanner
    /// (via FirstHandPlayerController or any collider tagged/named as a Hand).
    /// </summary>
    public class HandScannerGate : MonoBehaviour
    {
        [Header("Door Panels")]
        [SerializeField] private Transform leftDoor;
        [SerializeField] private Transform rightDoor;
        [SerializeField] private Vector3 leftSlideOffset = new Vector3(0.58f, 0f, 0f);
        [SerializeField] private Vector3 rightSlideOffset = new Vector3(-0.58f, 0f, 0f);
        [SerializeField] private float slideSpeed = 2.2f;
        [SerializeField] private float autoCloseDelay = 5.0f;

        [Header("Hand Detection")]
        [SerializeField] private FirstHandPlayerController playerHand;
        [SerializeField] private Transform sensorCenter;
        [SerializeField] private float activationDistance = 3.8f;
        [SerializeField] [Range(0f, 1f)] private float minFacingDot = 0.40f;

        [Header("Visual Feedback & HUD")]
        [SerializeField] private Renderer[] scannerPads;
        [SerializeField] private Light[] scannerLights;
        [SerializeField] private Text promptLabel;

        private Vector3 _leftClosedLocalPos;
        private Vector3 _rightClosedLocalPos;
        private Material[] _padMaterials;
        private float _openFraction;
        private float _keepOpenTimer;
        private bool _externalHandDetected;

        private static readonly Color IdleColor = new Color(0.10f, 0.78f, 1.0f);
        private static readonly Color GrantedColor = new Color(0.10f, 1.0f, 0.48f);
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

        private void Start()
        {
            if (leftDoor != null) _leftClosedLocalPos = leftDoor.localPosition;
            if (rightDoor != null) _rightClosedLocalPos = rightDoor.localPosition;
            if (sensorCenter == null) sensorCenter = transform;

            if (playerHand == null)
                playerHand = FindFirstObjectByType<FirstHandPlayerController>();

            if (scannerPads != null && scannerPads.Length > 0)
            {
                _padMaterials = new Material[scannerPads.Length];
                for (int i = 0; i < scannerPads.Length; i++)
                {
                    if (scannerPads[i] != null)
                        _padMaterials[i] = scannerPads[i].material;
                }
            }

            ApplyFeedback(0f, false, false);
        }

        private void Update()
        {
            Vector3 centerPos = sensorCenter != null ? sensorCenter.position : transform.position;
            bool nearAndFacing = IsPlayerNearAndFacing(centerPos);
            bool showingHand = (playerHand != null && playerHand.IsShowingHand && nearAndFacing) || _externalHandDetected;
            _externalHandDetected = false;

            if (showingHand)
            {
                _keepOpenTimer = autoCloseDelay;
            }
            else if (_keepOpenTimer > 0f)
            {
                // Keep gate open if player is actively walking through threshold
                if (IsPlayerInsideThreshold(centerPos))
                    _keepOpenTimer = Mathf.Max(_keepOpenTimer, 1.5f);
                else
                    _keepOpenTimer -= Time.deltaTime;
            }

            bool shouldBeOpen = _keepOpenTimer > 0f;
            float target = shouldBeOpen ? 1f : 0f;
            _openFraction = Mathf.MoveTowards(_openFraction, target, slideSpeed * Time.deltaTime);
            float eased = Mathf.SmoothStep(0f, 1f, _openFraction);

            if (leftDoor != null)
                leftDoor.localPosition = _leftClosedLocalPos + leftSlideOffset * eased;
            if (rightDoor != null)
                rightDoor.localPosition = _rightClosedLocalPos + rightSlideOffset * eased;

            ApplyFeedback(eased, shouldBeOpen, nearAndFacing);
        }

        private bool IsPlayerNearAndFacing(Vector3 centerPos)
        {
            if (playerHand == null) return false;
            Transform cam = playerHand.ViewCameraTransform;
            Vector3 playerPos = playerHand.transform.position;
            Vector2 planarDiff = new Vector2(centerPos.x - playerPos.x, centerPos.z - playerPos.z);
            if (planarDiff.magnitude > activationDistance) return false;

            Vector3 toGate = (centerPos - cam.position).normalized;
            return Vector3.Dot(cam.forward, toGate) >= minFacingDot;
        }

        private bool IsPlayerInsideThreshold(Vector3 centerPos)
        {
            if (playerHand == null) return false;
            Vector3 p = playerHand.transform.position;
            return Mathf.Abs(p.z - centerPos.z) < 1.35f && Mathf.Abs(p.x - centerPos.x) < 1.1f;
        }

        private void ApplyFeedback(float openProgress, bool accessGranted, bool nearAndFacing)
        {
            Color statusColor = Color.Lerp(IdleColor, GrantedColor, accessGranted ? 1f : openProgress);
            float emissionBoost = accessGranted ? 2.8f : 1.5f;

            if (_padMaterials != null)
            {
                for (int i = 0; i < _padMaterials.Length; i++)
                {
                    var m = _padMaterials[i];
                    if (m == null) continue;
                    m.SetColor(BaseColorId, statusColor);
                    m.SetColor(EmissionColorId, statusColor * emissionBoost);
                }
            }

            if (scannerLights != null)
            {
                for (int i = 0; i < scannerLights.Length; i++)
                {
                    if (scannerLights[i] == null) continue;
                    scannerLights[i].color = statusColor;
                    scannerLights[i].intensity = accessGranted ? 1.4f : 0.7f;
                }
            }

            if (promptLabel != null)
            {
                if (accessGranted && openProgress < 0.99f)
                {
                    promptLabel.text = "HAND VERIFIED  —  SLIDING GATE OPEN";
                    promptLabel.color = GrantedColor;
                }
                else if (accessGranted)
                {
                    promptLabel.text = "ACCESS GRANTED  —  WALK THROUGH";
                    promptLabel.color = GrantedColor;
                }
                else if (nearAndFacing)
                {
                    promptLabel.text = "[Left-Click / E]  Show Hand to Open Gate";
                    promptLabel.color = Color.white;
                }
                else
                {
                    promptLabel.text = string.Empty;
                }
            }
        }

        private void OnTriggerStay(Collider other)
        {
            if (other == null) return;
            if (string.Equals(other.tag, "Hand", System.StringComparison.OrdinalIgnoreCase) || other.name.IndexOf("Hand", System.StringComparison.OrdinalIgnoreCase) >= 0)
            {
                _externalHandDetected = true;
            }
        }
    }
}
