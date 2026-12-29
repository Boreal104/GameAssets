using TMPro;
using UnityEngine;

namespace Boreal
{
    /// <summary>
    /// Shows a number from any event: score, wave, level or ammo.
    /// Connect the event to SetNumber or SetPair (dynamic), so no script is needed.
    /// </summary>
    [AddComponentMenu("Boreal/UI/Number Label")]
    [RequireComponent(typeof(TMP_Text))]
    public class NumberLabel : MonoBehaviour
    {
        [Tooltip("{0} is the number. For pairs such as ammo use {0} / {1}.")]
        public string Format = "{0}";

        TMP_Text label;

        TMP_Text Label => label != null ? label : label = GetComponent<TMP_Text>();

        public void SetNumber(int value) => Label.text = string.Format(Format, value);

        public void SetPair(int first, int second) => Label.text = string.Format(Format, first, second);
    }
}
