using System;
using System.Collections.Generic;

[Serializable]
public class PlayerAlbum
{
    public List<AlbumLesson> lessons = new List<AlbumLesson>();
}

[Serializable]
public class AlbumLesson
{
    public string lessonId;
    public string title;
    public List<AlbumWord> words = new List<AlbumWord>();
}

[Serializable]
public class AlbumWord
{
    public string text;
    public string imageRoute = "";

    public bool HasImage()
    {
        return !string.IsNullOrEmpty(imageRoute);
    }
}
