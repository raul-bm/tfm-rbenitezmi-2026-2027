using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LessonCatalog", menuName = "TFM/Catalogo de lecciones")]
public class PreloadedLessonCatalog : ScriptableObject
{
    public List<PreloadedLessonData> lessons = new List<PreloadedLessonData>();

    public Sprite FindImage(string lessonId, string wordText)
    {
        foreach(PreloadedLessonData lesson in lessons)
        {
            if (lesson == null || LessonEntry.IdOfLesson(lesson) != lessonId)
                continue;

            foreach(PreloadedWord word in lesson.words)
            {
                if (word.text.Trim().ToUpperInvariant() == wordText)
                    return word.image;
            }
        }

        return null;
    }
}
