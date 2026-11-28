using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LessonEditorUI : MonoBehaviour
{
    [SerializeField] private CustomLessonStorageService storageService;
    [SerializeField] private WordCreatorUI wordCreatorUI;
    [SerializeField] private TMP_InputField lessonTitleInput;
    [SerializeField] private Transform wordsContainer;
    [SerializeField] private GameObject wordRowPrefab;
    [SerializeField] private Button addWordButton;
    [SerializeField] private Button saveLessonButton;

    private LessonData currentLesson;
    private Action onCloseCallback;

    private void Awake()
    {
        addWordButton.onClick.AddListener(() =>
        {
            wordCreatorUI.OpenForNewWord(currentLesson.id, (newWord) =>
            {
                currentLesson.words.Add(newWord);
                storageService.SaveOrUpdateLesson(currentLesson);
                RefreshWordList();
            });
        });

        saveLessonButton.onClick.AddListener(() =>
        {
            currentLesson.title = string.IsNullOrWhiteSpace(lessonTitleInput.text) ? "Lección sin título" : lessonTitleInput.text.Trim();

            storageService.SaveOrUpdateLesson(currentLesson);
            gameObject.SetActive(false);
            onCloseCallback?.Invoke();
        });
    }

    public void OpenLesson(LessonData lesson, Action onClosed)
    {
        currentLesson = lesson ?? new LessonData
        {
            id = Guid.NewGuid().ToString("N"),
            title = string.Empty,
            isPersonalized = true
        };

        onCloseCallback = onClosed;
        lessonTitleInput.text = currentLesson.title;
        RefreshWordList();
        gameObject.SetActive(true);
    }

    private void RefreshWordList()
    {
        foreach (Transform child in wordsContainer)
            Destroy(child.gameObject);

        foreach (WordItemData word in currentLesson.words)
        {
            GameObject row = Instantiate(wordRowPrefab, wordsContainer);
            row.GetComponentInChildren<TMP_Text>().text = word.text;

            Button deleteBtn = row.GetComponentInChildren<Button>();
            deleteBtn.onClick.AddListener(() =>
            {
                storageService.DeleteWordFiles(word);
                currentLesson.words.Remove(word);
                storageService.SaveOrUpdateLesson(currentLesson);
                RefreshWordList();
            });
        }
    }
}