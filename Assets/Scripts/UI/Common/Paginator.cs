using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Paginator : MonoBehaviour
{
    [SerializeField] private Button prevButton;
    [SerializeField] private Button nextButton;
    [SerializeField] private Image prevImageButton;
    [SerializeField] private Image nextImageButton;
    [SerializeField] private TMP_Text pageText;

    private int currentPage = 0;
    private int pageCount = 1;
    private int itemsPerPage = 1;
    private Action onPageChanged;

    private void Awake()
    {
        prevButton.onClick.AddListener(PreviousPage);
        nextButton.onClick.AddListener(NextPage);
    }

    public void Setup(int itemCount, int perPage, Action onChanged)
    {
        itemsPerPage = perPage;
        onPageChanged = onChanged;

        pageCount = Mathf.CeilToInt(itemCount / (float)itemsPerPage);

        if (pageCount < 1)
            pageCount = 1;

        if(currentPage > pageCount - 1)
            currentPage = pageCount - 1;

        UpdateButtons();
    }

    public void GoToFirstPage()
    {
        currentPage = 0;
    }

    public int GetFirstIndex()
    {
        return currentPage * itemsPerPage;
    }

    public void PreviousPage()
    {
        if (currentPage == 0)
            return;

        currentPage--;
        UpdateButtons();
        onPageChanged?.Invoke();
    }

    public void NextPage()
    {
        if (currentPage >= pageCount - 1)
            return;

        currentPage++;
        UpdateButtons();
        onPageChanged?.Invoke();
    }

    private void UpdateButtons()
    {
        bool moreThanOnePage = pageCount > 1;

        prevButton.gameObject.SetActive(moreThanOnePage);
        nextButton.gameObject.SetActive(moreThanOnePage);

        if(pageText != null)
        {
            pageText.gameObject.SetActive(moreThanOnePage);
            pageText.text = "Página " + (currentPage + 1) + " de " + pageCount;
        }

        SetButtonEnabled(prevButton, prevImageButton, currentPage > 0);
        SetButtonEnabled(nextButton, nextImageButton, currentPage < pageCount - 1);
    }

    private void SetButtonEnabled(Button button, Image image, bool enabled)
    {
        button.interactable = enabled;

        TMP_Text label = button.GetComponentInChildren<TMP_Text>();
        if (label != null)
            label.alpha = enabled ? 1f : 0.4f;

        Color colorButton = button.GetComponent<Image>().color;
        colorButton.a = enabled ? 1f : 0.4f;
        button.GetComponent<Image>().color = colorButton;

        if(image != null)
        {
            Color colorImage = image.color;
            colorImage.a = enabled ? 1f : 0.4f;
            image.color = colorImage;
        }
    }
}
