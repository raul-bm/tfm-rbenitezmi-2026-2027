using System;
using System.Collections.Generic;
using UnityEngine;

public class SessionRecorder : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private PlayerStorageService playerService;
    [SerializeField] private HistoryStorageService historyService;

    private string playerId;
    private SessionRecord currentSession;
    private WordRecord currentWord;
    private float sessionStartTime;
    private float wordStartTime;
    private float currentHintDelay;

    private void Start()
    {
        playerId = GameSession.CurrentPlayerId;
        PlayerProfile player = playerService.GetPlayer(playerId);

        if(player == null )
        {
            enabled = false;
            return;
        }

        currentHintDelay = player.hintDelay;
        gameManager.SetHintDelay(currentHintDelay);

        currentSession = new SessionRecord();
        currentSession.number = playerService.NextSessionNumber(playerId);
        currentSession.startedAt = DateTime.Now.ToString("o");
        currentSession.lessonId = GameSession.CurrentLessonId;
        currentSession.lessonTitle = GameSession.CurrentLessonTitle;
        currentSession.hintDelayTimeAtStart = currentHintDelay;
        currentSession.hintDelayTimeAtEnd = currentHintDelay;
        sessionStartTime = Time.time;

        gameManager.WordStarted += OnWordStarted;
        gameManager.ActionHappened += OnActionHappened;
    }

    private void OnDestroy()
    {
        if (gameManager != null)
        {
            gameManager.WordStarted -= OnWordStarted;
            gameManager.ActionHappened -= OnActionHappened;
        }
    }

    private void OnWordStarted(string word, int numberOnLesson, int totalWords)
    {
        currentSession.lessonWordCount = totalWords;

        currentWord = new WordRecord();
        currentWord.numberOnLesson = numberOnLesson;
        currentWord.word = word;
        currentWord.hintDelay = currentHintDelay;
        currentWord.autoPlaceDelay = currentHintDelay * 2f;
        currentWord.completed = false;
        currentSession.words.Add(currentWord);

        wordStartTime = Time.time;

        ActionRecord startAction = new ActionRecord();
        startAction.type = ActionType.WordStarted;
        startAction.time = Time.time - sessionStartTime;
        currentWord.actions.Add(startAction);

        SaveSession();
    }

    private void OnActionHappened(ActionRecord action)
    {
        if (currentWord == null)
            return;

        action.time = Time.time - sessionStartTime;
        currentWord.actions.Add(action);

        if (!currentWord.completed)
            currentWord.duration = Time.time - wordStartTime;

        if (action.type == ActionType.WordCompleted)
        {
            currentWord.completed = true;
            SaveSession();
            AlbumStorageService.AddCompletedWord(playerId, currentWord.word);
            UpdateDifficulty();
        }
        else if (action.type == ActionType.ExitGame)
        {
            SaveSession();
        }
    }

    private void UpdateDifficulty()
    {
        List<WordRecord> lastWords = historyService.GetLastCompletedWords(playerId, AdaptiveDifficultyService.LastWordsToCheck);
        float newDelay = AdaptiveDifficultyService.CalculateHintDelay(currentHintDelay, lastWords);

        if (newDelay == currentHintDelay)
            return;

        currentHintDelay = newDelay;
        playerService.SetHintDelay(playerId, newDelay);
        gameManager.SetHintDelay(newDelay);
        SaveSession();
    }

    private void SaveSession()
    {
        float total = 0f;

        foreach (WordRecord word in currentSession.words)
            total += word.duration;

        currentSession.duration = total;
        currentSession.hintDelayTimeAtEnd = currentHintDelay;
        historyService.SaveOrUpdateSession(playerId, currentSession);
    }
}
