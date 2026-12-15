using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ActionRowView : MonoBehaviour
{
    [SerializeField] private Image background;
    [SerializeField] private TMP_Text text;
    [SerializeField] private Color headerColor = new Color32(179, 179, 179, 255);
    [SerializeField] private Color actionColor = new Color32(217, 217, 217, 255);

    public void Setup(string actionContent, bool isHeader)
    {
        text.text = actionContent;
        text.fontStyle = isHeader ? FontStyles.Bold : FontStyles.Normal;
        background.color = isHeader ? headerColor : actionColor;
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
