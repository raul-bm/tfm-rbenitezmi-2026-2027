using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AlbumWordsScreen : MonoBehaviour
{
    [SerializeField] private PreloadedLessonCatalog catalog;
    [SerializeField] private ScreenNavigator navigator;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private Button backButton;
    [SerializeField] private AlbumWordCardUI[] cards;
    [SerializeField] private Paginator paginator;
    [SerializeField] private GameObject zoomPanel;
    [SerializeField] private Image zoomImage;
    [SerializeField] private Button zoomPanelButton;

    private AlbumLesson lesson;

    private void Awake()
    {
        backButton.onClick.AddListener(() => navigator.Pop());
        zoomPanelButton.onClick.AddListener(CloseZoom);
    }

    public void Open(AlbumLesson lessonToShow)
    {
        lesson = lessonToShow;
        paginator.GoToFirstPage();
    }

    private void OnEnable()
    {
        CloseZoom();

        if (lesson == null)
            return;

        titleText.text = "Mi álbum - " + lesson.title;
        paginator.Setup(lesson.words.Count, cards.Length, ShowPage);
        ShowPage();
    }

    private void ShowPage()
    {
        int start = paginator.GetFirstIndex();

        for(int i = 0; i < cards.Length; i++)
        {
            int index = start + i;
            if (index < lesson.words.Count)
                cards[i].Setup(lesson.lessonId, lesson.words[index], catalog, OpenZoom);
            else
                cards[i].Hide();
        }
    }

    private void OpenZoom(Sprite sprite)
    {
        if (sprite == null)
            return;

        zoomImage.sprite = sprite;
        zoomImage.preserveAspect = true;
        zoomPanel.transform.SetAsLastSibling();
        zoomPanel.SetActive(true);
    }

    private void CloseZoom()
    {
        zoomPanel.SetActive(false);
    }
}
