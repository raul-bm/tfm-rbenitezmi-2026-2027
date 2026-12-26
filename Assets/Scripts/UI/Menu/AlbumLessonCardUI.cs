using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AlbumLessonCardUI : MonoBehaviour
{
    [SerializeField] private AlbumPhotoView[] photos;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private Button button;

    public void Setup(AlbumLesson lesson, PreloadedLessonCatalog catalog, Action onClick)
    {
        titleText.text = lesson.title;

        for(int i = 0; i < photos.Length; i++)
        {
            if (i < lesson.words.Count)
                photos[i].Show(lesson.lessonId, lesson.words[i], catalog);
            else
                photos[i].Hide();
        }

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => onClick?.Invoke());
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
