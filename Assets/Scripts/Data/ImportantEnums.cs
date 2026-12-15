public enum ActionType
{
    WordStarted,
    SelectLetter,
    PlaceCorrect,
    PlaceWrong,
    Hint,
    AutoPlace,
    HelpPaused, //AFK
    ZoomImage,
    WordCompleted,
    ExitGame
}

public enum WordResult
{
    NoHelp,
    WithHints,
    NotFinished
}

public enum LetterInputMethod
{
    None,
    Drag,
    Tap,
    Auto
}