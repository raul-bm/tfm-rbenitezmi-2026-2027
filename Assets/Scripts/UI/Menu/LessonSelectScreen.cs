using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LessonSelectScreen : MonoBehaviour
{
    private const int CardsPerRow = 3;

    [SerializeField] private CustomLessonStorageService lessonService;
    [SerializeField] private PreloadedLessonCatalog catalog;
    [SerializeField] private ScreenNavigator navigator;
    [SerializeField] private Button backButton;
    [SerializeField] private LessonCardUI[] cards;
    [SerializeField] private GameObject row2;
    [SerializeField] private Paginator paginator;
    [SerializeField] private PlayerStorageService playerService;

    private List<LessonEntry> lessons = new List<LessonEntry>();

    private void Awake()
    {
        backButton.onClick.AddListener(() => navigator.Pop());
    }

    private void OnEnable()
    {
        List<PlayerLifeTag> playerLifeTags = playerService.GetPlayerLifeTags(GameSession.CurrentPlayerId);
        lessons = LessonEntry.ListLessonsAvailable(GameSession.CurrentPlayerId, playerLifeTags, catalog, lessonService);

        paginator.Setup(lessons.Count, cards.Length, ShowPage);
        ShowPage();
    }

    private void ShowPage()
    {
        int start = paginator.GetFirstIndex();
        int cardsUsed = 0;

        for (int i = 0; i < cards.Length; i++)
        {
            int index = start + i;

            if (index < lessons.Count)
            {
                LessonEntry lesson = lessons[index];
                cards[i].Setup(lesson.Title, GetSubtitle(lesson), () => SelectLesson(lesson));
                cardsUsed++;
            }
            else
            {
                cards[i].Hide();
            }
        }

        row2.SetActive(cardsUsed > CardsPerRow);
    }

    private string GetSubtitle(LessonEntry lesson)
    {
        string text;
        if (lesson.WordCount == 1)
            text = "1 palabra";
        else
            text = lesson.WordCount + " palabras";

        return text;
    }

    private void SelectLesson(LessonEntry lesson)
    {
        lesson.SelectForSession();
        GameSession.MenuStartScreen = MenuScreen.LessonSelect;
        SceneLoader.LoadGameplay();
    }
}
