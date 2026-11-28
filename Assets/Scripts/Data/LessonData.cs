using System;
using System.Collections.Generic;

[Serializable]
public class WordItemData
{
    public string id;
    public string text;
    public string imageRoute;
    public string audioRoute;
}

[Serializable]
public class LessonData
{
    public string id;
    public string title;
    public bool isPersonalized;
    public List<WordItemData> words = new List<WordItemData>();
}

[Serializable]
public class LessonDatabase
{
    public List<LessonData> lessons = new List<LessonData>();
}