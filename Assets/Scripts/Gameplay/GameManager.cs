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
    [SerializeField] private RectTransform panelLettersToDrag;
    [SerializeField] private Transform dragLayer;
    [SerializeField] private WordPresenter wordPresenter;
    [SerializeField] private LessonCompleteUI lessonCompleteUI;
    [SerializeField] private LessonMediaCache mediaCache;
    [SerializeField] private TMP_Text progressText;
    [SerializeField] private Button exitButton;
    [SerializeField] private ConfirmDialog confirmDialog;

    [Header("Prefabs")]
    [SerializeField] private LetterSpace letterSpacePrefab;
    [SerializeField] private LetterToDrag letterToDragPrefab;

    [Header("Asistencia progresiva")]
    [SerializeField] private float hintDelay = 15f;
    [SerializeField] private float autoPlaceDelay = 30f;
    [SerializeField] private float helpMoveDuration = 1.5f;
    [SerializeField] private int maxAutoPlacementsWithoutInteraction = 2;

    [Header("Esparcido de letras")]
    [SerializeField] private float letterSpacing = 30f;

    [Header("Solo para probar la escena sin pasar por el menú")]
    [SerializeField] private string[] testWords = { "SOL", "CASA", "MESA" };

    private const int MaxWordLength = 7;

    private readonly List<PlayableWord> words = new List<PlayableWord>();
    private readonly List<LetterSpace> activeSpaces = new List<LetterSpace>();
    private readonly List<LetterToDrag> activeLetters = new List<LetterToDrag>();

    private int currentWordIndex;
    private int lettersPlaced;
    private bool isPlaying;

    private float inactivityTimer;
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

    private IEnumerator LoadLessonAndStart()
    {
        words.Clear();

        if(GameSession.PreloadedLesson != null)
        {
            foreach (PreloadedWord w in GameSession.PreloadedLesson.words)
                words.Add(new PlayableWord(w.text, w.image, w.audio));
        }
        else if(GameSession.CustomLesson != null)
        {
            yield return mediaCache.PreloadLesson(GameSession.CustomLesson, null);
            foreach (WordItemData w in GameSession.CustomLesson.words)
                words.Add(new PlayableWord(w.text, mediaCache.GetSprite(w.id), mediaCache.GetAudio(w.id)));
        }
        else
        {
            foreach (string t in testWords)
                words.Add(new PlayableWord(t, null, null));
        }

        words.RemoveAll(w => w.text.Length == 0 || w.text.Length > MaxWordLength);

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
            space.Init(word.text[i]);
            activeSpaces.Add(space);

            LetterToDrag letter = Instantiate(letterToDragPrefab, panelLettersToDrag);
            letter.InitiateLetter(word.text[i], dragLayer);
            activeLetters.Add(letter);
        }

        ScatterLetters();
        isPlaying = true;
    }

    private void ScatterLetters()
    {
        Rect area = panelLettersToDrag.rect;
        Vector2 letterSize = activeLetters[0].GetComponent<RectTransform>().rect.size;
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

        for (int i = cells.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (cells[i], cells[j]) = (cells[j], cells[i]);
        }

        for (int i = 0; i < activeLetters.Count; i++)
        {
            RectTransform rt = activeLetters[i].GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            Vector2 jitter = new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f)) * (letterSpacing * 0.3f);
            rt.anchoredPosition = cells[i % cells.Count] + jitter;
            activeLetters[i].SaveHomePosition();
        }
    }

    private void Update()
    {
        if (!isPlaying) return;
        if (autoPlacementsInARow >= maxAutoPlacementsWithoutInteraction) return;

        inactivityTimer += Time.deltaTime;

        if (helpLevel == 0 && inactivityTimer >= hintDelay)
            ShowHint();
        else if (helpLevel == 1 && inactivityTimer >= autoPlaceDelay)
            AutoPlaceHintedLetter();
    }

    private void ShowHint()
    {
        if (!FindHelpPair(out hintedSpace, out hintedLetter)) return;
        hintedSpace.SetHint(true);
        hintedLetter.SetHint(true);
        helpLevel = 1;
    }

    private void AutoPlaceHintedLetter()
    {
        if (hintedSpace == null || hintedLetter == null || hintedSpace.isOccupied || hintedLetter.isLocked)
        {
            if (!FindHelpPair(out hintedSpace, out hintedLetter)) return;
        }

        LetterSpace space = hintedSpace;
        LetterToDrag letter = hintedLetter;

        ClearHintVisuals();
        if (selectedLetter == letter) ClearSelection();

        space.isOccupied = true;
        autoPlacementsInARow++;
        helpLevel = 2;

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
        TryPlace(letter, space);
    }

    public void TryPlace(LetterToDrag letter, LetterSpace space)
    {
        if (!isPlaying || letter.isLocked) return;
        NotifyInteraction();

        if (space.isOccupied)
        {
            letter.ReturnHome(false);
            return;
        }

        if (letter.letterAssociated == space.letterAssociated)
            CompletePlacement(letter, space);
        else
            letter.ReturnHome(true);
    }

    private void CompletePlacement(LetterToDrag letter, LetterSpace space)
    {
        space.isOccupied = true;
        letter.LockInto(space);
        if (selectedLetter == letter) ClearSelection();

        lettersPlaced++;
        ResetHelp();

        if (lettersPlaced >= activeSpaces.Count)
            StartCoroutine(WordCompleted());
    }

    private IEnumerator WordCompleted()
    {
        isPlaying = false;
        wordPresenter.PlayAudio();
        yield return new WaitForSeconds(2f);

        currentWordIndex++;
        if (currentWordIndex < words.Count)
        {
            StartWord();
        }
        else
        {
            ClearLevel();
            lessonCompleteUI.Show(words.Count);
        }
    }

    private void ClearLevel()
    {
        ClearSelection();
        ClearHintVisuals();
        DestroyChildren(letterSpaces);
        DestroyChildren(panelLettersToDrag);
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
            GameSession.OpenLessonSelectOnMenu = true;
            SceneLoader.LoadMainMenu();
        });
    }
}