using System;
using System.Collections.Generic;
using UnityEngine;

public class EvolutionStats
{
    public const int SessionsToCompare = 5;
    private const int MaxDifficultWords = 5;

    public int wordCount;
    public float noHelpPer10Words;
    public float errorsPer10Words;
    public float averageWordTime;
    public float firstTryPercent;
    public float averageFirstActionTime;
    public float averageHelpsPerWord;
    public float hintDelayRecentLesson;
    public float zoomsPer10Words;
    public LetterInputMethod mostInputMethodUsed;
    public int unfinishedLessons;
    public List<string> difficultWords = new List<string>();

    public string NoHelpPer10WordsText => $"{Mathf.RoundToInt(noHelpPer10Words)} de cada 10";
    public string FirstTryText => $"{Mathf.RoundToInt(firstTryPercent)} %";
    public string AverageFirstActionText => $"{Mathf.RoundToInt(averageFirstActionTime)} s";
    public string AverageHelpsText => averageHelpsPerWord.ToString("0.0");
    public string HintDelayText => $"{Mathf.RoundToInt(hintDelayRecentLesson)} s";
    public string ZoomsText => Mathf.RoundToInt(zoomsPer10Words).ToString();
    public string InputText => ActionTextFormatter.InputText(mostInputMethodUsed);
    public string UnfinishedText => unfinishedLessons.ToString();

    public string ErrorsText()
    {
        int errors = Mathf.RoundToInt(errorsPer10Words);

        if (errors == 1)
            return "1 error";

        return $"{errors} errores";
    }

    public string WordTimeText()
    {
        int seconds = Mathf.RoundToInt(averageWordTime);

        if (seconds < 60)
            return $"{seconds} segundos";

        return $"{seconds / 60} min {seconds % 60} s";
    }

    public EvolutionStats(List<SessionRecord> sessions)
    {
        int wordsWithNoHelp = 0;
        int errors = 0;
        int helps = 0;
        int zooms = 0;
        int drags = 0;
        int taps = 0;
        int letters = 0;
        int firstTryLetters = 0;
        int wordsWithAction = 0;
        float totalTime = 0f;
        float totalFirstAction = 0f;

        foreach(SessionRecord session in sessions)
        {
            if (!session.IsFinished)
                unfinishedLessons++;

            foreach(WordRecord word in session.words)
            {
                if (!word.completed)
                    continue;

                wordCount++;
                errors += word.Errors;
                helps += word.Hints + word.AutoPlacements;
                zooms += word.Zooms;
                drags += word.Drags;
                taps += word.Taps;
                totalTime += word.duration;
                letters += word.LetterCount;
                firstTryLetters += CountFirstTryLetters(word);

                if (word.Result == WordResult.NoHelp)
                    wordsWithNoHelp++;

                float firstAction = GetFirstActionTime(word);

                if(firstAction >= 0f)
                {
                    totalFirstAction += firstAction;
                    wordsWithAction++;
                }
            }
        }

        if (sessions.Count > 0)
            hintDelayRecentLesson = sessions[0].hintDelayTimeAtEnd;

        if(wordCount > 0)
        {
            noHelpPer10Words = 10f * wordsWithNoHelp / wordCount;
            errorsPer10Words = 10f * errors / wordCount;
            zoomsPer10Words = 10f * zooms / wordCount;
            averageHelpsPerWord = (float)helps / wordCount;
            averageWordTime = totalTime / wordCount;
        }

        if (letters > 0)
            firstTryPercent = 100f * firstTryLetters / letters;

        if (wordsWithAction > 0)
            averageFirstActionTime = totalFirstAction / wordsWithAction;

        mostInputMethodUsed = PlayerHistory.MainInputMethod(drags, taps);
        difficultWords = FindDifficultWords(sessions);
    }

    private static int CountFirstTryLetters(WordRecord word)
    {
        List<int> triedLetters = new List<int>();
        int count = 0;

        foreach(ActionRecord action in word.actions)
        {
            bool isPlacementAction = action.type == ActionType.PlaceCorrect || action.type == ActionType.PlaceWrong || action.type == ActionType.AutoPlace;

            if (!isPlacementAction || triedLetters.Contains(action.letterIndex))
                continue;

            triedLetters.Add(action.letterIndex);

            if (action.type == ActionType.PlaceCorrect)
                count++;
        }

        return count;
    }

    private static float GetFirstActionTime(WordRecord word)
    {
        float startTime = 0f;

        foreach(ActionRecord action in word.actions)
        {
            if (action.type == ActionType.WordStarted)
                startTime = action.time;

            if (action.type == ActionType.SelectLetter || action.type == ActionType.PlaceCorrect || action.type == ActionType.PlaceWrong)
                return action.time - startTime;
        }

        return -1f;
    }

    private static List<string> FindDifficultWords(List<SessionRecord> sessions)
    {
        Dictionary<string, int> problems = new Dictionary<string, int>();

        foreach(SessionRecord session in sessions)
        {
            foreach(WordRecord word in session.words)
            {
                int total = word.Errors + word.AutoPlacements;

                if (total == 0)
                    continue;

                if(!problems.ContainsKey(word.word))
                    problems[word.word] = 0;

                problems[word.word] += total;
            }
        }

        List<string> result = new List<string>(problems.Keys);
        // Ordenar de mayor a menor dificultad
        result.Sort((a, b) => problems[b].CompareTo(problems[a]));

        if (result.Count > MaxDifficultWords)
            result.RemoveRange(MaxDifficultWords, result.Count - MaxDifficultWords);

        return result;
    }

    public static int CountSessionsInDays(List<SessionRecord> sessions, int fromDay, int toDay)
    {
        int count = 0;

        foreach (SessionRecord session in sessions)
        {
            int daysAgo = (DateTime.Today - session.StartDate.Date).Days;

            if(daysAgo >= fromDay && daysAgo <= toDay)
                count++;
        }

        return count;
    }
}
