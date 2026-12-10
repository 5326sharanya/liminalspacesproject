using UnityEngine;

namespace BlockchainGuide
{
    /// <summary>
    /// Smoothly rotates miniature 3D world dioramas rendered inside the hall's circular portals.
    /// </summary>
    public class MiniWorldSpinner : MonoBehaviour
    {
        [SerializeField] private Vector3 spinAxis = Vector3.up;
        [SerializeField] private float spinSpeed = 16f;
        [SerializeField] private float bobAmplitude = 0f;
        [SerializeField] private float bobSpeed = 1.4f;

        private Vector3 _baseLocalPos;

        private void Start()
        {
            _baseLocalPos = transform.localPosition;
        }

        private void Update()
        {
            transform.Rotate(spinAxis, spinSpeed * Time.deltaTime, Space.Self);
            if (bobAmplitude > 0.0001f)
            {
                float y = Mathf.Sin(Time.time * bobSpeed) * bobAmplitude;
                transform.localPosition = _baseLocalPos + new Vector3(0f, y, 0f);
            }
        }
    }
}
