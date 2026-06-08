using UnityEngine;

namespace APBN
{
    public class SfxBus : MonoBehaviour
    {
        public static SfxBus Instance { get; private set; }
        [SerializeField] private AudioSource source;
        [SerializeField] private AudioClip click;
        [SerializeField] private AudioClip correct;
        [SerializeField] private AudioClip wrong;
        [SerializeField] private AudioClip complete;

        private void Awake()
        {
            Instance = this;
            if (source == null) source = gameObject.AddComponent<AudioSource>();
        }

        public void Click() => Play(click);
        public void Correct() => Play(correct);
        public void Wrong() => Play(wrong);
        public void Complete() => Play(complete);
        private void Play(AudioClip clip)
        {
            if (clip != null) source.PlayOneShot(clip);
        }
    }
}
