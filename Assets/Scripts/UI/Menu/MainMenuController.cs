using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private ScreenNavigator navigator;
    [SerializeField] private GameObject whoPlaysScreen;
    [SerializeField] private GameObject playerMenuScreen;
    [SerializeField] private GameObject lessonSelectScreen;

    private void Start()
    {
        MenuScreen startScreen = GameSession.MenuStartScreen;

        if (!GameSession.IsPlayerSelected())
            startScreen = MenuScreen.WhoPlays;

        if(startScreen == MenuScreen.WhoPlays)
        {
            navigator.ShowFirst(whoPlaysScreen);
        }
        else if(startScreen == MenuScreen.PlayerMenu)
        {
            navigator.ShowFirst(playerMenuScreen);
        }
        else
        {
            navigator.ShowFirst(playerMenuScreen);
            navigator.Push(lessonSelectScreen);
        }
    }

    public void OpenAdmin()
    {
        if (playerMenuScreen.activeSelf)
            GameSession.MenuStartScreen = MenuScreen.PlayerMenu;
        else
            GameSession.MenuStartScreen = MenuScreen.WhoPlays;

        SceneLoader.LoadAdmin();
    }
}
