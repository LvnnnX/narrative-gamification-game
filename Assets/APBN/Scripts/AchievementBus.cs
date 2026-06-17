using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace APBN
{
    public class AchievementBus : MonoBehaviour
    {
        public static AchievementBus Instance { get; private set; }

        [SerializeField] private GameObject popupRoot;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text bodyText;

        private Coroutine popupRoutine;
        private const string Prefix = "apbn_achievement_";

        private void Awake()
        {
            Instance = this;
            if (popupRoot != null) popupRoot.SetActive(false);
        }

        public static readonly string[,] Known =
        {
            { "first_step", "Langkah Pertama", "Selesaikan Chapter 1." },
            { "rahayu_story", "Rahayu", "Selesaikan seluruh cerita Agus." }
        };

        public static bool IsUnlocked(string id)
        {
            return PlayerPrefs.GetInt(Prefix + id, 0) == 1;
        }

        public static void ResetAll()
        {
            for (int i = 0; i < Known.GetLength(0); i++)
                PlayerPrefs.DeleteKey(Prefix + Known[i, 0]);
            PlayerPrefs.Save();
        }

        /// <summary>
        /// Static convenience wrapper. Safe to call before the AchievementBus
        /// scene object exists — the unlock is persisted to PlayerPrefs and
        /// the popup is silently skipped when there's no Instance.
        /// </summary>
        public static void Unlock(string id, string title, string body)
        {
            if (string.IsNullOrEmpty(id) || IsUnlocked(id)) return;
            PlayerPrefs.SetInt(Prefix + id, 1);
            PlayerPrefs.Save();
            Instance?.Show(title, body);
        }

        // Kept as instance method for callers that already hold an
        // AchievementBus reference (no behaviour change).
        public void UnlockInstance(string id, string title, string body)
            => Unlock(id, title, body);

        private void Show(string title, string body)
        {
            if (popupRoot == null || titleText == null || bodyText == null) return;
            if (popupRoutine != null) StopCoroutine(popupRoutine);
            popupRoutine = StartCoroutine(PopupRoutine(title, body));
        }

        private IEnumerator PopupRoutine(string title, string body)
        {
            titleText.text = title;
            bodyText.text = body;
            popupRoot.SetActive(true);
            SfxBus.Instance?.Complete();
            yield return new WaitForSeconds(2.4f);
            popupRoot.SetActive(false);
            popupRoutine = null;
        }
    }
}
