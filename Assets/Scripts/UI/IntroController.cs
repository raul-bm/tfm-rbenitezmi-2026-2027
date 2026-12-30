using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class IntroController : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private float introSeconds = 5f;

    private bool isAlreadyLeaving = false;

    private IEnumerator Start()
    {
        yield return new WaitForSeconds(introSeconds);
        GoToMainMenu();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        GoToMainMenu();
    }

    private void GoToMainMenu()
    {
        if (isAlreadyLeaving)
            return;

        isAlreadyLeaving = true;
        SceneLoader.LoadMainMenu();
    }
}
