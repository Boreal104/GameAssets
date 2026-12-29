using UnityEngine;
using UnityEngine.UI;

namespace Boreal
{
    /// <summary>Slowly changes the color of a camera background, light, sprite, UI image or mesh.</summary>
    [AddComponentMenu("Boreal/World/Color Cycle")]
    public class ColorCycle : MonoBehaviour
    {
        [Tooltip("Use the same first and last color for a smooth loop.")]
        public Gradient Colors = new Gradient();
        [Tooltip("Seconds for one round.")]
        [Min(0.01f)] public float Duration = 10f;

        static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        static readonly int ColorId = Shader.PropertyToID("_Color");

        Camera view;
        Light lamp;
        SpriteRenderer sprite;
        Graphic graphic;
        Renderer mesh;
        MaterialPropertyBlock block;

        void Awake()
        {
            view = GetComponent<Camera>();
            lamp = GetComponent<Light>();
            sprite = GetComponent<SpriteRenderer>();
            graphic = GetComponent<Graphic>();
            if (sprite == null) mesh = GetComponent<Renderer>();
            block = new MaterialPropertyBlock();
        }

        void Update()
        {
            Color color = Colors.Evaluate(Mathf.Repeat(Time.time / Duration, 1f));
            if (view != null) view.backgroundColor = color;
            if (lamp != null) lamp.color = color;
            if (sprite != null) sprite.color = color;
            if (graphic != null) graphic.color = color;
            if (mesh == null) return;
            // A property block does not create material copies. _BaseColor is URP and HDRP, _Color is built-in.
            mesh.GetPropertyBlock(block);
            block.SetColor(BaseColorId, color);
            block.SetColor(ColorId, color);
            mesh.SetPropertyBlock(block);
        }
    }
}
