using TMPro;
using UnityEngine;

namespace Boreal
{
    /// <summary>
    /// Floating number. Make a prefab with a TextMeshPro text and this script,
    /// then call Show, or let DamageFeedback do it.
    /// </summary>
    [AddComponentMenu("Boreal/Combat/Damage Popup")]
    public class DamagePopup : MonoBehaviour
    {
        public TMP_Text Text;
        public Vector3 MinVelocity = new Vector3(-1.5f, 1.5f, 0f);
        public Vector3 MaxVelocity = new Vector3(1.5f, 3.5f, 0f);
        [Min(0f)] public float HoldTime = 0.4f;
        [Min(0.01f)] public float FadeTime = 0.3f;

        Vector3 velocity;
        float timer;

        void Awake()
        {
            if (Text == null) Text = GetComponentInChildren<TMP_Text>();
        }

        public void Show(float amount) => Show(Mathf.RoundToInt(amount).ToString());

        public void Show(string message)
        {
            if (Text != null)
            {
                Text.text = message;
                Text.alpha = 1f;
            }
            timer = 0f;
            velocity = new Vector3(
                Random.Range(MinVelocity.x, MaxVelocity.x),
                Random.Range(MinVelocity.y, MaxVelocity.y),
                Random.Range(MinVelocity.z, MaxVelocity.z));
        }

        void Update()
        {
            timer += Time.deltaTime;
            transform.position += velocity * Time.deltaTime;
            float fade = Mathf.Clamp01((timer - HoldTime) / FadeTime);
            if (Text != null) Text.alpha = 1f - fade;
            if (fade >= 1f) Pool.Despawn(gameObject);
        }
    }
}
