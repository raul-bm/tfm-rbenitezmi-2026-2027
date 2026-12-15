using System.Collections.Generic;

public class LessonEntry
{
    public string Id { get; private set; }
    public string Title { get; private set; }
    public int WordCount { get; private set; }
    public bool IsFromPlayer { get; private set; }

    private PreloadedLessonData preloadedLesson;
    private LessonData customLesson;

    public static string IdOfLesson(PreloadedLessonData lesson) => "preloaded_" + lesson.name;
    public static string IdOfLesson(LessonData lesson) => lesson.id;

    public void SelectForSession()
    {
        if (preloadedLesson != null)
            GameSession.SelectPreloaded(preloadedLesson);
        else
            GameSession.SelectCustom(customLesson);
    }

    public static LessonEntry CreateLessonEntry(PreloadedLessonData lesson) => new LessonEntry
    {
        Id = IdOfLesson(lesson),
        Title = lesson.title,
        WordCount = lesson.words.Count,
        preloadedLesson = lesson
    };
    public static LessonEntry CreateLessonEntry(LessonData lesson) => new LessonEntry
    {
        Id = IdOfLesson(lesson),
        Title = lesson.title,
        WordCount = lesson.words.Count,
        IsFromPlayer = !lesson.IsGeneral(),
        customLesson = lesson
    };

    public static List<LessonEntry> ListLessonsAvailable(string playerId, PreloadedLessonCatalog catalog, CustomLessonStorageService lessonService)
    {
        var result = new List<LessonEntry>();

        if(!string.IsNullOrEmpty(playerId))
        {
            foreach(LessonData lesson in lessonService.GetLessonsOfPlayer(playerId))
            {
                if (lesson.words.Count > 0)
                    result.Add(CreateLessonEntry(lesson));
            }
        }

        foreach (LessonData lesson in lessonService.GetGeneralLessons())
            if (lesson.words.Count > 0)
                result.Add(CreateLessonEntry(lesson));

        if (catalog != null)
        {
            foreach(PreloadedLessonData lesson in catalog.lessons)
            {
                if (lesson != null && lesson.words.Count > 0)
                    result.Add(CreateLessonEntry(lesson));
            }
        }

        return result;
    }
}
