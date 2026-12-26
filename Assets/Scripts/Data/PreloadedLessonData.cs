using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class PreloadedWord
{
    public string text;
    public Sprite image;
    public AudioClip audio;
    public List<PlayerLifeTag> playerLifeTags = new List<PlayerLifeTag>();
}

[CreateAssetMenu(fileName = "Lesson_", menuName = "TFM/Leccion Precargada")]
public class PreloadedLessonData : ScriptableObject
{
    public string title;
    public List<PreloadedWord> words = new List<PreloadedWord>();
}
