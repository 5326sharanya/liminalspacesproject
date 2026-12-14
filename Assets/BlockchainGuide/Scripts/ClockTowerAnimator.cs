using UnityEngine;

namespace BlockchainGuide
{
    /// <summary>
    /// Animates the futuristic clock tower's hour, minute, and second hands continuously.
    /// </summary>
    public class ClockTowerAnimator : MonoBehaviour
    {
        [SerializeField] private Transform hourHand;
        [SerializeField] private Transform minuteHand;
        [SerializeField] private Transform secondHand;
        [SerializeField] private float secondSpeedDeg = 36f;

        public void Configure(Transform hour, Transform minute, Transform second)
        {
            hourHand = hour;
            minuteHand = minute;
            secondHand = second;
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            if (secondHand != null) secondHand.Rotate(Vector3.forward, -secondSpeedDeg * dt, Space.Self);
            if (minuteHand != null) minuteHand.Rotate(Vector3.forward, -(secondSpeedDeg / 12f) * dt, Space.Self);
            if (hourHand != null) hourHand.Rotate(Vector3.forward, -(secondSpeedDeg / 144f) * dt, Space.Self);
        }
    }
}
