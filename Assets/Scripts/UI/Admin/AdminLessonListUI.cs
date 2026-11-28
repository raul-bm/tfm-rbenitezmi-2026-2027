using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AdminLessonListUI : MonoBehaviour
{
    [SerializeField] private CustomLessonStorageService storageService;
    [SerializeField] private LessonEditorUI lessonEditorUI;
    [SerializeField] private Transform lessonsContainer;
    [SerializeField] private GameObject lessonRowPrefab;
    [SerializeField] private Button createLessonButton;
    [SerializeField] private ConfirmDialog confirmDialog;

    private void Awake()
    {
        createLessonButton.onClick.AddListener(() => lessonEditorUI.OpenLesson(null, RefreshList));
    }

    private void OnEnable() => RefreshList();

    public void RefreshList()
    {
        foreach (Transform child in lessonsContainer)
            Destroy(child.gameObject);

        foreach (LessonData lesson in storageService.LoadAll().lessons)
        {
            LessonRowUI row = Instantiate(lessonRowPrefab, lessonsContainer).GetComponent<LessonRowUI>();
            string title = string.IsNullOrWhiteSpace(lesson.title) ? "(sin título)" : lesson.title;

            row.Setup(
                $"{title} ({lesson.words.Count} palabras)",
                onEdit: () => lessonEditorUI.OpenLesson(lesson, RefreshList),
                onDelete: () => confirmDialog.Show(
                    $"¿Borrar la lección \"{title}\"?\nNo se puede deshacer.",
                    () =>
                    {
                        storageService.DeleteLesson(lesson.id);
                        RefreshList();
                    })
                );
        }
    }
}