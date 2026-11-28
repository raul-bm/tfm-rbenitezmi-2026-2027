using UnityEngine;

public class LessonSelectUI : MonoBehaviour
{
    [SerializeField] private PreloadedLessonCatalog catalog;
    [SerializeField] private CustomLessonStorageService storageService;
    [SerializeField] private Transform cardsContainer;
    [SerializeField] private LessonCardUI cardPrefab;

    private void OnEnable()
    {
        BuildCards();
    }

    private void BuildCards()
    {
        foreach(Transform child in cardsContainer)
            Destroy(child);

        /*foreach(PreloadedLessonData preloadedLesson in catalog.lessons)
        {
            if (preloadedLesson == null || preloadedLesson.words.Count == 0) continue;

            LessonCardUI card = Instantiate(cardPrefab, cardsContainer);
            card.Setup(preloadedLesson.title, $"{preloadedLesson.words.Count} palabras", () =>
            {
                GameSession.SelectPreloaded(preloadedLesson);
                SceneLoader.LoadGameplay();
            });
        }*/

        foreach(LessonData customLesson in storageService.LoadAll().lessons)
        {
            if (customLesson.words.Count == 0) continue;

            LessonCardUI card = Instantiate(cardPrefab, cardsContainer);
            card.Setup(customLesson.title, $"{customLesson.words.Count} palabras", () =>
            {
                GameSession.SelectCustom(customLesson);
                SceneLoader.LoadGameplay();
            });
        }
    }
}
