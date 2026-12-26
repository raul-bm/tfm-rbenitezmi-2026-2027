using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LessonCompleteUI : MonoBehaviour
{
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private Button anotherLessonButton;
    [SerializeField] private Button menuButton;
    [SerializeField] private PlayerStorageService playerService;
    [SerializeField] private HistoryStorageService historyService;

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

    public void Show()
    {
        messageText.text = GetMessage();
        transform.SetAsLastSibling();
        gameObject.SetActive(true);
    }

    private string GetMessage()
    {
        PlayerProfile player = playerService.GetPlayer(GameSession.CurrentPlayerId);

        if (player == null)
            return "¡Muy bien!\nHas completado todas las palabras.";

        return SessionMessageService.CreateMessage(player.name, historyService.GetSessions(player.id));
    }
}