using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ButtonSound : MonoBehaviour, IPointerDownHandler, IPointerClickHandler
{
    private Button button;
    private bool wasInteractable;

    private void Awake()
    {
        button = GetComponent<Button>();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        wasInteractable = button.IsInteractable();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (!wasInteractable)
            return;

        if (AudioService.Instance != null)
            AudioService.Instance.Play(SoundEffects.Button);
    }
}
