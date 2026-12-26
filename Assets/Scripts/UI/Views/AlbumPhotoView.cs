using UnityEngine;
using UnityEngine.UI;

public class AlbumPhotoView : MonoBehaviour
{
    [SerializeField] private Image photoImage;
    [SerializeField] private AspectRatioFitter photoFitter;

    private Sprite loadedPhoto;
    public Sprite CurrentSprite => photoImage.sprite;

    public void Show(string lessonId, AlbumWord word, PreloadedLessonCatalog catalog)
    {
        ReleasePhoto();
        Sprite sprite;

        if (word.HasImage())
        {
            loadedPhoto = RuntimeMediaLoader.LoadSprite(word.imageRoute);
            sprite = loadedPhoto;
        }
        else
        {
            sprite = catalog.FindImage(lessonId, word.text);
        }

        photoImage.sprite = sprite;
        photoImage.enabled = sprite != null;

        if(sprite != null)
            photoFitter.aspectRatio = sprite.rect.width / sprite.rect.height;

        gameObject.SetActive(true);
    }

    private void ReleasePhoto()
    {
        if (loadedPhoto == null)
            return;

        photoImage.sprite = null;
        Destroy(loadedPhoto.texture);
        Destroy(loadedPhoto);
        loadedPhoto = null;
    }

    public void Hide()
    {
        ReleasePhoto();
        gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        ReleasePhoto();
    }
}
