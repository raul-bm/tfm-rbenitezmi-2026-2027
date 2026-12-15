using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AdminRowView : MonoBehaviour
{
    [SerializeField] private Button rowButton;
    [SerializeField] private Image image;
    [SerializeField] private TMP_Text viewText;
    [SerializeField] private Button editButton;
    [SerializeField] private Button deleteButton;
    [SerializeField] private AspectRatioFitter photoFitter;
    [SerializeField] private Image photoFrame;
    [SerializeField] private TMP_Text initialText;

    private Sprite loadedImage;

    public void Setup(string text, Sprite sprite, Action onOpen, Action onEdit, Action onDelete, string playerId = null)
    {
        ReleaseImage();
        loadedImage = sprite;

        viewText.text = text;

        bool hasImage = sprite != null;

        image.gameObject.SetActive(hasImage);

        if(hasImage)
        {
            image.sprite = sprite;
            UpdateAspect(photoFitter, sprite);
        }

        if(initialText != null)
        {
            initialText.gameObject.SetActive(!hasImage);
            initialText.text = PlayerColors.GetInitialFromName(text);
        }

        if(photoFrame != null && playerId != null)
            photoFrame.color = PlayerColors.GetColorFromId(playerId);

        rowButton.onClick.RemoveAllListeners();
        editButton.onClick.RemoveAllListeners();
        deleteButton.onClick.RemoveAllListeners();

        rowButton.onClick.AddListener(() => onOpen());
        editButton.onClick.AddListener(() => onEdit());
        deleteButton.onClick.AddListener(() => onDelete());

        gameObject.SetActive(true);
    }

    public void Hide()
    {
        ReleaseImage();
        gameObject.SetActive(false);
    }

    private void ReleaseImage()
    {
        if (loadedImage == null)
            return;

        Destroy(loadedImage.texture);
        Destroy(loadedImage);
        loadedImage = null;
    }

    private void OnDestroy()
    {
        ReleaseImage();
    }

    private void UpdateAspect(AspectRatioFitter fitter, Sprite sprite)
    {
        if (fitter == null || sprite == null)
            return;

        fitter.aspectRatio = sprite.rect.width / sprite.rect.height;
    }
}