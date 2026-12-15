using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LessonCompleteUI : MonoBehaviour
{
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private Button anotherLessonButton;
    [SerializeField] private Button menuButton;

    private void Awake()
    {
        anotherLessonButton.onClick.AddListener(() =>
        {
            GameSession.MenuStartScreen = MenuScreen.LessonSelect;
            SceneLoader.LoadMainMenu();
        });
        menuButton.onClick.AddListener(() =>
        {
            GameSession.MenuStartScreen = MenuScreen.PlayerMenu;
            SceneLoader.LoadMainMenu();
        });
    }

    public void Show(int wordsCompleted)
    {
        messageText.text = $"¡Muy bien!\nHas completado {wordsCompleted} palabras.";
        transform.SetAsLastSibling();
        gameObject.SetActive(true);
    }
}