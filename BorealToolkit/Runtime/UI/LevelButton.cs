using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Boreal
{
    /// <summary>One button in LevelSelect. Every field except the Button is optional.</summary>
    [AddComponentMenu("Boreal/UI/Level Button")]
    [RequireComponent(typeof(Button))]
    public class LevelButton : MonoBehaviour
    {
        public TMP_Text NumberText;
        public TMP_Text TitleText;
        public TMP_Text BestTimeText;
        public Image Picture;
        public GameObject LockIcon;
        [Tooltip("Three star objects, switched on as they are earned.")]
        public GameObject[] Stars;

        public void Show(LevelList list, int index, Action<string> play)
        {
            LevelList.Level level = list.Levels[index];
            LevelProgress.Record record = LevelProgress.Find(level.Scene);
            bool unlocked = LevelProgress.IsUnlocked(list, index);

            if (NumberText != null) NumberText.text = (index + 1).ToString();
            if (TitleText != null) TitleText.text = level.Title;
            if (BestTimeText != null) BestTimeText.text = record != null ? BorealExtensions.FormatTime(record.BestTime) : "";
            if (Picture != null && level.Picture != null) Picture.sprite = level.Picture;
            if (LockIcon != null) LockIcon.SetActive(!unlocked);
            if (Stars != null)
                for (int i = 0; i < Stars.Length; i++)
                    if (Stars[i] != null) Stars[i].SetActive(record != null && i < record.Stars);

            Button button = GetComponent<Button>();
            button.interactable = unlocked;
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => play(level.Scene));
        }
    }
}
