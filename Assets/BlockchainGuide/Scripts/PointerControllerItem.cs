using UnityEngine;

namespace BlockchainGuide
{
    /// <summary>
    /// Grabbable sci-fi pointer controller resting on the foreground table.
    /// Projects a glowing cyan aiming beam when held so the user can point at NODE/BLOCK/LEDGER and place them in the pit console.
    /// </summary>
    public class PointerControllerItem : MonoBehaviour
    {
        [SerializeField] private Transform muzzlePoint;
        [SerializeField] private LineRenderer beamLine;
        [SerializeField] private float maxBeamRange = 8f;
        [SerializeField] private GameObject grabHintLabel;

        private Vector3 _tablePos;
        private Quaternion _tableRot;
        private Transform _originalParent;
        private bool _isHeld;

        public bool IsHeld => _isHeld;
        public Transform MuzzlePoint => muzzlePoint != null ? muzzlePoint : transform;

        private void Awake()
        {
            _tablePos = transform.position;
            _tableRot = transform.rotation;
            _originalParent = transform.parent;

            if (beamLine != null)
            {
                beamLine.enabled = false;
                beamLine.useWorldSpace = true;
            }
        }

        private void Update()
        {
            if (!_isHeld)
            {
                // Subtle idle hover/shimmer on the table
                transform.position = _tablePos + new Vector3(0f, Mathf.Sin(Time.time * 2.2f) * 0.012f, 0f);
                return;
            }

            if (beamLine != null && beamLine.enabled)
            {
                Vector3 origin = MuzzlePoint.position;
                Vector3 dir = MuzzlePoint.forward;
                Vector3 end = origin + dir * maxBeamRange;

                if (Physics.SphereCast(origin, 0.14f, dir, out RaycastHit hit, maxBeamRange, ~0, QueryTriggerInteraction.Collide))
                    end = hit.point;

                beamLine.SetPosition(0, origin);
                beamLine.SetPosition(1, end);
            }
        }

        public void Grab(Transform handSocket)
        {
            _isHeld = true;
            if (grabHintLabel != null) grabHintLabel.SetActive(false);

            transform.SetParent(handSocket, false);
            transform.localPosition = new Vector3(0.01f, -0.02f, 0.06f);
            transform.localRotation = Quaternion.Euler(10f, 0f, 0f);

            if (beamLine != null) beamLine.enabled = true;
        }

        public void ReturnToTable()
        {
            _isHeld = false;
            if (grabHintLabel != null) grabHintLabel.SetActive(true);
            if (beamLine != null) beamLine.enabled = false;

            transform.SetParent(_originalParent, true);
            transform.position = _tablePos;
            transform.rotation = _tableRot;
        }
    }
}
