using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private GameObject panelMain;
    [SerializeField] private GameObject panelLessonSelect;
    [SerializeField] private Button selectLessonButton;
    [SerializeField] private Button backButton;

    [Header("Lección aleatoria")]
    [SerializeField] private Button randomLessonButton;
    [SerializeField] private PreloadedLessonCatalog catalog;
    [SerializeField] private CustomLessonStorageService storageService;

    private void Awake()
    {
        randomLessonButton.onClick.AddListener(PlayRandomLesson);
        selectLessonButton.onClick.AddListener(ShowLessonSelect);
        backButton.onClick.AddListener(ShowMain);
    }

    private void Start()
    {
        if(GameSession.OpenLessonSelectOnMenu)
        {
            GameSession.OpenLessonSelectOnMenu = false;
            ShowLessonSelect();
        }
        else
        {
            ShowMain();
        }
    }

    public void ShowMain()
    {
        panelMain.SetActive(true);
        panelLessonSelect.SetActive(false);
    }

    public void ShowLessonSelect()
    {
        panelMain.SetActive(false);
        panelLessonSelect.SetActive(true);
    }

    public void OpenAdmin() => SceneLoader.LoadAdmin();

    private void PlayRandomLesson()
    {
        List<Action> candidates = new List<Action>();

        /*foreach(PreloadedLessonData lesson in catalog.lessons)
        {
            if (lesson != null && lesson.words.Count > 0 && lesson != GameSession.LastLesson)
                candidates.Add(() => GameSession.SelectPreloaded(lesson));
        }*/

        foreach(LessonData lesson in storageService.LoadAll().lessons)
        {
            if (lesson.words.Count > 0 && lesson != GameSession.LastLesson)
                candidates.Add(() => GameSession.SelectCustom(lesson));
        }

        if (candidates.Count == 0)
        {
            if(GameSession.LastLesson != null)
            {
                if (GameSession.LastLesson is PreloadedLessonData p) GameSession.SelectPreloaded(p);
                else if (GameSession.LastLesson is LessonData d) GameSession.SelectCustom(d);

                SceneLoader.LoadGameplay();
            }

            return;
        }

        candidates[UnityEngine.Random.Range(0, candidates.Count)].Invoke();
        SceneLoader.LoadGameplay();
    }
}
