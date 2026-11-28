using System;
using UnityEngine;

public class ImagePickerService : MonoBehaviour
{
    [SerializeField] private int maxImageSize = 1024;

    public void PickFromGallery(Action<Texture2D> onImageSelected)
    {
        NativeGallery.GetImageFromGallery((path) =>
        {
            if (string.IsNullOrEmpty(path))
                return;

            Texture2D texture = NativeGallery.LoadImageAtPath(path, maxImageSize, markTextureNonReadable: false);

            if (texture != null)
                onImageSelected?.Invoke(texture);
        }, "Selecciona una imagen para la palabra", "image/*");
    }

    public void CaptureFromCamera(Action<Texture2D> onImageCaptured)
    {
        NativeCamera.TakePicture((path) =>
        {
            if (string.IsNullOrEmpty(path))
                return;

            Texture2D texture = NativeCamera.LoadImageAtPath(path, maxImageSize, markTextureNonReadable: false);

            if (texture != null)
                onImageCaptured?.Invoke(texture);
        }, maxImageSize);
    }
}
