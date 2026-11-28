using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LessonMediaCache : MonoBehaviour
{
    private readonly Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();
    private readonly Dictionary<string, AudioClip> audios = new Dictionary<string, AudioClip>();

    public IEnumerator PreloadLesson(LessonData lesson, System.Action onReady)
    {
        ClearCache();

        if (!lesson.isPersonalized)
        {
            onReady?.Invoke();
            yield break;
        }

        foreach (WordItemData word in lesson.words)
        {
            Sprite sprite = RuntimeMediaLoader.LoadSprite(word.imageRoute);
            if (sprite != null)
                sprites[word.id] = sprite;

            yield return RuntimeMediaLoader.LoadAudioClip(word.audioRoute, clip =>
            {
                if (clip != null)
                    audios[word.id] = clip;
            });
        }

        onReady?.Invoke();
    }

    public Sprite GetSprite(string wordId) => sprites.GetValueOrDefault(wordId);
    public AudioClip GetAudio(string wordId) => audios.GetValueOrDefault(wordId);

    public void ClearCache()
    {
        foreach (Sprite sprite in sprites.Values)
        {
            if (sprite != null)
            {
                if (sprite.texture != null) Destroy(sprite.texture);
                Destroy(sprite);
            }
        }
        sprites.Clear();

        foreach (AudioClip clip in audios.Values)
        {
            if (clip != null) Destroy(clip);
        }
        audios.Clear();
    }

    private void OnDestroy() => ClearCache();
}