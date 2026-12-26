using System.Collections.Generic;
using UnityEngine;

public class LessonEntry
{
    public const int MaxWordsPerSession = 10;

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
    
    private static int CountWords(PreloadedLessonData lesson, List<PlayerLifeTag> playerLifeTags)
    {
        int count = 0;

        foreach(PreloadedWord word in lesson.words)
        {
            if (PlayerLifeTagFilter.IsForPlayer(word.playerLifeTags, playerLifeTags))
                count++;
        }

        return count;
    }

    private static int CountWords(LessonData lesson, List<PlayerLifeTag> playerLifeTags)
    {
        int count = 0;

        foreach (WordItemData word in lesson.words)
        {
            if (PlayerLifeTagFilter.IsForPlayer(word.playerLifeTags, playerLifeTags))
                count++;
        }

        return count;
    }

    public static LessonEntry CreateLessonEntry(PreloadedLessonData lesson, List<PlayerLifeTag> playerLifeTags) => new LessonEntry
    {
        Id = IdOfLesson(lesson),
        Title = lesson.title,
        WordCount = Mathf.Min(CountWords(lesson, playerLifeTags), MaxWordsPerSession),
        preloadedLesson = lesson
    };
    public static LessonEntry CreateLessonEntry(LessonData lesson, List<PlayerLifeTag> playerLifeTags) => new LessonEntry
    {
        Id = IdOfLesson(lesson),
        Title = lesson.title,
        WordCount = CountWords(lesson, playerLifeTags),
        IsFromPlayer = !lesson.IsGeneral(),
        customLesson = lesson
    };

    public static List<LessonEntry> ListLessonsAvailable(string playerId, List<PlayerLifeTag> playerLifeTags, PreloadedLessonCatalog catalog, CustomLessonStorageService lessonService)
    {
        var result = new List<LessonEntry>();

        if(!string.IsNullOrEmpty(playerId))
        {
            foreach(LessonData lesson in lessonService.GetLessonsOfPlayer(playerId))
            {
                if (lesson.words.Count > 0)
                    result.Add(CreateLessonEntry(lesson, playerLifeTags));
            }
        }

        foreach (LessonData lesson in lessonService.GetGeneralLessons())
            if (lesson.words.Count > 0)
                result.Add(CreateLessonEntry(lesson, playerLifeTags));

        if (catalog != null)
        {
            foreach(PreloadedLessonData lesson in catalog.lessons)
            {
                if (lesson != null && lesson.words.Count > 0)
                    result.Add(CreateLessonEntry(lesson, playerLifeTags));
            }
        }

        result.RemoveAll(entry => entry.WordCount == 0);

        return result;
    }
}
