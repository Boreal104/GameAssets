using System;
using UnityEngine;
using UnityEngine.Events;

namespace Boreal
{
    /// <summary>
    /// Shows one child object at a time. Keys 1 to 9 pick a slot. Also works for tools, skins and characters.
    /// </summary>
    [AddComponentMenu("Boreal/Combat/Weapon Switcher")]
    public class WeaponSwitcher : MonoBehaviour
    {
        [Serializable] public class IndexEvent : UnityEvent<int> { }

        [Tooltip("Uses all children when empty.")]
        public GameObject[] Slots;
        public int StartIndex;
        public bool UseNumberKeys = true;
        [Tooltip("Remember the choice between sessions under this name. Leave empty to turn off.")]
        public string SaveKey = "";

        public IndexEvent OnChanged = new IndexEvent();

        public int Index { get; private set; } = -1;

        void Awake()
        {
            if (Slots == null || Slots.Length == 0)
            {
                Slots = new GameObject[transform.childCount];
                for (int i = 0; i < Slots.Length; i++) Slots[i] = transform.GetChild(i).gameObject;
            }
        }

        void Start() => Select(string.IsNullOrEmpty(SaveKey) ? StartIndex : PlayerPrefs.GetInt(SaveKey, StartIndex));

        void Update()
        {
            if (!UseNumberKeys) return;
            int number = GameInput.NumberKeyDown;
            if (number > 0) Select(number - 1);
        }

        public void Next() => Select((Index + 1) % Mathf.Max(1, Slots.Length));

        public void Previous() => Select((Index - 1 + Slots.Length) % Mathf.Max(1, Slots.Length));

        public void Select(int index)
        {
            if (index < 0 || index >= Slots.Length || index == Index) return;
            Index = index;
            for (int i = 0; i < Slots.Length; i++)
                if (Slots[i] != null) Slots[i].SetActive(i == index);
            if (!string.IsNullOrEmpty(SaveKey)) PlayerPrefs.SetInt(SaveKey, index);
            OnChanged.Invoke(index);
        }
    }
}
