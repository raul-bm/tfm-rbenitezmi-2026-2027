using System.Collections.Generic;

public static class SessionMessageService
{
    private static SessionRecord FindPreviousFinished(List<SessionRecord> sessions)
    {
        for(int i = 1; i < sessions.Count; i++)
        {
            if(sessions[i].IsFinished)
                return sessions[i];
        }

        return null;
    }

    public static string CreateMessage(string playerName, List<SessionRecord> sessions)
    {
        string message = "¡Muy bien, " + playerName + "!\n";

        if (sessions.Count == 0)
            return message + "Has completado todas las palabras.";

        SessionRecord current = sessions[0];
        SessionRecord previous = FindPreviousFinished(sessions);

        if (previous != null && current.PercentWithoutHelp > previous.PercentWithoutHelp)
            return message + "Has necesitado menos ayuda que la última vez.";

        if (current.PercentWithoutHelp == 100f)
            return message + "Has completado todas las palabras sin ayuda.";

        return message + "Has completado todas las palabras.";
    }
}
