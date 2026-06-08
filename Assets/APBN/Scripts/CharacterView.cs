using UnityEngine;
using UnityEngine.UI;

namespace APBN
{
    public class CharacterView : MonoBehaviour
    {
        public string characterName;
        [SerializeField] private Image[] images;

        private void Awake()
        {
            if (images == null || images.Length == 0) images = GetComponentsInChildren<Image>(true);
        }

        public void SetActiveSpeaker(bool active)
        {
            var alpha = active ? 1f : 0.45f;
            var scale = active ? 1.08f : 1f;
            transform.localScale = Vector3.one * scale;
            foreach (var image in images)
            {
                var c = image.color;
                c.a = alpha;
                image.color = c;
            }
        }
    }
}
