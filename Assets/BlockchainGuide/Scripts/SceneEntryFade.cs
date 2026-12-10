using UnityEngine;
using UnityEngine.UI;

namespace BlockchainGuide
{
    /// <summary>
    /// Smoothly dissolves from a luminous portal entry flash down to clear gameplay
    /// when a world scene opens. Keeps overlay clear during Edit Mode preview.
    /// </summary>
    public class SceneEntryFade : MonoBehaviour
    {
        [SerializeField] private CanvasGroup fadeGroup;
        [SerializeField] private Image fadeImage;
        [SerializeField] private Color entryTint = new Color(0.82f, 0.96f, 1.0f, 1f);
        [SerializeField] private float fadeDuration = 0.95f;

        private float _elapsed;
        private bool _fading;

        public void Configure(CanvasGroup group, Image image, Color tint, float duration = 0.95f)
        {
            fadeGroup = group;
            fadeImage = image;
            entryTint = tint;
            fadeDuration = duration;
        }

        private void Awake()
        {
            if (fadeImage != null) fadeImage.color = entryTint;
            if (fadeGroup != null)
            {
                fadeGroup.alpha = 1f;
                fadeGroup.blocksRaycasts = false;
            }
            _fading = true;
            _elapsed = 0f;
        }

        private void Update()
        {
            if (!_fading || fadeGroup == null) return;
            _elapsed += Time.deltaTime;
            float u = Mathf.Clamp01(_elapsed / Mathf.Max(0.05f, fadeDuration));
            float smooth = u * u * (3f - 2f * u);
            fadeGroup.alpha = 1f - smooth;
            if (u >= 1f)
            {
                fadeGroup.alpha = 0f;
                _fading = false;
                gameObject.SetActive(false);
            }
        }
    }
}
