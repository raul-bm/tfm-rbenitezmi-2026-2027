using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerCardView : MonoBehaviour
{
    [SerializeField] private Image photoImage;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private Button button;
    [SerializeField] private Sprite defaultPhoto;

    private Sprite loadedPhoto;

    public void Setup(string playerName, Sprite photo, Action onClick)
    {
        ReleasePhoto();
        loadedPhoto = photo;

        nameText.text = playerName;
        photoImage.sprite = photo != null ? photo : defaultPhoto;

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => onClick());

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
}
