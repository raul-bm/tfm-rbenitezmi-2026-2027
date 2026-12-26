using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerMenuScreen : MonoBehaviour
{
    [SerializeField] private PlayerStorageService playerService;
    [SerializeField] private CustomLessonStorageService lessonService;
    [SerializeField] private PreloadedLessonCatalog catalog;
    [SerializeField] private ScreenNavigator navigator;
    [SerializeField] private GameObject whoPlaysScreen;
    [SerializeField] private GameObject lessonSelectScreen;

    [SerializeField] private TMP_Text titleText;
    [SerializeField] private Button playRandomButton;
    [SerializeField] private Button selectLessonButton;
    [SerializeField] private Button changePlayerButton;

    [SerializeField] private Button albumButton;
    [SerializeField] private AlbumLessonsScreen albumScreen;

    private void Awake()
    {
        playRandomButton.onClick.AddListener(PlayRandomLesson);
        selectLessonButton.onClick.AddListener(() => navigator.Push(lessonSelectScreen));
        changePlayerButton.onClick.AddListener(ChangePlayer);
        albumButton.onClick.AddListener(OpenAlbum);
    }

    private void OnEnable()
    {
        PlayerProfile player = playerService.GetPlayer(GameSession.CurrentPlayerId);

        if (player == null)
        {
            ChangePlayer();
            return;
        }

        titleText.text = "Hola, " + player.name;
    }

    private void PlayRandomLesson()
    {
        List<PlayerLifeTag> playerLifeTags = playerService.GetPlayerLifeTags(GameSession.CurrentPlayerId);
        List<LessonEntry> lessons = LessonEntry.ListLessonsAvailable(GameSession.CurrentPlayerId, playerLifeTags, catalog, lessonService);

        if (lessons.Count == 0)
            return;

        List<LessonEntry> lessonsWithoutLastPlayed = new List<LessonEntry>();

        foreach(LessonEntry lesson in lessons)
        {
            if(lesson.Id != GameSession.LastLessonId)
                lessonsWithoutLastPlayed.Add(lesson);
        }

        if (lessonsWithoutLastPlayed.Count == 0)
            lessonsWithoutLastPlayed = lessons;

        LessonEntry chosen = lessonsWithoutLastPlayed[Random.Range(0, lessonsWithoutLastPlayed.Count)];
        chosen.SelectForSession();

        GameSession.MenuStartScreen = MenuScreen.PlayerMenu;
        SceneLoader.LoadGameplay();
    }

    private void ChangePlayer()
    {
        GameSession.ClearPlayer();
        navigator.ShowFirst(whoPlaysScreen);
    }

    private void OpenAlbum()
    {
        albumScreen.Open();
        navigator.Push(albumScreen.gameObject);
    }
}
