using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LessonAdminRowView : MonoBehaviour
{
    [SerializeField] private Button rowButton;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text subtitleText;
    [SerializeField] private Button deleteButton;

    public void Setup(string title, int wordCount, Action onOpen, Action onDelete)
    {
        if (string.IsNullOrEmpty(title))
            titleText.text = "(Sin título)";
        else
            titleText.text = title;

        if (wordCount == 1)
            subtitleText.text = "1 palabra";
        else
            subtitleText.text = wordCount + " palabras";

        rowButton.onClick.RemoveAllListeners();
        deleteButton.onClick.RemoveAllListeners();
        rowButton.onClick.AddListener(() => onOpen());
        deleteButton.onClick.AddListener(() => onDelete());

        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
