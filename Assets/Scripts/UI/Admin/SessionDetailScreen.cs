using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI.Table;

public class SessionDetailScreen : MonoBehaviour
{
    private class DetailLine
    {
        public string text;
        public bool isHeader;
    }

    [SerializeField] private HistoryStorageService historyService;
    [SerializeField] private PlayerStorageService playerService;
    [SerializeField] private ScreenNavigator navigator;

    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text subtitleText;
    [SerializeField] private TMP_Text summaryText;
    [SerializeField] private Button backButton;
    [SerializeField] private Button exportButton;
    [SerializeField] private ActionRowView[] actionRows;
    [SerializeField] private Paginator paginator;

    private string playerId;
    private int sessionNumber;
    private SessionRecord session;
    private List<DetailLine> lines = new List<DetailLine>();

    private void Awake()
    {
        backButton.onClick.AddListener(() => navigator.Pop());
        exportButton.onClick.AddListener(Export);
    }

    public void Open(string player, int number)
    {
        playerId = player;
        sessionNumber = number;
        paginator.GoToFirstPage();
    }

    private void OnEnable()
    {
        session = historyService.GetSession(playerId, sessionNumber);

        if (session == null)
        {
            navigator.Pop();
            return;
        }

        titleText.text = "Partida " + session.number;
        subtitleText.text = session.StartDate.ToString("dd/MM/yy - HH:mm") + " - Lección: " + session.lessonTitle;
        summaryText.text = BuildSummary();

        BuildLines();
        paginator.Setup(lines.Count, actionRows.Length, ShowPage);
        ShowPage();
    }

    private string BuildSummary()
    {
        return "Duración: " + ActionTextFormatter.FormatTime(session.duration)
            + " - Palabras completadas: " + session.WordsCompleted + "/" + session.lessonWordCount
            + " - Fallos: " + session.Errors
            + " - T. medio palabra: " + ActionTextFormatter.FormatTime(session.AverageWordTime) + "s"
            + "\nMétodo más usado: " + ActionTextFormatter.InputText(session.MostInputUsed);
    }

    private void BuildLines()
    {
        lines.Clear();
        int perPage = actionRows.Length;

        foreach (WordRecord word in session.words)
        {
            bool isLastRowOfPage = lines.Count % perPage == perPage - 1;
            if (isLastRowOfPage)
                lines.Add(null);

            lines.Add(new DetailLine { text = ActionTextFormatter.WordHeader(word), isHeader = true });

            foreach (ActionRecord action in word.actions)
            {
                if (action.type == ActionType.WordStarted)
                    continue;

                lines.Add(new DetailLine { text = ActionTextFormatter.ActionLine(action), isHeader = false });
            }
        }
    }

    private void ShowPage()
    {
        int start = paginator.GetFirstIndex();

        for (int i = 0; i < actionRows.Length; i++)
        {
            int index = start + i;

            if (index < lines.Count && lines[index] != null)
                actionRows[i].Setup(lines[index].text, lines[index].isHeader);
            else
                actionRows[i].Hide();
        }
    }

    private void Export()
    {
        PlayerProfile player = playerService.GetPlayer(playerId);
        string name = player != null ? player.name : "Jugador";

        CsvExportService.ExportSession(name, session);
    }
}
