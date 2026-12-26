using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Referencias de la escena")]
    [SerializeField] private Transform letterSpaces;
    [SerializeField] private RectTransform[] letterZones;
    [SerializeField] private Transform dragLayer;
    [SerializeField] private WordPresenter wordPresenter;
    [SerializeField] private LessonCompleteUI lessonCompleteUI;
    [SerializeField] private LessonMediaCache mediaCache;
    [SerializeField] private TMP_Text progressText;
    [SerializeField] private Button exitButton;
    [SerializeField] private ConfirmDialog confirmDialog;
    [SerializeField] private PlayerStorageService playerService;

    [Header("Prefabs")]
    [SerializeField] private LetterSpace letterSpacePrefab;
    [SerializeField] private LetterToDrag letterToDragPrefab;

    [Header("Asistencia progresiva")]
    [SerializeField] private float hintDelay = PlayerProfile.DefaultHintDelay;
    [SerializeField] private float helpMoveDuration = 1.5f;
    [SerializeField] private int maxAutoPlacementsWithoutInteraction = 2;

    [Header("Esparcido de letras")]
    [SerializeField] private float letterSpacing = 30f;

    [Header("Palabra completada")]
    [SerializeField] private TMP_Text completedWordMessageText;
    [SerializeField] private float completedWordSeconds = 1.5f;

    [Header("Solo para probar la escena sin pasar por el menú")]
    [SerializeField] private string[] testWords = { "SOL", "CASA", "MESA" };

    public event System.Action<string, int, int> WordStarted; // palabra, numero de palabra, total palabras
    public event System.Action<ActionRecord> ActionHappened;

    private const int MaxWordLength = 7;
    private static readonly string[] completedWordMessages = { "¡Muy bien!", "Perfecto", "Así es", "Continúa así" };

    private readonly List<PlayableWord> words = new List<PlayableWord>();
    private readonly List<LetterSpace> activeSpaces = new List<LetterSpace>();
    private readonly List<LetterToDrag> activeLetters = new List<LetterToDrag>();

    private int currentWordIndex;
    private int lettersPlaced;
    private bool isPlaying;

    private float inactivityTimer;
    private bool isZooming = false;
    private int helpLevel;
    private int autoPlacementsInARow;
    private LetterSpace hintedSpace;
    private LetterToDrag hintedLetter;
    private LetterToDrag selectedLetter;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Start()
    {
        exitButton.onClick.AddListener(AskExit);
        StartCoroutine(LoadLessonAndStart());
    }

    public void SetHintDelay(float seconds)
    {
        hintDelay = seconds;
    }

    private IEnumerator LoadLessonAndStart()
    {
        words.Clear();
        List<PlayerLifeTag> playerLifeTags = playerService.GetPlayerLifeTags(GameSession.CurrentPlayerId);

        if(GameSession.PreloadedLesson != null)
        {
            foreach (PreloadedWord w in GameSession.PreloadedLesson.words)
            {
                if (PlayerLifeTagFilter.IsForPlayer(w.playerLifeTags, playerLifeTags))
                    words.Add(new PlayableWord(w.text, w.image, w.audio));
            }
                
        }
        else if(GameSession.CustomLesson != null)
        {
            yield return mediaCache.PreloadLesson(GameSession.CustomLesson, null);
            foreach (WordItemData w in GameSession.CustomLesson.words)
            {
                if (PlayerLifeTagFilter.IsForPlayer(w.playerLifeTags, playerLifeTags))
                    words.Add(new PlayableWord(w.text, mediaCache.GetSprite(w.id), mediaCache.GetAudio(w.id)));
            }
        }
        else
        {
            foreach (string t in testWords)
                words.Add(new PlayableWord(t, null, null));
        }

        words.RemoveAll(w => w.text.Length == 0 || w.text.Length > MaxWordLength);

        if(GameSession.PreloadedLesson != null && words.Count > LessonEntry.MaxWordsPerSession)
        {
            Shuffle(words);
            words.RemoveRange(LessonEntry.MaxWordsPerSession, words.Count - LessonEntry.MaxWordsPerSession);
        }

        List<PlayableWord> ordered = words.OrderBy(w => w.text.Length).ToList();
        words.Clear();
        words.AddRange(ordered);

        if(words.Count == 0)
        {
            SceneLoader.LoadMainMenu();
            yield break;
        }

        yield return null;
        currentWordIndex = 0;
        StartWord();
    }

    private void StartWord()
    {
        ClearLevel();

        PlayableWord word = words[currentWordIndex];
        progressText.text = $"Palabra {currentWordIndex + 1} de {words.Count}";
        wordPresenter.Show(word);

        lettersPlaced = 0;
        autoPlacementsInARow = 0;
        ResetHelp();

        for(int i = 0; i < word.text.Length; i++)
        {
            LetterSpace space = Instantiate(letterSpacePrefab, letterSpaces);
            space.Init(word.text[i], i);
            activeSpaces.Add(space);

            LetterToDrag letter = Instantiate(letterToDragPrefab, letterZones[0]);
            letter.InitiateLetter(word.text[i], i, dragLayer);
            activeLetters.Add(letter);
        }

        PlaceLettersInZones();
        isPlaying = true;

        WordStarted?.Invoke(word.text, currentWordIndex + 1, words.Count);
    }

    private void PlaceLettersInZones()
    {
        List<LetterToDrag> leftLetters = new List<LetterToDrag>();
        List<LetterToDrag> rightLetters = new List<LetterToDrag>();

        int leftCapacity = GetZoneCapacity(letterZones[0]);
        int rightCapacity = GetZoneCapacity(letterZones[1]);

        foreach(LetterToDrag letter in activeLetters)
        {
            bool goLeft = Random.Range(0, 2) == 0;

            if (goLeft && leftLetters.Count >= leftCapacity)
                goLeft = false;
            else if (!goLeft && rightLetters.Count >= rightCapacity)
                goLeft = true;

            if (goLeft)
                leftLetters.Add(letter);
            else
                rightLetters.Add(letter);
        }

        ScatterLetters(letterZones[0], leftLetters);
        ScatterLetters(letterZones[1], rightLetters);
    }

    private int GetZoneCapacity(RectTransform zone)
    {
        Vector2 letterSize = letterToDragPrefab.GetComponent<RectTransform>().rect.size;

        int cols = Mathf.Max(1, Mathf.FloorToInt(zone.rect.width / (letterSize.x + letterSpacing)));
        int rows = Mathf.Max(1, Mathf.FloorToInt(zone.rect.height / (letterSize.y + letterSpacing)));

        return cols * rows;
    }

    private void ScatterLetters(RectTransform zone, List<LetterToDrag> letters)
    {
        if (letters.Count == 0)
            return;

        Rect area = zone.rect;
        Vector2 letterSize = letters[0].GetComponent<RectTransform>().rect.size;
        float cellW = letterSize.x + letterSpacing;
        float cellH = letterSize.y + letterSpacing;

        int cols = Mathf.Max(1, Mathf.FloorToInt(area.width / cellW));
        int rows = Mathf.Max(1, Mathf.FloorToInt(area.height / cellH));

        List<Vector2> cells = new List<Vector2>();
        float startX = -(cols - 1) * cellW / 2f;
        float startY = -(rows - 1) * cellH / 2f;
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
                cells.Add(new Vector2(startX + c * cellW, startY + r * cellH));

        Shuffle(cells);

        for (int i = 0; i < letters.Count; i++)
        {
            letters[i].transform.SetParent(zone, false);
            RectTransform rt = letters[i].GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            Vector2 jitter = new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f)) * (letterSpacing * 0.3f);
            rt.anchoredPosition = cells[i % cells.Count] + jitter;
            letters[i].SaveHomePosition();
        }
    }

    private static void Shuffle<T>(List<T> list)
    {
        for (int i = list.Count - 1; i >= 0; i--)
        {
            int j = Random.Range(0, i + 1);
            T temp = list[i];
            list[i] = list[j];
            list[j] = temp;
        }
    }

    private void Update()
    {
        if (!isPlaying) return;
        if (autoPlacementsInARow >= maxAutoPlacementsWithoutInteraction) return;

        if(!isZooming)
            inactivityTimer += Time.deltaTime;

        if (helpLevel == 0 && inactivityTimer >= hintDelay)
            ShowHint();
        else if (helpLevel == 1 && inactivityTimer >= hintDelay * 2f)
            AutoPlaceHintedLetter();
    }

    private void ShowHint()
    {
        if (!FindHelpPair(out hintedSpace, out hintedLetter)) return;
        hintedSpace.SetHint(true);
        hintedLetter.SetHint(true);
        helpLevel = 1;

        AudioService.Instance.Play(SoundEffects.Hint);

        ReportAction(ActionType.Hint, hintedLetter, hintedSpace, LetterInputMethod.None);
    }

    private void AutoPlaceHintedLetter()
    {
        if (hintedSpace == null || hintedLetter == null || hintedSpace.isOccupied || hintedLetter.isLocked)
        {
            if (!FindHelpPair(out hintedSpace, out hintedLetter)) return;
        }

        LetterSpace space = hintedSpace;
        LetterToDrag letter = hintedLetter;

        ReportAction(ActionType.AutoPlace, letter, space, LetterInputMethod.Auto);

        ClearHintVisuals();
        if (selectedLetter == letter) ClearSelection();

        space.isOccupied = true;
        autoPlacementsInARow++;
        helpLevel = 2;

        if (autoPlacementsInARow >= maxAutoPlacementsWithoutInteraction)
            ReportAction(ActionType.HelpPaused, null, null, LetterInputMethod.None);

        letter.AutoMoveTo(space, helpMoveDuration, () => CompletePlacement(letter, space));
    }

    private bool FindHelpPair(out LetterSpace space, out LetterToDrag letter)
    {
        foreach (LetterSpace s in activeSpaces)
        {
            if (s.isOccupied) continue;
            foreach (LetterToDrag l in activeLetters)
            {
                if (!l.isLocked && !l.isDragging && l.letterAssociated == s.letterAssociated)
                {
                    space = s;
                    letter = l;
                    return true;
                }
            }
        }
        space = null;
        letter = null;
        return false;
    }

    public void NotifyInteraction()
    {
        inactivityTimer = 0f;
        autoPlacementsInARow = 0;
        if (helpLevel == 1)
        {
            ClearHintVisuals();
            helpLevel = 0;
        }
    }

    public void NotifyImageZoom()
    {
        if (isZooming)
            return;

        NotifyInteraction();
        ReportAction(ActionType.ZoomImage, null, null, LetterInputMethod.None);
        isZooming = true;
    }

    public void NotifyImageNotZoom()
    {
        if (!isZooming)
            return;

        isZooming = false;
    }

    private void ResetHelp()
    {
        ClearHintVisuals();
        inactivityTimer = 0f;
        helpLevel = 0;
    }

    private void ClearHintVisuals()
    {
        if (hintedSpace != null) hintedSpace.SetHint(false);
        if (hintedLetter != null) hintedLetter.SetHint(false);
        hintedSpace = null;
        hintedLetter = null;
    }

    public void SelectLetter(LetterToDrag letter)
    {
        NotifyInteraction();

        if (selectedLetter == letter) { ClearSelection(); return; }

        ClearSelection();
        selectedLetter = letter;
        letter.SetSelected(true);

        ReportAction(ActionType.SelectLetter, letter, null, LetterInputMethod.Tap);
    }

    public void ClearSelection()
    {
        if (selectedLetter != null) selectedLetter.SetSelected(false);
        selectedLetter = null;
    }

    public void TryPlaceSelected(LetterSpace space)
    {
        if (selectedLetter == null) return;
        LetterToDrag letter = selectedLetter;
        ClearSelection();
        TryPlace(letter, space, LetterInputMethod.Tap);
    }

    public void TryPlace(LetterToDrag letter, LetterSpace space, LetterInputMethod input)
    {
        if (!isPlaying || letter.isLocked) return;
        NotifyInteraction();

        if (space.isOccupied)
        {
            letter.ReturnHome(false);
            return;
        }

        if (letter.letterAssociated == space.letterAssociated)
        {
            ReportAction(ActionType.PlaceCorrect, letter, space, input);
            CompletePlacement(letter, space);
        }
        else
        {
            ReportAction(ActionType.PlaceWrong, letter, space, input);
            letter.ReturnHome(true);
        }
    }

    private void CompletePlacement(LetterToDrag letter, LetterSpace space)
    {
        space.isOccupied = true;
        letter.LockInto(space);

        AudioService.Instance.Play(SoundEffects.Correct);

        if (selectedLetter == letter) ClearSelection();

        lettersPlaced++;
        ResetHelp();

        if (lettersPlaced >= activeSpaces.Count)
        {
            ReportAction(ActionType.WordCompleted, null, null, LetterInputMethod.None);
            StartCoroutine(WordCompleted());
        }
    }

    private IEnumerator WordCompleted()
    {
        isPlaying = false;

        foreach (LetterToDrag letter in activeLetters)
            letter.Completed();

        completedWordMessageText.text = completedWordMessages[currentWordIndex % completedWordMessages.Length];
        completedWordMessageText.gameObject.SetActive(true);

        yield return new WaitForSeconds(0.5f);

        //wordPresenter.PlayAudio();

        float seconds = completedWordSeconds;
        //AudioClip wordAudio = words[currentWordIndex].audio;

        //if (wordAudio != null)
            //seconds = Mathf.Max(seconds, wordAudio.length + 0.5f);

        yield return new WaitForSeconds(seconds);

        currentWordIndex++;
        if (currentWordIndex < words.Count)
            StartWord();
        else
        {
            ClearLevel();
            lessonCompleteUI.Show();
        }
    }

    private void ReportAction(ActionType type, LetterToDrag letter, LetterSpace space, LetterInputMethod input)
    {
        ActionRecord action = new ActionRecord();
        action.type = type;
        action.inputUsed = input;

        if(space != null)
            action.slotIndex = space.slotIndex;

        if(letter != null)
        {
            action.letter = letter.letterAssociated.ToString();
            action.letterIndex = letter.letterIndex;

            if (space != null && !space.isOccupied && space.letterAssociated == letter.letterAssociated)
                action.correctSlotIndex = space.slotIndex;
            else
                action.correctSlotIndex = FindFreeSlotForLetter(letter);
        }

        ActionHappened?.Invoke(action);
    }

    private int FindFreeSlotForLetter(LetterToDrag letter)
    {
        foreach (LetterSpace space in activeSpaces)
        {
            if (!space.isOccupied && space.letterAssociated == letter.letterAssociated)
                return space.slotIndex;
        }

        return -1;
    }

    private void ClearLevel()
    {
        ClearSelection();
        ClearHintVisuals();
        completedWordMessageText.gameObject.SetActive(false);
        DestroyChildren(letterSpaces);

        foreach (RectTransform zone in letterZones)
            DestroyChildren(zone);

        DestroyChildren(dragLayer);
        activeSpaces.Clear();
        activeLetters.Clear();
    }

    private static void DestroyChildren(Transform parent)
    {
        for (int i = parent.childCount - 1; i >= 0; i--)
        {
            GameObject child = parent.GetChild(i).gameObject;
            child.SetActive(false);
            Destroy(child);
        }
    }

    private void AskExit()
    {
        confirmDialog.Show("¿Quieres salir de la lección?", () =>
        {
            ReportAction(ActionType.ExitGame, null, null, LetterInputMethod.None);
            GameSession.MenuStartScreen = MenuScreen.LessonSelect;
            SceneLoader.LoadMainMenu();
        });
    }
}