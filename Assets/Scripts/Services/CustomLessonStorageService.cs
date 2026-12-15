using System;
using System.Collections.Generic;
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

    public List<LessonData> GetGeneralLessons()
    {
        List<LessonData> result = new List<LessonData>();

        foreach(LessonData lesson in LoadAll().lessons)
        {
            if (string.IsNullOrEmpty(lesson.ownerPlayerId))
                result.Add(lesson);
        }

        return result;
    }

    public List<LessonData> GetLessonsOfPlayer(string playerId)
    {
        List<LessonData> result = new List<LessonData>();

        foreach(LessonData lesson in LoadAll().lessons)
        {
            if (lesson.ownerPlayerId == playerId)
                result.Add(lesson);
        }

        return result;
    }

    public LessonData CreateNewLesson(string ownerPlayerId)
    {
        LessonData lesson = new LessonData();
        lesson.id = Guid.NewGuid().ToString("N");
        lesson.title = "";

        if (ownerPlayerId == null)
            lesson.ownerPlayerId = "";
        else
            lesson.ownerPlayerId = ownerPlayerId;

        return lesson;
    }

    public void DeleteAllLessonsOfPlayer(string playerId)
    {
        LessonDatabase db = LoadAll();

        foreach(LessonData lesson in db.lessons)
        {
            if(lesson.ownerPlayerId == playerId)
            {
                string lessonFolder = Path.Combine(MediaRoot, lesson.id);
                if(Directory.Exists(lessonFolder))
                    Directory.Delete(lessonFolder, true);
            }
        }

        db.lessons.RemoveAll(l => l.ownerPlayerId == playerId);
        SaveAll(db);
    }

    public LessonData GetLesson(string lessonId)
    {
        foreach(LessonData lesson in LoadAll().lessons)
        {
            if (lesson.id == lessonId)
                return lesson;
        }

        return null;
    }
}
