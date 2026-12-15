using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SessionRowView : MonoBehaviour
{
    [SerializeField] private Button rowButton;
    [SerializeField] private TMP_Text numberText;
    [SerializeField] private TMP_Text dateText;
    [SerializeField] private TMP_Text lessonText;

    public void Setup(SessionRecord session, Action onClick)
    {
        numberText.text = "Partida " + session.number;
        dateText.text = session.StartDate.ToString("dd/MM/yy - HH:mm");
        lessonText.text = "Lección: " + session.lessonTitle;

        rowButton.onClick.RemoveAllListeners();
        rowButton.onClick.AddListener(() => onClick());

        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
