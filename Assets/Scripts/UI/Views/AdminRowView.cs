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
    [SerializeField] private Sprite defaultImage;

    private Sprite loadedImage;

    public void Setup(string text, Sprite sprite, Action onOpen, Action onEdit, Action onDelete)
    {
        ReleaseImage();
        loadedImage = sprite;

        viewText.text = text;
        image.sprite = sprite != null ? sprite : defaultImage;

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
}