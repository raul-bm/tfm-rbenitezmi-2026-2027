using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Tabs : MonoBehaviour
{
    [SerializeField] private Button[] tabButtons;
    [SerializeField] private GameObject[] tabPanels;

    [SerializeField] private Color activeColor = new Color32(74, 74, 74, 255);
    [SerializeField] private Color inactiveColor = new Color32(217, 217, 217, 255);

    private int currentTab = 0;

    private void Awake()
    {
        for (int i = 0; i < tabButtons.Length; i++)
        {
            int index = i;
            tabButtons[i].onClick.AddListener(() => SelectTab(index));
        }
    }

    private void OnEnable()
    {
        SelectTab(currentTab);
    }

    public void SelectTab(int index)
    {
        currentTab = index;

        for (int i = 0; i < tabPanels.Length; i++)
        {
            bool isActive = (i == index);

            tabPanels[i].SetActive(isActive);
            tabButtons[i].interactable = !isActive;
            tabButtons[i].image.color = isActive ? activeColor : inactiveColor;

            TMP_Text label = tabButtons[i].GetComponentInChildren<TMP_Text>();
            label.color = isActive ? Color.white : Color.black;
            label.fontStyle = isActive ? FontStyles.Bold : FontStyles.Normal;
        }
    }

    public void GoToFirstTab()
    {
        currentTab = 0;
    }
}
