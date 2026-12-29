using UnityEngine;
using UnityEngine.Events;

namespace Boreal
{
    /// <summary>
    /// Pauses with Escape or the gamepad Start button. Put it on an object that stays active, not on the menu itself.
    /// </summary>
    [AddComponentMenu("Boreal/UI/Pause Menu")]
    public class PauseMenu : MonoBehaviour
    {
        [Tooltip("Animated menu.")]
        public UIPanel Panel;
        [Tooltip("Or a plain object that is switched on and off.")]
        public GameObject Menu;
        public bool PauseSound = true;
        [Tooltip("Show the mouse while paused and restore its old state after.")]
        public bool ManageCursor = true;
        [Tooltip("Pause when the player leaves the app. Good for phones.")]
        public bool PauseOnFocusLoss;

        public UnityEvent OnPaused = new UnityEvent();
        public UnityEvent OnResumed = new UnityEvent();

        public bool IsPaused { get; private set; }

        float oldTimeScale = 1f;
        CursorLockMode oldLock;
        bool oldVisible;

        void Start()
        {
            if (Menu != null) Menu.SetActive(false);
        }

        void Update()
        {
            if (GameInput.GetButtonDown(GameButton.Pause)) Toggle();
        }

        void OnApplicationFocus(bool focused)
        {
            if (!focused && PauseOnFocusLoss) Pause();
        }

        void OnDestroy()
        {
            // Leaving the scene must not leave the next one frozen.
            if (IsPaused) Release();
        }

        public void Toggle()
        {
            if (IsPaused) Resume();
            else Pause();
        }

        public void Pause()
        {
            if (IsPaused) return;
            IsPaused = true;
            oldTimeScale = Time.timeScale;
            oldLock = Cursor.lockState;
            oldVisible = Cursor.visible;
            Time.timeScale = 0f;
            if (PauseSound) AudioListener.pause = true;
            if (ManageCursor)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            Show(true);
            OnPaused.Invoke();
        }

        public void Resume()
        {
            if (!IsPaused) return;
            Release();
            if (ManageCursor)
            {
                Cursor.lockState = oldLock;
                Cursor.visible = oldVisible;
            }
            Show(false);
            OnResumed.Invoke();
        }

        void Release()
        {
            IsPaused = false;
            Time.timeScale = oldTimeScale > 0f ? oldTimeScale : 1f;
            if (PauseSound) AudioListener.pause = false;
        }

        void Show(bool visible)
        {
            if (Menu != null) Menu.SetActive(visible);
            if (Panel == null) return;
            if (visible) Panel.Open();
            else Panel.Close();
        }
    }
}
