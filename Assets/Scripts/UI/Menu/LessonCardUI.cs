using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LessonCardUI : MonoBehaviour
{
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text subtitleText;
    [SerializeField] private Button button;

    public void Setup(string title, string subtitle, Action onClick)
    {
        titleText.text = title;
        subtitleText.text = subtitle;

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => onClick?.Invoke());

        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
