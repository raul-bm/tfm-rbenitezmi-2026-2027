using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerProfileScreen : MonoBehaviour
{
    [SerializeField] private PlayerStorageService playerService;
    [SerializeField] private HistoryStorageService historyService;
    [SerializeField] private ScreenNavigator navigator;
    [SerializeField] private Tabs tabs;
    [SerializeField] private LessonListTab lessonListTab;

    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text buttonLessonsText;
    [SerializeField] private GameObject hintHistory;
    [SerializeField] private Button backButton;
    [SerializeField] private Button exportButton;
    [SerializeField] private SessionRowView[] sessionRows;
    [SerializeField] private Paginator paginator;
    [SerializeField] private GameObject emptyMessage;

    [SerializeField] private SessionDetailScreen sessionDetailScreen;
    [SerializeField] private Button evolutionButton;
    [SerializeField] private EvolutionScreen evolutionScreen;

    private string playerId;
    private List<SessionRecord> sessions = new List<SessionRecord>();

    private void Awake()
    {
        backButton.onClick.AddListener(() => navigator.Pop());
        exportButton.onClick.AddListener(ExportAll);
        evolutionButton.onClick.AddListener(OpenEvolution);
    }

    public void Open(string id)
    {
        if (id != playerId)
        {
            tabs.GoToFirstTab();
            paginator.GoToFirstPage();
        }

        playerId = id;
        lessonListTab.SetOwner(id);
    }

    private void OnEnable()
    {
        PlayerProfile player = playerService.GetPlayer(playerId);

        if (player == null)
        {
            navigator.Pop();
            return;
        }

        titleText.text = "Perfil de " + player.name;
        buttonLessonsText.text = "Lecciones de " + player.name;

        sessions = historyService.GetSessions(playerId);
        paginator.Setup(sessions.Count, sessionRows.Length, ShowPage);
        ShowPage();

        bool isEmpty = sessions.Count == 0;

        if (emptyMessage != null)
            emptyMessage.SetActive(isEmpty);

        if (hintHistory != null)
            hintHistory.SetActive(!isEmpty);


        exportButton.interactable = sessions.Count > 0;
        evolutionButton.interactable = sessions.Count > 0;
    }

    private void ShowPage()
    {
        int start = paginator.GetFirstIndex();

        for (int i = 0; i < sessionRows.Length; i++)
        {
            int index = start + i;

            if (index < sessions.Count)
            {
                SessionRecord session = sessions[index];
                sessionRows[i].Setup(session, () => OpenSession(session.number));
            }
            else
            {
                sessionRows[i].Hide();
            }
        }
    }

    private void OpenSession(int sessionNumber)
    {
        sessionDetailScreen.Open(playerId, sessionNumber);
        navigator.Push(sessionDetailScreen.gameObject);
    }

    private void OpenEvolution()
    {
        evolutionScreen.Open(playerId);
        navigator.Push(evolutionScreen.gameObject);
    }

    private void ExportAll()
    {
        PlayerProfile player = playerService.GetPlayer(playerId);
        if (player == null)
            return;

        CsvExportService.ExportHistory(player.name, historyService.LoadHistory(playerId));
    }
}
