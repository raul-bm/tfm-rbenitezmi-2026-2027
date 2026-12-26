using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AlbumWordCardUI : MonoBehaviour
{
    [SerializeField] private AlbumPhotoView photo;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private Button button;

    public void Setup(string lessonId, AlbumWord word, PreloadedLessonCatalog catalog, Action<Sprite> onZoom)
    {
        nameText.text = word.text;
        photo.Show(lessonId, word, catalog);

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => onZoom?.Invoke(photo.CurrentSprite));

        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
