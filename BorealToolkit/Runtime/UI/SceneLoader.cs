using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Boreal
{
    /// <summary>
    /// Changes scenes from buttons or code, with an optional loading screen.
    /// From code: SceneLoader.Load("Menu"). It also resets a paused game.
    /// </summary>
    [AddComponentMenu("Boreal/UI/Scene Loader")]
    public class SceneLoader : MonoBehaviour
    {
        [Tooltip("Optional panel shown while loading.")]
        public GameObject LoadingScreen;
        public UnityEngine.UI.Slider ProgressBar;
        [Tooltip("Keeps the loading screen visible for at least this long.")]
        [Min(0f)] public float MinLoadingTime;

        bool loading;

        public static void Load(string scene)
        {
            Unpause();
            SceneManager.LoadScene(scene);
        }

        public void LoadScene(string scene)
        {
            if (loading) return;
            if (LoadingScreen == null && ProgressBar == null) Load(scene);
            else StartCoroutine(LoadRoutine(scene));
        }

        public void Reload() => LoadScene(SceneManager.GetActiveScene().name);

        public void LoadNextInBuild()
        {
            int next = SceneManager.GetActiveScene().buildIndex + 1;
            Unpause();
            SceneManager.LoadScene(next < SceneManager.sceneCountInBuildSettings ? next : 0);
        }

        public void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        static void Unpause()
        {
            Time.timeScale = 1f;
            AudioListener.pause = false;
        }

        IEnumerator LoadRoutine(string scene)
        {
            Unpause();
            AsyncOperation operation = SceneManager.LoadSceneAsync(scene);
            if (operation == null) yield break; // not in the Build Settings, Unity logs the error
            loading = true;
            if (LoadingScreen != null) LoadingScreen.SetActive(true);
            operation.allowSceneActivation = false;
            float time = 0f;
            // Unity stops at 0.9 until the scene is allowed to start.
            while (operation.progress < 0.9f || time < MinLoadingTime)
            {
                time += Time.unscaledDeltaTime;
                float progress = operation.progress / 0.9f;
                if (MinLoadingTime > 0f) progress = Mathf.Min(progress, time / MinLoadingTime);
                if (ProgressBar != null) ProgressBar.normalizedValue = progress;
                yield return null;
            }
            if (ProgressBar != null) ProgressBar.normalizedValue = 1f;
            operation.allowSceneActivation = true;
        }
    }
}
