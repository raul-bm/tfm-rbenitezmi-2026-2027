using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerEditScreen : MonoBehaviour
{
    [SerializeField] private PlayerStorageService playerService;
    [SerializeField] private ImagePickerService imagePicker;
    [SerializeField] private ScreenNavigator navigator;
    [SerializeField] private ConfirmDialog confirmDialog;

    [SerializeField] private TMP_InputField nameField;
    [SerializeField] private Image photoImage;
    [SerializeField] private AspectRatioFitter photoFitter;
    [SerializeField] private Button fromGalleryButton;
    [SerializeField] private Button cameraButton;
    [SerializeField] private Button saveButton;
    [SerializeField] private Button cancelButton;

    [SerializeField] private PlayerLifeTagToggles playerLifeTagToggles;

    private PlayerProfile editingPlayer;
    private Texture2D newPhoto;
    private Sprite shownPhoto;
    private bool areThereChanges;

    private void Awake()
    {
        nameField.onValueChanged.AddListener(OnNameChanged);
        fromGalleryButton.onClick.AddListener(() => imagePicker.PickFromGallery(OnPhotoReady));
        cameraButton.onClick.AddListener(() => imagePicker.CaptureFromCamera(OnPhotoReady));
        saveButton.onClick.AddListener(Save);
        cancelButton.onClick.AddListener(Cancel);

        playerLifeTagToggles.Changed += OnTagsChanged;
    }

    public void Open(string playerId)
    {
        editingPlayer = null;

        // Si playerId es null, entonces se está creando un nuevo jugador
        if (!string.IsNullOrEmpty(playerId))
            editingPlayer = playerService.GetPlayer(playerId);

        if (editingPlayer == null)
            editingPlayer = playerService.CreateNewPlayer();
    }

    private void OnEnable()
    {
        nameField.SetTextWithoutNotify(editingPlayer.name);
        playerLifeTagToggles.SetTags(editingPlayer.playerLifeTags);
        ShowPhoto(playerService.LoadPhoto(editingPlayer));
        newPhoto = null;
        areThereChanges = false;
        UpdateSaveButton();
    }

    private void OnDisable()
    {
        ShowPhoto(null);
        newPhoto = null;
    }

    private void OnNameChanged(string text)
    {
        areThereChanges = true;
        UpdateSaveButton();
    }

    private void OnPhotoReady(Texture2D texture)
    {
        Sprite sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
        ShowPhoto(sprite);
        newPhoto = texture;
        areThereChanges = true;
    }

    private void ShowPhoto(Sprite sprite)
    {
        if (shownPhoto != null)
        {
            Destroy(shownPhoto.texture);
            Destroy(shownPhoto);
        }

        shownPhoto = sprite;
        photoImage.sprite = sprite;
        UpdateAspect(photoFitter, photoImage.sprite);
        photoImage.gameObject.SetActive(sprite != null);
    }

    private void UpdateSaveButton()
    {
        saveButton.interactable = !string.IsNullOrWhiteSpace(nameField.text);
    }

    private void Save()
    {
        editingPlayer.name = nameField.text.Trim();
        editingPlayer.playerLifeTags = playerLifeTagToggles.GetTags();

        if (newPhoto != null)
            editingPlayer.photoRoute = playerService.SavePhotoFile(editingPlayer.id, newPhoto);

        playerService.SaveOrUpdatePlayer(editingPlayer);
        navigator.Pop();
    }

    private void Cancel()
    {
        if (!areThereChanges)
        {
            navigator.Pop();
            return;
        }

        confirmDialog.Show("¿Salir sin guardar los cambios?", () => navigator.Pop());
    }

    private void UpdateAspect(AspectRatioFitter fitter, Sprite sprite)
    {
        if (fitter == null || sprite == null)
            return;

        fitter.aspectRatio = sprite.rect.width / sprite.rect.height;
    }

    private void OnTagsChanged()
    {
        areThereChanges = true;
    }
}
