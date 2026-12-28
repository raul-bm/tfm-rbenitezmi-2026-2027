using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class WordEditorScreen : MonoBehaviour
{
    private const int MinLetters = 2;
    private const int MaxLetters = 7;
    private const float MinRecordingSeconds = 0.5f;

    [Header("Servicios")]
    [SerializeField] private CustomLessonStorageService lessonService;
    [SerializeField] private ImagePickerService imagePicker;
    [SerializeField] private AudioRecorderService audioRecorder;
    [SerializeField] private ScreenNavigator navigator;
    [SerializeField] private ConfirmDialog confirmDialog;

    [Header("Palabra")]
    [SerializeField] private TMP_InputField wordField;
    [SerializeField] private PlayerLifeTagToggles playerLifeTagToggles; 

    [Header("Imagen")]
    [SerializeField] private Image wordImage;
    [SerializeField] private GameObject noImage;
    [SerializeField] private Button galleryButton;
    [SerializeField] private Button cameraButton;

    [Header("Audio")]
    [SerializeField] private Button playButton;
    [SerializeField] private Button recordButton;
    [SerializeField] private TMP_Text recordButtonText;
    [SerializeField] private TMP_Text audioStatusText;
    [SerializeField] private AudioSource previewAudioSource;

    [Header("Botones")]
    [SerializeField] private Button saveButton;
    [SerializeField] private TMP_Text saveHintText;
    [SerializeField] private Button cancelButton;

    private string lessonId;
    private string wordId;

    private Sprite shownImage;
    private Texture2D newImage;
    private AudioClip currentClip;
    private bool isNewAudio;
    private bool hasChanges;
    private float recordingStartTime;
    private bool wasPlaying;

    private void Awake()
    {
        wordField.characterLimit = MaxLetters;
        wordField.onValidateInput = ValidateLetter;
        wordField.onValueChanged.AddListener(text => { hasChanges = true; UpdateSaveButton(); });

        galleryButton.onClick.AddListener(() => imagePicker.PickFromGallery(OnImageReady));
        cameraButton.onClick.AddListener(() => imagePicker.CaptureFromCamera(OnImageReady));
        recordButton.onClick.AddListener(OnRecordClicked);
        playButton.onClick.AddListener(OnPlayClicked);
        saveButton.onClick.AddListener(Save);
        cancelButton.onClick.AddListener(Cancel);
        playerLifeTagToggles.Changed += OnTagsChanged;
    }

    private void OnEnable()
    {
        newImage = null;
        currentClip = null;
        isNewAudio = false;

        WordItemData word = FindWord();

        if (word != null)
        {
            wordField.SetTextWithoutNotify(word.text);
            ShowImage(RuntimeMediaLoader.LoadSprite(word.imageRoute));
            StartCoroutine(RuntimeMediaLoader.LoadAudioClip(word.audioRoute, clip =>
            {
                currentClip = clip;
                UpdateAudioUI();
            }));
        }
        else
        {
            wordField.SetTextWithoutNotify("");
            ShowImage(null);
        }

        ShowLifeTags(word);

        hasChanges = false;
        UpdateAudioUI();
        UpdateSaveButton();
    }

    private void OnDisable()
    {
        if (audioRecorder.IsRecording)
            audioRecorder.StopRecording();

        previewAudioSource.Stop();
        ShowImage(null);
        newImage = null;
    }

    public void Open(string lessonIdToEdit, string wordIdToEdit)
    {
        lessonId = lessonIdToEdit;
        wordId = wordIdToEdit;
    }

    private char ValidateLetter(string text, int charIndex, char addedChar)
    {
        if (char.IsLetter(addedChar))
            return char.ToUpper(addedChar);

        return '\0';
    }

    private WordItemData FindWord()
    {
        if (string.IsNullOrEmpty(wordId))
            return null;

        LessonData lesson = lessonService.GetLesson(lessonId);
        if (lesson == null)
            return null;

        foreach (WordItemData word in lesson.words)
        {
            if (word.id == wordId)
                return word;
        }

        return null;
    }

    private void OnImageReady(Texture2D texture)
    {
        Sprite sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
        ShowImage(sprite);
        newImage = texture;
        hasChanges = true;
        UpdateSaveButton();
    }

    private void ShowImage(Sprite sprite)
    {
        if (shownImage != null)
        {
            Destroy(shownImage.texture);
            Destroy(shownImage);
        }

        shownImage = sprite;
        wordImage.sprite = sprite;
        wordImage.gameObject.SetActive(sprite != null);
        noImage.SetActive(sprite == null);
    }

    private void OnRecordClicked()
    {
        if (audioRecorder.IsRecording)
        {
            FinishRecording();
            return;
        }

        previewAudioSource.Stop();
        audioRecorder.StartRecording(
            onStarted: () =>
            {
                recordingStartTime = Time.time;
                UpdateAudioUI();
            },
            onError: errorMessage => audioStatusText.text = errorMessage);
    }

    private void FinishRecording()
    {
        float seconds = Time.time - recordingStartTime;
        AudioClip clip = audioRecorder.StopRecording();

        if (clip == null || seconds < MinRecordingSeconds)
        {
            UpdateAudioUI();
            audioStatusText.text = "Grabación demasiado corta";
            return;
        }

        currentClip = clip;
        isNewAudio = true;
        hasChanges = true;
        UpdateAudioUI();
    }

    private void OnPlayClicked()
    {
        if (currentClip == null)
            return;

        previewAudioSource.clip = currentClip;
        previewAudioSource.Play();
    }

    private void Update()
    {
        if (audioRecorder.IsRecording)
        {
            if (!Microphone.IsRecording(null))
                FinishRecording();
            else
                audioStatusText.text = "Grabando... " + Mathf.FloorToInt(Time.time - recordingStartTime) + " s";

            return;
        }

        if (previewAudioSource.isPlaying != wasPlaying)
        {
            wasPlaying = previewAudioSource.isPlaying;
            UpdateAudioUI();
        }
    }

    private void UpdateAudioUI()
    {
        bool recording = audioRecorder.IsRecording;
        bool playing = previewAudioSource.isPlaying;
        bool hasAudio = currentClip != null;

        if (recording)
            recordButtonText.text = "Detener";
        else if (hasAudio)
            recordButtonText.text = "Volver a grabar";
        else
            recordButtonText.text = "Grabar audio";

        recordButton.interactable = !playing;
        playButton.interactable = hasAudio && !recording && !playing;

        if (recording)
            audioStatusText.text = "Grabando...";
        else if (playing)
            audioStatusText.text = "Reproduciendo...";
        else if (hasAudio)
            audioStatusText.text = "Audio grabado (" + Mathf.CeilToInt(currentClip.length) + " s)";
        else
            audioStatusText.text = "Sin audio";
    }

    private void UpdateSaveButton()
    {
        bool wordOk = wordField.text.Length >= MinLetters;
        bool imageOk = shownImage != null;
        saveButton.interactable = wordOk && imageOk;

        if (!wordOk)
            saveHintText.text = "Escribe una palabra de " + MinLetters + " a " + MaxLetters + " letras";
        else if (!imageOk)
            saveHintText.text = "Añade una imagen para poder guardar";
        else
            saveHintText.text = "";
    }

    private void Save()
    {
        LessonData lesson = lessonService.GetLesson(lessonId);
        if (lesson == null)
        {
            navigator.Pop();
            return;
        }

        WordItemData word = null;
        foreach (WordItemData w in lesson.words)
        {
            if (w.id == wordId)
                word = w;
        }

        if (word == null)
        {
            word = new WordItemData();
            word.id = Guid.NewGuid().ToString("N");
            lesson.words.Add(word);
        }

        word.text = wordField.text;

        if (lesson.IsGeneral())
            word.playerLifeTags = playerLifeTagToggles.GetTags();

        if (newImage != null)
            word.imageRoute = lessonService.SaveImageFile(lessonId, word.id, newImage);

        if (isNewAudio && currentClip != null)
            word.audioRoute = lessonService.SaveAudioFile(lessonId, word.id, currentClip);

        lessonService.SaveOrUpdateLesson(lesson);
        navigator.Pop();
    }

    private void Cancel()
    {
        if (!hasChanges)
        {
            navigator.Pop();
            return;
        }

        confirmDialog.Show("¿Salir sin guardar los cambios?", () => navigator.Pop());
    }

    private void ShowLifeTags(WordItemData word)
    {
        LessonData lesson = lessonService.GetLesson(lessonId);
        bool isLessonGeneral = lesson != null && lesson.IsGeneral();
        playerLifeTagToggles.gameObject.SetActive(isLessonGeneral);

        if (word != null)
            playerLifeTagToggles.SetTags(word.playerLifeTags);
        else
            playerLifeTagToggles.SetTags(new List<PlayerLifeTag>());
    }

    private void OnTagsChanged()
    {
        hasChanges = true;
    }
}
