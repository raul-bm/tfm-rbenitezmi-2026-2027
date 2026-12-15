using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class LetterSpace : MonoBehaviour, IDropHandler, IPointerClickHandler
{
    [SerializeField] private Image bgImage;
    [SerializeField] private Color hintColor = new Color(1f, 0.85f, 0.3f, 1f);

    public char letterAssociated { get; private set; }
    public int slotIndex { get; private set; }
    public bool isOccupied { get; set; }

    private Color normalColor;

    private void Awake()
    {
        if(bgImage == null) bgImage = GetComponent<Image>();
        normalColor = bgImage.color;
    }

    public void Init(char letter, int index)
    {
        letterAssociated = letter;
        slotIndex = index;
    }

    public void OnDrop(PointerEventData eventData)
    {
        LetterToDrag letter = eventData.pointerDrag != null ? eventData.pointerDrag.GetComponent<LetterToDrag>() : null;

        if (letter != null)
            GameManager.Instance.TryPlace(letter, this, LetterInputMethod.Drag);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        GameManager.Instance.TryPlaceSelected(this);
    }

    public void SetHint(bool value) => bgImage.color = value ? hintColor : normalColor;
}
