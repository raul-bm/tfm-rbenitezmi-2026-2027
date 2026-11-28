using UnityEngine;

public static class GameSession
{
    public static PreloadedLessonData PreloadedLesson { get; private set; }
    public static LessonData CustomLesson { get; private set; }

    public static object LastLesson { get; set; }

    public static bool OpenLessonSelectOnMenu { get; set; }

    public static void SelectPreloaded(PreloadedLessonData lesson)
    {
        PreloadedLesson = lesson;
        CustomLesson = null;
    }

    public static void SelectCustom(LessonData lesson)
    {
        CustomLesson = lesson;
        PreloadedLesson = null;
    }
}
