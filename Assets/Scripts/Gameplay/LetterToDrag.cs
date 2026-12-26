using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]
public class LetterToDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
{
    [SerializeField] private TextMeshProUGUI letterText;
    [SerializeField] private float dragOffsetY = 60f;

    [Header("Colores")]
    [SerializeField] private Color normalColor;
    [SerializeField] private Color selectedColor;
    [SerializeField] private Color hintColor;
    [SerializeField] private Color lockedColor;



    public char letterAssociated {  get; private set; }
    public int letterIndex { get; private set; }
    public bool isLocked { get; private set; }
    public bool isDragging { get; private set; }

    private RectTransform rect;
    private CanvasGroup canvasGroup;
    private Image bgImage;
    private Canvas rootCanvas;
    private Transform dragLayer;

    private Transform homeParent;
    private Vector2 homePosition;

    private bool isSelected;
    private bool isHinted;
    private Coroutine shakeRoutine;

    private void Awake()
    {
        rect = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        bgImage = GetComponent<Image>();
        rootCanvas = GetComponentInParent<Canvas>().rootCanvas;
    }

    public void InitiateLetter(char letter, int index, Transform dragLayerTransform)
    {
        letterAssociated = letter;
        letterIndex = index;
        letterText.text = letterAssociated.ToString();
        dragLayer = dragLayerTransform;
    }

    public void SaveHomePosition()
    {
        homeParent = transform.parent;
        homePosition = rect.anchoredPosition;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (isLocked) return;
        GameManager.Instance.SelectLetter(this);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (isLocked) return;

        isDragging = true;
        GameManager.Instance.ClearSelection();
        GameManager.Instance.NotifyInteraction();

        canvasGroup.blocksRaycasts = false;
        transform.SetParent(dragLayer, true);
        transform.localScale = Vector3.one * 1.15f;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (isLocked) return;
        transform.position = eventData.position + new Vector2(0f, dragOffsetY * rootCanvas.scaleFactor);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        isDragging = false;
        if (isLocked) return;

        canvasGroup.blocksRaycasts = true;
        transform.localScale = Vector3.one;

        if (transform.parent == dragLayer)
            ReturnHome(false);
    }

    public void ReturnHome(bool shake)
    {
        transform.SetParent(homeParent, false);
        rect.anchoredPosition = homePosition;
        transform.localScale = Vector3.one;

        if(shake)
        {
            if (shakeRoutine != null) StopCoroutine(shakeRoutine);

            shakeRoutine = StartCoroutine(ShakeRoutine());
        }
    }

    public void LockInto(LetterSpace space)
    {
        isLocked = true;
        isSelected = false;
        isHinted = false;
        if (shakeRoutine != null) StopCoroutine(shakeRoutine);

        canvasGroup.blocksRaycasts = false;
        transform.SetParent(space.transform, false);
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        transform.localScale = Vector3.one;
        
        RefreshVisual();
    }

    public void AutoMoveTo(LetterSpace space, float duration, Action onArrived)
    {
        isLocked = true;
        canvasGroup.blocksRaycasts = false;
        transform.SetParent(dragLayer, true);
        StartCoroutine(TravelRoutine(space.transform, duration, onArrived));
    }

    public void SetSelected(bool value)
    {
        isSelected = value;
        transform.localScale = value ? Vector3.one * 1.1f : Vector3.one;
        RefreshVisual();
    }

    public void SetHint(bool value)
    {
        isHinted = value;
        RefreshVisual();
    }

    private void RefreshVisual()
    {
        if (isLocked)
        {
            bgImage.color = lockedColor;
            letterText.color = Color.white;
        }
        else if (isHinted)
            bgImage.color = hintColor;
        else if (isSelected)
            bgImage.color = selectedColor;
        else
            bgImage.color = normalColor;
    }

    private IEnumerator TravelRoutine(Transform target, float duration, Action onArrived)
    {
        Vector3 origin = transform.position;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float t = Mathf.SmoothStep(0f, 1f, elapsed / duration);
            transform.position = Vector3.Lerp(origin, target.position, t);
            elapsed += Time.deltaTime;
            yield return null;
        }

        onArrived?.Invoke();
    }

    private IEnumerator ShakeRoutine()
    {
        Vector2 basePos = rect.anchoredPosition;
        float elapsed = 0f;

        while (elapsed < 0.35f)
        {
            rect.anchoredPosition = basePos + new Vector2(Mathf.Sin(elapsed * 60f) * 12f, 0f);
            elapsed += Time.deltaTime;
            yield return null;
        }

        rect.anchoredPosition = basePos;
    }

    public void Completed()
    {
        StartCoroutine(CompletedRoutine());
    }

    private IEnumerator CompletedRoutine()
    {
        float duration = 0.4f;
        float elapsed = 0f;

        while(elapsed < duration)
        {
            float t = Mathf.SmoothStep(0f, 1f, elapsed / duration);
            transform.localScale = Vector3.one * Mathf.Lerp(1f, 1.15f, t);
            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localScale = Vector3.one * 1.15f;
    }
}
