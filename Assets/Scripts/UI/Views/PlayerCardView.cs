using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerCardView : MonoBehaviour
{
    [SerializeField] private Image photoImage;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private Button button;
    [SerializeField] private AspectRatioFitter photoFitter;
    [SerializeField] private Image photoFrame;
    [SerializeField] private TMP_Text initialText;

    private Sprite loadedPhoto;

    public void Setup(string playerId, string playerName, Sprite photo, Action onClick)
    {
        ReleasePhoto();
        loadedPhoto = photo;

        nameText.text = playerName;

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => onClick());

        bool hasPhoto = photo != null;

        photoImage.gameObject.SetActive(hasPhoto);
        initialText.gameObject.SetActive(!hasPhoto);

        if(hasPhoto)
        {
            photoImage.sprite = photo;
            photoFrame.color = Color.white;
            UpdateAspect(photoFitter, photoImage.sprite);
        }
        else
        {
            photoFrame.color = PlayerColors.GetColorFromId(playerId);
            initialText.text = PlayerColors.GetInitialFromName(playerName);
        }

            gameObject.SetActive(true);
    }

    public void Hide()
    {
        ReleasePhoto();
        gameObject.SetActive(false);
    }

    private void ReleasePhoto()
    {
        if (loadedPhoto == null)
            return;

        Destroy(loadedPhoto.texture);
        Destroy(loadedPhoto);
        loadedPhoto = null;
    }

    private void OnDestroy()
    {
        ReleasePhoto();
    }

    private void UpdateAspect(AspectRatioFitter fitter, Sprite sprite)
    {
        if (fitter == null || sprite == null)
            return;

        fitter.aspectRatio = sprite.rect.width / sprite.rect.height;
    }
}
