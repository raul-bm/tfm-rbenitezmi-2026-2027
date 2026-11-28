using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AdminGateController : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private float holdDuration = 2.5f;
    public UnityEvent onAdminUnlocked;

    private bool isHolding;
    private float timer;

    private void Update()
    {
        if (!isHolding)
            return;

        timer += Time.deltaTime;
        if(timer >= holdDuration)
        {
            isHolding = false;
            timer = 0f;
            onAdminUnlocked?.Invoke();
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        isHolding = true;
        timer = 0f;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isHolding = false;
        timer = 0f;
    }
}
