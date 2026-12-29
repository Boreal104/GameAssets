using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Boreal
{
    /// <summary>
    /// NPC conversation with typewriter text and choices.
    /// Call Begin from a button or a TriggerEvents zone. Choices can jump to another line or run events.
    /// </summary>
    [AddComponentMenu("Boreal/UI/Dialogue")]
    public class Dialogue : MonoBehaviour
    {
        [Serializable]
        public class Choice
        {
            public string Text;
            [Tooltip("Number of the line to show next, counted from 1. 0 ends the conversation.")]
            [Min(0)] public int GoTo;
            public UnityEvent OnChosen = new UnityEvent();
        }

        [Serializable]
        public class Line
        {
            [TextArea(2, 5)] public string Text;
            [Tooltip("Without choices, Advance goes to the next line.")]
            public List<Choice> Choices = new List<Choice>();
        }

        [Header("Content")]
        public string Speaker;
        public Sprite Portrait;
        public List<Line> Lines = new List<Line>();
        [Tooltip("Can only be started once.")]
        public bool OnlyOnce;

        [Header("UI")]
        public UIPanel Panel;
        public TMP_Text SpeakerText;
        public TMP_Text BodyText;
        public Image PortraitImage;
        [Tooltip("Parent for the choice buttons. Add a Layout Group to it.")]
        public Transform ChoiceContainer;
        [Tooltip("Button with a TMP text inside.")]
        public Button ChoicePrefab;

        [Header("Typing")]
        [Min(1f)] public float CharactersPerSecond = 40f;
        [Tooltip("Optional voice or typing sound that plays while text appears.")]
        public AudioSource Voice;
        [Tooltip("Continue with the Interact button.")]
        public bool AdvanceWithInteract = true;

        public UnityEvent OnStarted = new UnityEvent();
        public UnityEvent OnEnded = new UnityEvent();

        public bool IsActive { get; private set; }

        readonly List<Button> choiceButtons = new List<Button>();
        int index, startFrame;
        bool typing, used;

        void OnDisable() => End();

        void Update()
        {
            // The press that started the conversation must not skip the first line.
            if (IsActive && AdvanceWithInteract && Time.frameCount > startFrame && GameInput.GetButtonDown(GameButton.Interact))
                Advance();
        }

        public void Begin()
        {
            if (IsActive || Lines.Count == 0 || (OnlyOnce && used)) return;
            used = true;
            IsActive = true;
            startFrame = Time.frameCount;
            if (SpeakerText != null) SpeakerText.text = Speaker;
            if (PortraitImage != null)
            {
                PortraitImage.sprite = Portrait;
                PortraitImage.enabled = Portrait != null;
            }
            if (Panel != null) Panel.Open();
            OnStarted.Invoke();
            Show(0);
        }

        /// <summary>Finishes the typing first, then goes to the next line. Waits when there are choices.</summary>
        public void Advance()
        {
            if (!IsActive) return;
            if (typing) FinishTyping();
            else if (Lines[index].Choices.Count == 0) Show(index + 1);
        }

        /// <summary>Shows a line, counted from 0.</summary>
        public void Show(int line)
        {
            if (!IsActive) return;
            if (line < 0 || line >= Lines.Count)
            {
                End();
                return;
            }
            index = line;
            ClearChoices();
            StopAllCoroutines();
            StartCoroutine(TypeRoutine(Lines[line].Text));
        }

        public void End()
        {
            if (!IsActive) return;
            IsActive = false;
            StopAllCoroutines();
            StopTyping();
            ClearChoices();
            if (Panel != null) Panel.Close();
            OnEnded.Invoke();
        }

        IEnumerator TypeRoutine(string text)
        {
            typing = true;
            if (Voice != null) Voice.Play();
            if (BodyText != null)
            {
                // Revealing characters keeps rich text tags and line breaks stable while typing.
                BodyText.text = text;
                BodyText.maxVisibleCharacters = 0;
                BodyText.ForceMeshUpdate();
                int total = BodyText.textInfo.characterCount;
                for (float shown = 0f; shown < total; shown += CharactersPerSecond * Time.unscaledDeltaTime)
                {
                    BodyText.maxVisibleCharacters = Mathf.FloorToInt(shown);
                    yield return null;
                }
            }
            FinishTyping();
        }

        void FinishTyping()
        {
            StopAllCoroutines();
            StopTyping();
            foreach (Choice choice in Lines[index].Choices) AddChoice(choice);
        }

        void StopTyping()
        {
            typing = false;
            if (Voice != null) Voice.Stop();
            if (BodyText != null) BodyText.maxVisibleCharacters = int.MaxValue;
        }

        void AddChoice(Choice choice)
        {
            if (ChoicePrefab == null || ChoiceContainer == null) return;
            Button button = Instantiate(ChoicePrefab, ChoiceContainer);
            TMP_Text label = button.GetComponentInChildren<TMP_Text>();
            if (label != null) label.text = choice.Text;
            button.onClick.AddListener(() =>
            {
                choice.OnChosen.Invoke();
                Show(choice.GoTo - 1);
            });
            choiceButtons.Add(button);
        }

        void ClearChoices()
        {
            foreach (Button button in choiceButtons)
                if (button != null) Destroy(button.gameObject);
            choiceButtons.Clear();
        }
    }
}
