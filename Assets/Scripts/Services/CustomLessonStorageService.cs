using System.IO;
using UnityEngine;

public class CustomLessonStorageService : MonoBehaviour
{
    private string DbPath => Path.Combine(Application.persistentDataPath, "custom_lessons.json");
    private string MediaRoot => Path.Combine(Application.persistentDataPath, "CustomLessons");

    public LessonDatabase LoadAll()
    {
        if (!File.Exists(DbPath))
            return new LessonDatabase();

        string json = File.ReadAllText(DbPath);
        return JsonUtility.FromJson<LessonDatabase>(json) ?? new LessonDatabase();
    }

    public void SaveAll(LessonDatabase db)
    {
        string json = JsonUtility.ToJson(db, true);
        File.WriteAllText(DbPath, json);
    }

    public void SaveOrUpdateLesson(LessonData lesson)
    {
        LessonDatabase db = LoadAll();
        int index = db.lessons.FindIndex(l => l.id == lesson.id);

        if (index >= 0)
            db.lessons[index] = lesson;
        else
            db.lessons.Add(lesson);

        SaveAll(db);
    }

    public void DeleteLesson(string lessonId)
    {
        LessonDatabase db = LoadAll();
        db.lessons.RemoveAll(l => l.id == lessonId);
        SaveAll(db);

        string lessonFolder = Path.Combine(MediaRoot, lessonId);
        if(Directory.Exists(lessonFolder))
            Directory.Delete(lessonFolder, true);
    }

    public void DeleteWordFiles(WordItemData word)
    {
        DeleteRelativeFile(word.imageRoute);
        DeleteRelativeFile(word.audioRoute);
    }

    private void DeleteRelativeFile(string relativePath)
    {
        if (string.IsNullOrEmpty(relativePath)) return;
        string fullPath = Path.Combine(Application.persistentDataPath, relativePath);
        if(File.Exists(fullPath))
            File.Delete(fullPath);
    }

    public string SaveImageFile(string lessonId, string wordId, Texture2D texture)
    {
        string folder = Path.Combine(MediaRoot, lessonId);
        Directory.CreateDirectory(folder);

        string relativePath = Path.Combine("CustomLessons", lessonId, $"{wordId}.jpg");
        string fullPath = Path.Combine(Application.persistentDataPath, relativePath);

        File.WriteAllBytes(fullPath, texture.EncodeToJPG(85));
        return relativePath;
    }

    public string SaveAudioFile(string lessonId, string wordId, AudioClip clip)
    {
        string folder = Path.Combine(MediaRoot, lessonId);
        Directory.CreateDirectory(folder);

        string relativePath = Path.Combine("CustomLessons", lessonId, $"{wordId}.wav");
        string fullPath = Path.Combine(Application.persistentDataPath, relativePath);

        File.WriteAllBytes(fullPath, WavUtility.FromAudioClip(clip));
        return relativePath;
    }
}
