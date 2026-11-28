using System;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WordCreatorUI : MonoBehaviour
{
    [Header("Servicios")]
    [SerializeField] private CustomLessonStorageService storageService;
    [SerializeField] private ImagePickerService imagePicker;
    [SerializeField] private AudioRecorderService audioRecorder;

    [Header("Controles UI")]
    [SerializeField] private TMP_InputField wordInputField;
    [SerializeField] private Image previewImage;
    [SerializeField] private Button galleryButton;
    [SerializeField] private Button cameraButton;
    [SerializeField] private Button recordToggleButton;
    [SerializeField] private TMP_Text recordButtonLabel;
    [SerializeField] private Button playPreviewButton;
    [SerializeField] private Button saveWordButton;
    [SerializeField] private TMP_Text feedbackText;
    [SerializeField] private AudioSource previewAudioSource;
    [SerializeField] private Button cancelButton;

    private string currentLessonId;
    private Texture2D selectedTexture;
    private AudioClip recordedClip;
    private Action<WordItemData> onWordCreatedCallback;

    private void Awake()
    {
        galleryButton.onClick.AddListener(() => imagePicker.PickFromGallery(OnTextureReady));
        cameraButton.onClick.AddListener(() => imagePicker.CaptureFromCamera(OnTextureReady));
        recordToggleButton.onClick.AddListener(OnRecordToggleClicked);
        playPreviewButton.onClick.AddListener(OnPlayPreviewClicked);
        saveWordButton.onClick.AddListener(OnSaveClicked);
        cancelButton.onClick.AddListener(() =>
        {
            if (audioRecorder.IsRecording) audioRecorder.StopRecording();
            gameObject.SetActive(false);
        });
    }

    public void OpenForNewWord(string lessonId, Action<WordItemData> onCreated)
    {
        currentLessonId = lessonId;
        onWordCreatedCallback = onCreated;

        wordInputField.text = string.Empty;
        selectedTexture = null;
        recordedClip = null;
        previewImage.sprite = null;
        playPreviewButton.interactable = false;
        recordButtonLabel.text = "Grabar voz";
        feedbackText.text = string.Empty;

        gameObject.SetActive(true);
    }

    private void OnTextureReady(Texture2D tex)
    {
        selectedTexture = tex;
        previewImage.sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
        feedbackText.text = "Imagen cargada.";
    }

    private void OnRecordToggleClicked()
    {
        if (!audioRecorder.IsRecording)
        {
            audioRecorder.StartRecording(
                onStarted: () =>
                {
                    recordButtonLabel.text = "Detener";
                    feedbackText.text = "Grabando... pronuncia la palabra.";
                },
                onError: err => feedbackText.text = err
            );
        }
        else
        {
            recordedClip = audioRecorder.StopRecording();
            recordButtonLabel.text = "Grabar de nuevo";
            playPreviewButton.interactable = recordedClip != null;
            feedbackText.text = recordedClip != null ? "Audio grabado." : "Audio demasiado corto.";
        }
    }

    private void OnPlayPreviewClicked()
    {
        if (recordedClip == null || previewAudioSource == null) return;
        previewAudioSource.clip = recordedClip;
        previewAudioSource.Play();
    }

    private void OnSaveClicked()
    {
        string cleanWord = wordInputField.text.Trim().ToUpperInvariant();

        if (cleanWord.Length < 2)
        {
            feedbackText.text = "Escribe una palabra válida (mínimo 2 letras).";
            return;
        }
        if(cleanWord.Length > 7)
        {
            feedbackText.text = "La palabra puede tener como máximo 7 letras.";
            return;
        }
        if (selectedTexture == null)
        {
            feedbackText.text = "Añade una imagen antes de guardar.";
            return;
        }
        if (recordedClip == null)
        {
            feedbackText.text = "Graba el audio de la palabra antes de guardar.";
            return;
        }

        string wordId = Guid.NewGuid().ToString("N");
        string imgRelPath = storageService.SaveImageFile(currentLessonId, wordId, selectedTexture);
        string audioRelPath = storageService.SaveAudioFile(currentLessonId, wordId, recordedClip);

        WordItemData newItem = new WordItemData
        {
            id = wordId,
            text = cleanWord,
            imageRoute = imgRelPath,
            audioRoute = audioRelPath
        };

        gameObject.SetActive(false);
        onWordCreatedCallback?.Invoke(newItem);
    }

    private void Update()
    {
        if (audioRecorder.IsRecording && !Microphone.IsRecording(null))
            OnRecordToggleClicked();
    }
}
