using UnityEngine;

public enum MenuScreen { WhoPlays, PlayerMenu, LessonSelect }

public static class GameSession
{
    public static string CurrentPlayerId { get; private set; }

    public static PreloadedLessonData PreloadedLesson { get; private set; }
    public static LessonData CustomLesson { get; private set; }
    public static string CurrentLessonId { get; private set; }
    public static string CurrentLessonTitle { get; private set; }
    public static string LastLessonId { get; set; }

    public static MenuScreen MenuStartScreen { get; set; } = MenuScreen.WhoPlays;

    public static void SelectPreloaded(PreloadedLessonData lesson)
    {
        PreloadedLesson = lesson;
        CustomLesson = null;
        SetCurrentLesson(LessonEntry.IdOfLesson(lesson), lesson.title);
    }

    public static void SelectCustom(LessonData lesson)
    {
        CustomLesson = lesson;
        PreloadedLesson = null;
        SetCurrentLesson(LessonEntry.IdOfLesson(lesson), lesson.title);
    }

    public static void SetCurrentLesson(string id, string title)
    {
        CurrentLessonId = id;
        CurrentLessonTitle = title;
        LastLessonId = id;
    }

    public static bool IsPlayerSelected()
    {
        return !string.IsNullOrEmpty(CurrentPlayerId);
    }

    public static void SelectPlayer(string playerId)
    {
        CurrentPlayerId = playerId;
        LastLessonId = null;
    }

    public static void ClearPlayer()
    {
        CurrentPlayerId = null;
        LastLessonId = null;
    }
}
