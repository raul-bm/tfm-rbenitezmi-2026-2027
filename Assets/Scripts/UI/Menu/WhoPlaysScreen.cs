using System.Collections.Generic;
using UnityEngine;

public class WhoPlaysScreen : MonoBehaviour
{
    [SerializeField] private PlayerStorageService playerService;
    [SerializeField] private ScreenNavigator navigator;
    [SerializeField] private GameObject playerMenuScreen;
    [SerializeField] private PlayerCardView[] cards;
    [SerializeField] private Paginator paginator;
    [SerializeField] private GameObject emptyMessage;

    private List<PlayerProfile> players = new List<PlayerProfile>();

    private void OnEnable()
    {
        playerService.CreateDefaultPlayer();

        players = playerService.GetAllPlayers();

        paginator.Setup(players.Count, cards.Length, ShowPage);
        ShowPage();

        if (emptyMessage != null)
            emptyMessage.SetActive(players.Count == 0);
    }

    private void ShowPage()
    {
        int startIndex = paginator.GetFirstIndex();

        for(int i = 0; i < cards.Length; i++)
        {
            int index = startIndex + i;

            if (index < players.Count)
            {
                PlayerProfile player = players[index];
                cards[i].Setup(player.id, player.name, playerService.LoadPhoto(player), () => SelectPlayer(player));
            }
            else
            {
                cards[i].Hide();
            }
        }
    }

    private void SelectPlayer(PlayerProfile player)
    {
        GameSession.SelectPlayer(player.id);
        navigator.Push(playerMenuScreen);
    }
}
