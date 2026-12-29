using System.Collections.Generic;
using UnityEngine;

namespace Boreal
{
    /// <summary>
    /// Builds a level menu with pages from a LevelList. Put it on an object with a Grid Layout Group.
    /// </summary>
    [AddComponentMenu("Boreal/UI/Level Select")]
    public class LevelSelect : MonoBehaviour
    {
        public LevelList Levels;
        public LevelButton ButtonPrefab;
        [Tooltip("Parent of the buttons. Uses this object when empty.")]
        public Transform Container;
        [Min(1)] public int PerPage = 12;
        [Tooltip("Optional, for the loading screen.")]
        public SceneLoader Loader;
        public GameObject PreviousButton;
        public GameObject NextButton;

        public int Page { get; private set; }
        public int PageCount => Levels == null ? 0 : Mathf.CeilToInt(Levels.Count / (float)PerPage);

        readonly List<LevelButton> buttons = new List<LevelButton>();

        void OnEnable()
        {
            if (Levels == null || ButtonPrefab == null) return;
            // Open the page with the newest unlocked level.
            int newest = 0;
            for (int i = 0; i < Levels.Count; i++)
                if (LevelProgress.IsUnlocked(Levels, i)) newest = i;
            ShowPage(newest / PerPage);
        }

        public void NextPage() => ShowPage(Page + 1);
        public void PreviousPage() => ShowPage(Page - 1);

        public void ShowPage(int page)
        {
            Page = Mathf.Clamp(page, 0, Mathf.Max(0, PageCount - 1));
            Transform parent = Container != null ? Container : transform;
            while (buttons.Count < PerPage) buttons.Add(Instantiate(ButtonPrefab, parent));

            for (int i = 0; i < buttons.Count; i++)
            {
                int index = Page * PerPage + i;
                bool used = index < Levels.Count;
                buttons[i].gameObject.SetActive(used);
                if (used) buttons[i].Show(Levels, index, Play);
            }
            if (PreviousButton != null) PreviousButton.SetActive(Page > 0);
            if (NextButton != null) NextButton.SetActive(Page < PageCount - 1);
        }

        void Play(string scene)
        {
            if (Loader != null) Loader.LoadScene(scene);
            else SceneLoader.Load(scene);
        }
    }
}
