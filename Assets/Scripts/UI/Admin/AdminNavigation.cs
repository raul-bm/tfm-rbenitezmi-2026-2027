using UnityEngine;
using UnityEngine.UI;

public class AdminNavigation : MonoBehaviour
{
    [SerializeField] private Button backToMenuButton;
    [SerializeField] private GameObject panelLessonList;
    [SerializeField] private GameObject panelLessonEditor;
    [SerializeField] private GameObject panelWordCreator;

    private void Awake()
    {
        backToMenuButton.onClick.AddListener(SceneLoader.LoadMainMenu);
    }

    private void Start()
    {
        panelLessonList.SetActive(true);
        panelLessonEditor.SetActive(false);
        panelWordCreator.SetActive(false);
    }
}
