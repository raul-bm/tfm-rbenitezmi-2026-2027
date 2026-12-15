using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AdminHomeScreen : MonoBehaviour
{
    [SerializeField] private PlayerStorageService playerService;
    [SerializeField] private ScreenNavigator navigator;
    [SerializeField] private ConfirmDialog confirmDialog;
    [SerializeField] private PlayerEditScreen playerEditScreen;
    [SerializeField] private PlayerProfileScreen playerProfileScreen;

    [SerializeField] private Button backButton;
    [SerializeField] private Button newPlayerButton;
    [SerializeField] private AdminRowView[] playerRows;
    [SerializeField] private Paginator paginator;
    [SerializeField] private GameObject hintMessage;
    [SerializeField] private GameObject emptyMessage;

    private List<PlayerProfile> players = new List<PlayerProfile>();

    private void Awake()
    {
        backButton.onClick.AddListener(SceneLoader.LoadMainMenu);
        newPlayerButton.onClick.AddListener(() => OpenPlayerEditor(null));
    }

    private void OnEnable()
    {
        LoadPlayers();
    }

    private void LoadPlayers()
    {
        players = playerService.GetAllPlayers();

        paginator.Setup(players.Count, playerRows.Length, ShowPage);
        ShowPage();

        bool isEmpty = players.Count == 0;

        if (emptyMessage != null)
            emptyMessage.SetActive(isEmpty);

        if (hintMessage != null)
            hintMessage.SetActive(!isEmpty);
    }

    private void ShowPage()
    {
        int firstIndex = paginator.GetFirstIndex();

        for (int i = 0; i < playerRows.Length; i++)
        {
            int index = firstIndex + i;

            if (index < players.Count)
            {
                PlayerProfile player = players[index];
                playerRows[i].Setup(
                    player.name,
                    playerService.LoadPhoto(player),
                    () => OpenProfile(player.id),
                    () => OpenPlayerEditor(player.id),
                    () => AskDeletePlayer(player),
                    player.id);
            }
            else
            {
                playerRows[i].Hide();
            }
        }
    }

    private void OpenProfile(string playerId)
    {
        playerProfileScreen.Open(playerId);
        navigator.Push(playerProfileScreen.gameObject);
    }

    // Si playerId es null, se está creando un nuevo jugador
    private void OpenPlayerEditor(string playerId)
    {
        playerEditScreen.Open(playerId);
        navigator.Push(playerEditScreen.gameObject);
    }

    private void AskDeletePlayer(PlayerProfile player)
    {
        string message = "¿Borrar a " + player.name + "? Se borrarán también su historial y sus lecciones. No se puede deshacer.";

        confirmDialog.Show(message, () =>
        {
            playerService.DeletePlayer(player.id);
            LoadPlayers();
        });
    }
}
