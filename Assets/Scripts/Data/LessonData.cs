using System;
using System.Collections.Generic;

[Serializable]
public class WordItemData
{
    public string id;
    public string text;
    public string imageRoute;
    public string audioRoute;
    public List<PlayerLifeTag> playerLifeTags = new List<PlayerLifeTag>();
}

[Serializable]
public class LessonData
{
    public string id;
    public string title;
    public string ownerPlayerId = "";
    public List<WordItemData> words = new List<WordItemData>();

    public bool IsGeneral()
    {
        return string.IsNullOrEmpty(ownerPlayerId);
    }
}

[Serializable]
public class LessonDatabase
{
    public List<LessonData> lessons = new List<LessonData>();
}