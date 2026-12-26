using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EvolutionScreen : MonoBehaviour
{
    [SerializeField] private PlayerStorageService playerService;
    [SerializeField] private HistoryStorageService historyService;
    [SerializeField] private ScreenNavigator navigator;

    [SerializeField] private Button backButton;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text subtitleText;
    [SerializeField] private GameObject content;

    [SerializeField] private TMP_Text noHelpText;
    [SerializeField] private TMP_Text errorsText;
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private TMP_Text noHelpBeforeText;
    [SerializeField] private TMP_Text errorsBeforeText;
    [SerializeField] private TMP_Text timeBeforeText;

    [SerializeField] private TMP_Text leftColumnText;
    [SerializeField] private TMP_Text rightColumnText;
    [SerializeField] private TMP_Text difficultWordsText;

    private string playerId;
    private EvolutionStats current;
    private EvolutionStats previous;

    private void Awake()
    {
        backButton.onClick.AddListener(() => navigator.Pop());
    }

    private void OnEnable()
    {
        PlayerProfile player = playerService.GetPlayer(playerId);

        if(player == null)
        {
            navigator.Pop();
            return;
        }

        titleText.text = "Evolución de " + player.name;

        List<SessionRecord> sessions = historyService.GetSessions(playerId);
        CalculateStats(sessions);

        bool hasData = current.wordCount > 0;
        content.SetActive(hasData);

        if (!hasData)
        {
            subtitleText.text = "Todavía no hay palabras completadas en las últimas partidas.";
            return;
        }

        ShowSubtitle(sessions.Count);
        ShowSummary();
        ShowMoreData(sessions);
    }

    public void Open(string id)
    {
        playerId = id;
    }

    private void CalculateStats(List<SessionRecord> sessions)
    {
        int sessionsSize = EvolutionStats.SessionsToCompare;

        current = new EvolutionStats(sessions.GetRange(0, Mathf.Min(sessionsSize, sessions.Count)));
        previous = null;

        if(sessions.Count >= sessionsSize * 2)
        {
            previous = new EvolutionStats(sessions.GetRange(sessionsSize, sessionsSize));

            if (previous.wordCount == 0)
                previous = null;
        }
    }

    private void ShowSubtitle(int sessionCount)
    {
        int sessionsSize = EvolutionStats.SessionsToCompare;

        if (previous != null)
            subtitleText.text = $"Últimas {sessionsSize} partidas (antes = las {sessionsSize} anteriores)";
        else if (sessionCount == 1)
            subtitleText.text = "Datos de la primera partida";
        else
            subtitleText.text = $"Datos de las últimas {Mathf.Min(sessionsSize, sessionCount)} partidas";
    }

    private void ShowSummary()
    {
        noHelpText.text = current.NoHelpPer10WordsText;
        errorsText.text = current.ErrorsText();
        timeText.text = current.WordTimeText();

        noHelpBeforeText.text = "";
        errorsBeforeText.text = "";
        timeBeforeText.text = "";

        if(previous != null)
        {
            noHelpBeforeText.text = $"(antes, {previous.NoHelpPer10WordsText})";
            errorsBeforeText.text = $"(antes, {previous.ErrorsText()})";
            timeBeforeText.text = $"(antes, {previous.WordTimeText()})";
        }
    }

    private void ShowMoreData(List<SessionRecord> sessions)
    {
        ShowLeftColumn();
        ShowRightColumn(sessions);
        ShowDifficultWords();
    }

    private void ShowLeftColumn()
    {
        string firstTry = LineFormatter("Letras a la primera", current.FirstTryText, previous?.FirstTryText);
        string firstAction = LineFormatter("Primera acción", current.AverageFirstActionText, previous?.AverageFirstActionText);
        string helps = LineFormatter("Ayudas por palabra", current.AverageHelpsText, previous?.AverageHelpsText);
        string hintDelay = LineFormatter("Tiempo de la pista", current.HintDelayText, previous?.HintDelayText);

        leftColumnText.text = $"{firstTry}\n{firstAction}\n{helps}\n{hintDelay}";
    }

    private void ShowRightColumn(List<SessionRecord> sessions)
    {
        int thisWeek = EvolutionStats.CountSessionsInDays(sessions, 0, 6);
        int lastWeek = EvolutionStats.CountSessionsInDays(sessions, 7, 13);

        string zooms = LineFormatter("Imagen ampliada cada 10 palabras", current.ZoomsText, previous?.ZoomsText);
        string input = LineFormatter("Forma de jugar", current.InputText, previous?.InputText);
        string unfinished = LineFormatter("Lecciones sin terminar", current.UnfinishedText, previous?.UnfinishedText);
        string frequency = $"Partidas en 7 días: <b>{thisWeek}</b> (los 7 anteriores, {lastWeek})";

        rightColumnText.text = $"{zooms}\n{input}\n{unfinished}\n{frequency}";
    }

    private void ShowDifficultWords()
    {
        if(current.difficultWords.Count == 0)
        {
            difficultWordsText.text = "Ninguna palabra le ha costado especialmente";
            return;
        }

        string words = string.Join(", ", current.difficultWords);
        difficultWordsText.text = $"Palabras que más le cuestan: <b>{words}</b>";
    }

    private string LineFormatter(string label, string now, string before)
    {
        string text = $"{label}: <b>{now}</b>";

        if (before != null)
            text += $" (antes, {before})";

        return text;
    }
}
