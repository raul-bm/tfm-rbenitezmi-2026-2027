using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LessonRowUI : MonoBehaviour
{
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private Button editButton;
    [SerializeField] private Button deleteButton;

    public void Setup(string title, Action onEdit, Action onDelete)
    {
        titleText.text = title;
        editButton.onClick.AddListener(() => onEdit?.Invoke());
        deleteButton.onClick.AddListener(() => onDelete?.Invoke());
    }
}
