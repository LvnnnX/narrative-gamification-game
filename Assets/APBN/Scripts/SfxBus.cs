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

        private const string MuteKey = "apbn_sfx_muted";
        private const string VolumeKey = "apbn_sfx_volume";

        private bool muted;
        private float volume = 1f;

        public bool Muted => muted;
        public float Volume => volume;

        private void Awake()
        {
            Instance = this;
            if (source == null) source = gameObject.AddComponent<AudioSource>();
            muted = PlayerPrefs.GetInt(MuteKey, 0) == 1;
            volume = PlayerPrefs.GetFloat(VolumeKey, 1f);
            ApplyToSource();
        }

        public void Click() => Play(click);
        public void Correct() => Play(correct);
        public void Wrong() => Play(wrong);
        public void Complete() => Play(complete);

        public void SetMuted(bool value)
        {
            muted = value;
            PlayerPrefs.SetInt(MuteKey, value ? 1 : 0);
            PlayerPrefs.Save();
            ApplyToSource();
        }

        public void ToggleMuted() => SetMuted(!muted);

        public void SetVolume(float value)
        {
            volume = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(VolumeKey, volume);
            PlayerPrefs.Save();
            ApplyToSource();
        }

        private void ApplyToSource()
        {
            if (source == null) return;
            source.mute = muted;
            source.volume = volume;
        }

        private void Play(AudioClip clip)
        {
            if (muted || clip == null || source == null) return;
            source.PlayOneShot(clip, volume);
        }
    }
}
