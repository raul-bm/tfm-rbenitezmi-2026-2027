using System.Collections.Generic;
using UnityEngine;

public class ScreenNavigator : MonoBehaviour
{
    [SerializeField] private GameObject[] allScreens;
    [SerializeField] private GameObject firstScreen;

    private Stack<GameObject> history = new Stack<GameObject>();
    private GameObject currentScreen;

    private void Awake()
    {
        foreach (GameObject screen in allScreens)
        {
            screen.SetActive(false);
        }
    }

    private void Start()
    {
        if (firstScreen != null)
            ShowFirst(firstScreen);
    }

    public void ShowFirst(GameObject screen)
    {
        history.Clear();

        if(currentScreen != null)
            currentScreen.SetActive(false);

        currentScreen = screen;
        currentScreen.SetActive(true);
    }

    public void Push(GameObject screen)
    {
        if(currentScreen != null)
        {
            history.Push(currentScreen);
            currentScreen.SetActive(false);
        }

        currentScreen = screen;
        currentScreen.SetActive(true);
    }

    public void Pop()
    {
        if (history.Count == 0)
            return;

        currentScreen.SetActive(false);
        currentScreen = history.Pop();
        currentScreen.SetActive(true);
    }

    public bool CanGoBack()
    {
        return history.Count > 0;
    }
}