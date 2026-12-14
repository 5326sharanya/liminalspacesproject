using System.Collections.Generic;
using UnityEngine;

namespace BlockchainGuide
{
    /// <summary>
    /// Animates large aeroplanes and flapping bird flocks across the open sky.
    /// </summary>
    public class SkyTrafficController : MonoBehaviour
    {
        [System.Serializable]
        public class PlaneEntry
        {
            public Transform root;
            public float speed = 3.2f;
            public float halfSpanX = 34f;
            public float baseY = 16f;
            public float baseZ = 24f;
            public int direction = 1; // +1 = L->R, -1 = R->L
            public float bobOffset;
        }

        [System.Serializable]
        public class BirdEntry
        {
            public Transform root;
            public Transform leftWing;
            public Transform rightWing;
            public float speed = 2.4f;
            public float halfSpanX = 24f;
            public float flapSpeed = 7.5f;
            public float flapAngle = 32f;
            public float phase;
            public int direction = 1;
        }

        [SerializeField] private List<PlaneEntry> planes = new List<PlaneEntry>();
        [SerializeField] private List<BirdEntry> birds = new List<BirdEntry>();

        private void Update()
        {
            float t = Time.time;

            for (int i = 0; i < planes.Count; i++)
            {
                var p = planes[i];
                if (p == null || p.root == null) continue;

                Vector3 pos = p.root.position;
                pos.x += p.direction * p.speed * Time.deltaTime;
                if (p.direction > 0 && pos.x > p.halfSpanX) pos.x = -p.halfSpanX;
                else if (p.direction < 0 && pos.x < -p.halfSpanX) pos.x = p.halfSpanX;

                pos.y = p.baseY + Mathf.Sin(t * 0.45f + p.bobOffset) * 0.35f;
                p.root.position = pos;
                p.root.localRotation = Quaternion.Euler(
                    Mathf.Sin(t * 0.45f + p.bobOffset) * 1.5f,
                    p.direction > 0 ? 90f : -90f,
                    Mathf.Sin(t * 0.35f + p.bobOffset) * 3.5f);
            }

            for (int i = 0; i < birds.Count; i++)
            {
                var b = birds[i];
                if (b == null || b.root == null) continue;

                Vector3 pos = b.root.position;
                pos.x += b.direction * b.speed * Time.deltaTime;
                pos.y += Mathf.Sin(t * 1.6f + b.phase) * 0.25f * Time.deltaTime;
                if (b.direction > 0 && pos.x > b.halfSpanX) pos.x = -b.halfSpanX;
                else if (b.direction < 0 && pos.x < -b.halfSpanX) pos.x = b.halfSpanX;
                b.root.position = pos;

                float flap = Mathf.Sin(t * b.flapSpeed + b.phase) * b.flapAngle;
                if (b.leftWing != null) b.leftWing.localRotation = Quaternion.Euler(0f, 0f, flap);
                if (b.rightWing != null) b.rightWing.localRotation = Quaternion.Euler(0f, 0f, -flap);
            }
        }
    }
}
