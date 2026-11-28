using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ConfirmDialog : MonoBehaviour
{
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private Button yesButton;
    [SerializeField] private Button noButton;

    public void Show(string message, Action onYes)
    {
        messageText.text = message;

        yesButton.onClick.RemoveAllListeners();
        noButton.onClick.RemoveAllListeners();

        yesButton.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
            onYes?.Invoke();
        });
        noButton.onClick.AddListener(() => gameObject.SetActive(false));

        transform.SetAsLastSibling();
        gameObject.SetActive(true);
    }
}
