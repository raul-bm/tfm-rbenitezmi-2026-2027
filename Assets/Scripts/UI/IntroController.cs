using System.Collections;
using UnityEngine;

public class IntroController : MonoBehaviour
{
    [SerializeField] private float introSeconds = 5f;

    private IEnumerator Start()
    {
        yield return new WaitForSeconds(introSeconds);
        SceneLoader.LoadMainMenu();
    }
}
