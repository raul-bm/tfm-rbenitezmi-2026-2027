using UnityEngine;

public class PlayableWord
{
    public readonly string text;
    public readonly Sprite image;
    public readonly AudioClip audio;

    public PlayableWord(string text, Sprite image, AudioClip audio)
    {
        this.text = (text ?? string.Empty).Trim().ToUpperInvariant();
        this.image = image;
        this.audio = audio;
    }
}
