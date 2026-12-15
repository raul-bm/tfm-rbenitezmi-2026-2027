using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Este script es tanto para leciones personalizadas generales como las personalizadas para un jugador
public class LessonListTab : MonoBehaviour
{
    [SerializeField] private CustomLessonStorageService lessonService;
    [SerializeField] private ScreenNavigator navigator;
    [SerializeField] private ConfirmDialog confirmDialog;
    [SerializeField] private LessonEditorScreen lessonEditorScreen;

    [SerializeField] private Button newLessonButton;
    [SerializeField] private LessonAdminRowView[] lessonRows;
    [SerializeField] private Paginator paginator;
    [SerializeField] private GameObject hintMessage;
    [SerializeField] private GameObject emptyMessage;

    // Si está vacío es para las generales, si hay Id se está mostrando las de un jugador
    private string ownerPlayerId = "";
    private List<LessonData> lessons = new List<LessonData>();

    private void Awake()
    {
        newLessonButton.onClick.AddListener(() =>
        {
            lessonEditorScreen.OpenNew(ownerPlayerId);
            navigator.Push(lessonEditorScreen.gameObject);
        });
    }

    public void SetOwner(string playerId)
    {
        if (playerId != ownerPlayerId)
            paginator.GoToFirstPage();

        ownerPlayerId = playerId;
    }

    private void OnEnable()
    {
        LoadLessons();
    }

    private void LoadLessons()
    {
        if (string.IsNullOrEmpty(ownerPlayerId))
            lessons = lessonService.GetGeneralLessons();
        else
            lessons = lessonService.GetLessonsOfPlayer(ownerPlayerId);

        paginator.Setup(lessons.Count, lessonRows.Length, ShowPage);
        ShowPage();

        bool isEmpty = lessons.Count == 0;

        if (emptyMessage != null)
            emptyMessage.SetActive(isEmpty);

        if (hintMessage != null)
            hintMessage.SetActive(!isEmpty);
    }

    private void ShowPage()
    {
        int start = paginator.GetFirstIndex();

        for (int i = 0; i < lessonRows.Length; i++)
        {
            int index = start + i;

            if (index < lessons.Count)
            {
                LessonData lesson = lessons[index];
                lessonRows[i].Setup(
                    lesson.title,
                    lesson.words.Count,
                    () => OpenLesson(lesson.id),
                    () => AskDeleteLesson(lesson));
            }
            else
            {
                lessonRows[i].Hide();
            }
        }
    }

    private void OpenLesson(string lessonId)
    {
        lessonEditorScreen.OpenExisting(lessonId);
        navigator.Push(lessonEditorScreen.gameObject);
    }

    private void AskDeleteLesson(LessonData lesson)
    {
        string title = string.IsNullOrWhiteSpace(lesson.title) ? "sin título" : lesson.title;

        confirmDialog.Show("¿Borrar la lección \"" + title + "\"? No se puede deshacer.", () =>
        {
            lessonService.DeleteLesson(lesson.id);
            LoadLessons();
        });
    }
}
