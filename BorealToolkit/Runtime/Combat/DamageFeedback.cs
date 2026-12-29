using System.Collections;
using UnityEngine;

namespace Boreal
{
    /// <summary>
    /// Makes hits feel good: color flash, wobble, damage number, sound and camera shake.
    /// Put it next to Health. It connects by itself.
    /// </summary>
    [AddComponentMenu("Boreal/Combat/Damage Feedback")]
    [RequireComponent(typeof(Health))]
    public class DamageFeedback : MonoBehaviour
    {
        [Header("Flash (sprites)")]
        public Color FlashColor = Color.red;
        [Min(0f)] public float FlashTime = 0.1f;

        [Header("Wobble")]
        [Tooltip("The art to shake. Use a child object, not the one with the Rigidbody.")]
        public Transform Visual;
        [Min(0f)] public float WobbleAmount = 0.1f;
        [Min(0f)] public float WobbleTime = 0.15f;

        [Header("Damage number")]
        [Tooltip("Prefab with a DamagePopup.")]
        public DamagePopup Popup;
        public Vector3 PopupOffset = new Vector3(0f, 0.8f, 0f);

        [Header("Camera and sound")]
        [Range(0f, 1f)] public float HitShake = 0.15f;
        [Range(0f, 1f)] public float DeathShake = 0.4f;
        public AudioClip HitSound;
        public AudioClip DeathSound;

        Health health;
        SpriteRenderer[] sprites;
        Color[] colors;
        Vector3 visualPosition;

        void Awake()
        {
            health = GetComponent<Health>();
            sprites = GetComponentsInChildren<SpriteRenderer>();
            colors = new Color[sprites.Length];
            for (int i = 0; i < sprites.Length; i++) colors[i] = sprites[i].color;
            if (Visual != null) visualPosition = Visual.localPosition;
        }

        void OnEnable()
        {
            health.OnDamaged.AddListener(HandleHit);
            health.OnDied.AddListener(HandleDeath);
        }

        void OnDisable()
        {
            health.OnDamaged.RemoveListener(HandleHit);
            health.OnDied.RemoveListener(HandleDeath);
            Restore();
        }

        void HandleHit(float amount)
        {
            CameraShake.Shake(HitShake);
            AudioManager.Play(HitSound);
            if (Popup != null)
            {
                GameObject instance = Pool.Spawn(Popup.gameObject, transform.position + PopupOffset, Quaternion.identity);
                instance.GetComponent<DamagePopup>().Show(amount);
            }
            StopAllCoroutines();
            Restore();
            StartCoroutine(HitRoutine());
        }

        void HandleDeath()
        {
            CameraShake.Shake(DeathShake);
            AudioManager.Play(DeathSound);
        }

        IEnumerator HitRoutine()
        {
            foreach (SpriteRenderer sprite in sprites)
                if (sprite != null) sprite.color = FlashColor;

            bool flashing = true;
            for (float time = 0f; time < Mathf.Max(FlashTime, WobbleTime); time += Time.deltaTime)
            {
                if (flashing && time >= FlashTime)
                {
                    RestoreColors();
                    flashing = false;
                }
                if (Visual != null)
                    Visual.localPosition = time < WobbleTime
                        ? visualPosition + (Vector3)(Random.insideUnitCircle * WobbleAmount)
                        : visualPosition;
                yield return null;
            }
            Restore();
        }

        void Restore()
        {
            RestoreColors();
            if (Visual != null) Visual.localPosition = visualPosition;
        }

        void RestoreColors()
        {
            for (int i = 0; i < sprites.Length; i++)
                if (sprites[i] != null) sprites[i].color = colors[i];
        }
    }
}
