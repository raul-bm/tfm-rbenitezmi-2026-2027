using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LessonEditorScreen : MonoBehaviour
{
    [SerializeField] private CustomLessonStorageService lessonService;
    [SerializeField] private PlayerStorageService playerService;
    [SerializeField] private ScreenNavigator navigator;
    [SerializeField] private ConfirmDialog confirmDialog;
    [SerializeField] private WordEditorScreen wordEditorScreen;

    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_InputField nameField;
    [SerializeField] private Button saveAndBackButton;
    [SerializeField] private Button newWordButton;
    [SerializeField] private AdminRowView[] wordRows;
    [SerializeField] private Paginator paginator;
    [SerializeField] private GameObject hintMessage;
    [SerializeField] private GameObject emptyMessage;

    private LessonData lesson;

    private void Awake()
    {
        saveAndBackButton.onClick.AddListener(SaveAndBack);
        newWordButton.onClick.AddListener(() => OpenWordEditor(null));
    }

    public void OpenNew(string ownerPlayerId)
    {
        lesson = lessonService.CreateNewLesson(ownerPlayerId);
        paginator.GoToFirstPage();
    }

    public void OpenExisting(string lessonId)
    {
        lesson = lessonService.GetLesson(lessonId);
        paginator.GoToFirstPage();
    }

    private void OnEnable()
    {
        LessonData saved = lessonService.GetLesson(lesson.id);
        if (saved != null)
            lesson = saved;

        titleText.text = GetScreenTitle();
        nameField.SetTextWithoutNotify(lesson.title);
        LoadWords();
    }

    private string GetScreenTitle()
    {
        if (lesson.IsGeneral())
            return "Lección para todos";

        PlayerProfile owner = playerService.GetPlayer(lesson.ownerPlayerId);
        if (owner == null)
            return "Lección de desconocido";

        return "Lección de " + owner.name;
    }

    private void LoadWords()
    {
        paginator.Setup(lesson.words.Count, wordRows.Length, ShowPage);
        ShowPage();

        bool isEmpty = lesson.words.Count == 0;

        if (emptyMessage != null)
            emptyMessage.SetActive(isEmpty);

        if (hintMessage != null)
            hintMessage.SetActive(!isEmpty);
    }

    private void ShowPage()
    {
        int start = paginator.GetFirstIndex();

        for (int i = 0; i < wordRows.Length; i++)
        {
            int index = start + i;

            if (index < lesson.words.Count)
            {
                WordItemData word = lesson.words[index];
                wordRows[i].Setup(
                    word.text,
                    RuntimeMediaLoader.LoadSprite(word.imageRoute),
                    () => OpenWordEditor(word.id),
                    () => OpenWordEditor(word.id),
                    () => AskDeleteWord(word));
            }
            else
            {
                wordRows[i].Hide();
            }
        }
    }

    private void OpenWordEditor(string wordId)
    {
        lesson.title = nameField.text.Trim();
        lessonService.SaveOrUpdateLesson(lesson);

        wordEditorScreen.Open(lesson.id, wordId);
        navigator.Push(wordEditorScreen.gameObject);
    }

    private void AskDeleteWord(WordItemData word)
    {
        confirmDialog.Show("¿Borrar la palabra " + word.text + "?", () =>
        {
            lessonService.DeleteWordFiles(word);
            lesson.words.Remove(word);
            lessonService.SaveOrUpdateLesson(lesson);
            LoadWords();
        });
    }

    private void SaveAndBack()
    {
        string title = nameField.text.Trim();

        if (title.Length == 0 && lesson.words.Count == 0)
        {
            lessonService.DeleteLesson(lesson.id);
            navigator.Pop();
            return;
        }

        if (title.Length == 0)
            title = "Lección sin título";

        lesson.title = title;
        lessonService.SaveOrUpdateLesson(lesson);
        navigator.Pop();
    }
}
