using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AlbumLessonsScreen : MonoBehaviour
{
    [SerializeField] private PreloadedLessonCatalog catalog;
    [SerializeField] private ScreenNavigator navigator;
    [SerializeField] private AlbumWordsScreen wordsScreen;
    [SerializeField] private Button backButton;
    [SerializeField] private AlbumLessonCardUI[] cards;
    [SerializeField] private Paginator paginator;
    [SerializeField] private GameObject emptyMessage;

    private List<AlbumLesson> lessons = new List<AlbumLesson>();

    private void Awake()
    {
        backButton.onClick.AddListener(() => navigator.Pop());
    }

    public void Open()
    {
        paginator.GoToFirstPage();
    }

    private void OnEnable()
    {
        lessons = AlbumStorageService.LoadAlbum(GameSession.CurrentPlayerId).lessons;
        emptyMessage.SetActive(lessons.Count == 0);
        paginator.Setup(lessons.Count, cards.Length, ShowPage);
        ShowPage();
    }

    private void OpenLesson(AlbumLesson lesson)
    {
        wordsScreen.Open(lesson);
        navigator.Push(wordsScreen.gameObject);
    }

    private void ShowPage()
    {
        int start = paginator.GetFirstIndex();

        for(int i = 0; i < cards.Length; i++)
        {
            int index = start + i;

            if(index < lessons.Count)
            {
                AlbumLesson lesson = lessons[index];
                cards[i].Setup(lesson, catalog, () => OpenLesson(lesson));
            }
            else
            {
                cards[i].Hide();
            }
        }
    }
}
