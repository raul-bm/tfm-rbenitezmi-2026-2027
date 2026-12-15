public static class ActionTextFormatter
{
    public static string FormatTime(float seconds)
    {
        int total = UnityEngine.Mathf.FloorToInt(seconds);
        int minutes = total / 60;
        int secs = total % 60;
        return minutes.ToString("00") + ":" + secs.ToString("00");
    }

    public static string ResultText(WordResult result)
    {
        switch(result)
        {
            case WordResult.NoHelp:
                return "Sin ayuda";
            case WordResult.WithHints:
                return "Con ayuda";
            default:
                return "No terminada";
        }
    }

    public static string InputText(LetterInputMethod input)
    {
        switch (input)
        {
            case LetterInputMethod.Drag:
                return "Arrastre";
            case LetterInputMethod.Tap:
                return "Toques";
            case LetterInputMethod.Auto:
                return "Automática";
            default:
                return "-";
        }
    }

    // Formato para el CSV
    public static string ActionName(ActionType type)
    {
        switch (type)
        {
            case ActionType.WordStarted:
                return "Inicio de palabra";
            case ActionType.SelectLetter:
                return "Selección";
            case ActionType.PlaceCorrect:
                return "Acierto";
            case ActionType.PlaceWrong:
                return "Fallo";
            case ActionType.Hint:
                return "Pista usada";
            case ActionType.AutoPlace:
                return "Colocación automática";
            case ActionType.HelpPaused:
                return "En pausa";
            case ActionType.ZoomImage:
                return "Amplía imagen";
            case ActionType.WordCompleted:
                return "Palabra completada";
            default:
                return "Salida";
        }
    }

    public static string WordHeader(WordRecord word)
    {
        return "Palabra " + word.numberOnLesson + ": " + word.word + " - " + ResultText(word.Result) + " - Duró: " + FormatTime(word.duration) + "s";
    }

    public static string ActionLine(ActionRecord action)
    {
        return FormatTime(action.time) + " - " + DescribeAction(action);
    }

    public static string DescribeAction(ActionRecord action)
    {
        string letter = "la letra " + action.letter;
        string slot = "hueco " + (action.slotIndex + 1);
        string correctSlot = "hueco " + (action.correctSlotIndex + 1);

        switch (action.type)
        {
            case ActionType.WordStarted:
                return "Aparece la palabra";
            case ActionType.SelectLetter:
                return "Toca " + letter;
            case ActionType.PlaceCorrect:
                return Input(action.inputUsed) + " " + letter + " al " + slot + " (bien)";
            case ActionType.PlaceWrong:
                return Input(action.inputUsed) + " " + letter + " al " + slot + " (fallo, era el " + (action.correctSlotIndex + 1) + ")";
            case ActionType.Hint:
                return "Pista: se marcan " + letter + " y el " + correctSlot;
            case ActionType.AutoPlace:
                return "El juego coloca automáticamente " + letter + " en el " + correctSlot;
            case ActionType.HelpPaused:
                return "La ayuda se pausa porque el jugador no está desde hace rato";
            case ActionType.ZoomImage:
                return "El jugador amplía la imagen";
            case ActionType.WordCompleted:
                return "Palabra completada";
            default:
                return "El jugador sale de la lección";
        }
    }

    private static string Input(LetterInputMethod input)
    {
        if (input == LetterInputMethod.Tap)
            return "Coloca con toques";

        return "Arrastra";
    }
}
