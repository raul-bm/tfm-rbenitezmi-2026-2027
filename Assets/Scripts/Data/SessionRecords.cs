using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

[Serializable]
public class ActionRecord
{
    public float time;
    public ActionType type;
    public string letter = "";
    public int letterIndex = -1;
    public int slotIndex = -1;
    public int correctSlotIndex = -1;
    public LetterInputMethod inputUsed = LetterInputMethod.None;
}

[Serializable]
public class WordRecord
{
    public int numberOnLesson;
    public string word;
    public float hintDelay;
    public float autoPlaceDelay;
    public float duration;
    public bool completed;
    public List<ActionRecord> actions = new List<ActionRecord>();

    public int LetterCount => word != null ? word.Length : 0;
    public int Errors => CountType(ActionType.PlaceWrong);
    public int Hints => CountType(ActionType.Hint);
    public int AutoPlacements => CountType(ActionType.AutoPlace);
    public int Zooms => CountType(ActionType.ZoomImage);
    public int Drags => CountInputs(LetterInputMethod.Drag);
    public int Taps => CountInputs(LetterInputMethod.Tap);
    public LetterInputMethod MostInputUsed => PlayerHistory.MainInputMethod(Drags, Taps);

    public WordResult Result
    {
        get
        {
            if (!completed)
                return WordResult.NotFinished;
            if (Hints > 0 || AutoPlacements > 0)
                return WordResult.WithHints;

            return WordResult.NoHelp;
        } 
    }

    private int CountType(ActionType type)
    {
        return actions.Count(a => a.type == type);
    }

    private int CountInputs(LetterInputMethod input)
    {
        return actions.Count(a =>
        {
            return (a.type == ActionType.PlaceCorrect || a.type == ActionType.PlaceWrong) && a.inputUsed == input;
        });
    }
}

[Serializable]
public class SessionRecord
{
    public int number;
    public string startedAt;
    public string lessonId;
    public string lessonTitle;
    public int lessonWordCount;
    public float hintDelayTimeAtStart;
    public float hintDelayTimeAtEnd;
    public float duration;
    public List<WordRecord> words = new List<WordRecord>();

    public DateTime StartDate => DateTime.Parse(startedAt, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
    public int WordsCompleted => words.Count(w => w.completed);
    public bool IsFinished => lessonWordCount > 0 && WordsCompleted == lessonWordCount;
    public int Errors => words.Sum(w => w.Errors);
    public float AverageWordTime => WordsCompleted == 0 ? 0f : words.Where(w => w.completed).Average(w => w.duration);
    public float PercentWithoutHelp => words.Count == 0 ? 0f : 100f * words.Count(w => w.Result == WordResult.NoHelp) / words.Count;

    public LetterInputMethod MostInputUsed => PlayerHistory.MainInputMethod(words.Sum(w => w.Drags), words.Sum(w => w.Taps));
}

[Serializable]
public class PlayerHistory
{
    public List<SessionRecord> sessions = new List<SessionRecord>();

    public static LetterInputMethod MainInputMethod(int drags, int taps)
    {
        if(drags == 0 && taps == 0)
            return LetterInputMethod.None;

        return drags >= taps ? LetterInputMethod.Drag : LetterInputMethod.Tap;
    }
}