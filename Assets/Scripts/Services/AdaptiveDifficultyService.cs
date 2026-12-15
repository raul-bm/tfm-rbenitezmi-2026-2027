using System.Collections.Generic;
using UnityEngine;

public static class AdaptiveDifficultyService
{
    public const int LastWordsToCheck = 3;
    public const float SecondsToChangeOnTimers = 3f;
    public const float MinHintDelay = 8f;
    public const float MaxHintDelay = 25f;

    public static float CalculateHintDelay(float currentDelay, List<WordRecord> lastWords)
    {
        if (lastWords.Count < LastWordsToCheck)
            return currentDelay;

        int goodWords = 0;
        int wordsWithAutoPlace = 0;
        int totalErrors = 0;

        foreach (WordRecord word in lastWords)
        {
            totalErrors += word.Errors;

            if (word.AutoPlacements > 0)
                wordsWithAutoPlace++;

            if (word.Hints == 0 && word.AutoPlacements == 0 && word.Errors <= 1)
                goodWords++;
        }

        float averageErrors = totalErrors / (float)lastWords.Count;
        float newDelay = currentDelay;

        if (goodWords == LastWordsToCheck)
        {
            newDelay = currentDelay + SecondsToChangeOnTimers;
        }
        else if (wordsWithAutoPlace >= 2 || averageErrors >= 3f)
        {
            newDelay = currentDelay - SecondsToChangeOnTimers;
        }

        return Mathf.Clamp(newDelay, MinHintDelay, MaxHintDelay);
    }
}
