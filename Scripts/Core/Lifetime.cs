using UnityEngine;

namespace Boreal
{
    /// <summary>Removes the object after a number of seconds. Works with Pool.</summary>
    [AddComponentMenu("Boreal/Core/Lifetime")]
    public class Lifetime : MonoBehaviour
    {
        [Min(0f)] public float Seconds = 5f;

        float timer;

        void OnEnable() => timer = Seconds;

        void Update()
        {
            timer -= Time.deltaTime;
            if (timer <= 0f) Pool.Despawn(gameObject);
        }
    }
}
