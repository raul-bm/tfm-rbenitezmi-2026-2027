using System;
using System.IO;
using UnityEngine;

public static class AlbumStorageService
{
    private const string AlbumsFolder = "Albums";

    private static string GetPlayerFolder(string playerId)
    {
        return Path.Combine(Application.persistentDataPath, AlbumsFolder, playerId);
    }

    private static string GetAlbumPath(string playerId)
    {
        return Path.Combine(GetPlayerFolder(playerId), "album.json");
    }

    public static PlayerAlbum LoadAlbum(string playerId)
    {
        if (string.IsNullOrEmpty(playerId) || !File.Exists(GetAlbumPath(playerId)))
            return new PlayerAlbum();

        string json = File.ReadAllText(GetAlbumPath(playerId));
        return JsonUtility.FromJson<PlayerAlbum>(json) ?? new PlayerAlbum();
    }

    private static void SaveAlbum(string playerId, PlayerAlbum album)
    {
        Directory.CreateDirectory(GetPlayerFolder(playerId));
        File.WriteAllText(GetAlbumPath(playerId), JsonUtility.ToJson(album, true));
    }

    public static void AddCompletedWord(string playerId, string wordText)
    {
        if (string.IsNullOrEmpty(playerId) || string.IsNullOrEmpty(GameSession.CurrentLessonId))
            return;

        PlayerAlbum album = LoadAlbum(playerId);
        AlbumLesson lesson = album.lessons.Find(l => l.lessonId == GameSession.CurrentLessonId);

        if(lesson == null)
        {
            lesson = new AlbumLesson();
            lesson.lessonId = GameSession.CurrentLessonId;
        }
        else
        {
            album.lessons.Remove(lesson);
        }

        // Esto sirve para poner la última lección jugada la primera en la lista
        album.lessons.Insert(0, lesson);

        lesson.title = GameSession.CurrentLessonTitle;

        AlbumWord word = lesson.words.Find(w => w.text == wordText);

        if(word == null)
        {
            word = new AlbumWord();
            word.text = wordText;
            lesson.words.Add(word);
        }

        if (GameSession.CustomLesson != null)
            CopyImage(playerId, word);

        SaveAlbum(playerId, album);
    }

    private static void CopyImage(string playerId, AlbumWord word)
    {
        WordItemData original = GameSession.CustomLesson.words.Find(w => w.text.Trim().ToUpperInvariant() == word.text);

        if (original == null || string.IsNullOrEmpty(original.imageRoute))
            return;

        string source = Path.Combine(Application.persistentDataPath, original.imageRoute);
        if (!File.Exists(source))
            return;

        if (!word.HasImage())
            word.imageRoute = Path.Combine(AlbumsFolder, playerId, Guid.NewGuid().ToString("N") + ".jpg");

        Directory.CreateDirectory(GetPlayerFolder(playerId));
        File.Copy(source, Path.Combine(Application.persistentDataPath, word.imageRoute), true);
    }

    public static void DeleteAlbum(string playerId)
    {
        if (string.IsNullOrEmpty(playerId))
            return;

        string folder = GetPlayerFolder(playerId);
        if(Directory.Exists(folder))
            Directory.Delete(folder, true);
    }
}
