using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

public static class CsvExportService
{
    private const string Separator = ";";
    private static readonly CultureInfo Spanish = new CultureInfo("es-ES");

    // 3 archivos - todas las partidas del jugador, con todas las palabras jugadas y las acciones
    public static void ExportHistory(string playerName, PlayerHistory history)
    {
        List<SessionRecord> sessions = new List<SessionRecord>(history.sessions);
        sessions.Sort((a, b) => a.number.CompareTo(b.number));

        string baseName = playerName + "_" + System.DateTime.Now.ToString("dd-MM-yyyy");

        List<string> files = new List<string>();
        files.Add(WriteFile(baseName + "_Partidas.csv", BuildSessionsCsv(sessions)));
        files.Add(WriteFile(baseName + "_Palabras.csv", BuildWordsCsv(sessions)));
        files.Add(WriteFile(baseName + "_Acciones.csv", BuildActionsCsv(sessions)));

        Share(files, "Historial de " + playerName);
    }

    // 2 archivos - una partida con todas las palabras jugadas y las acciones
    public static void ExportSession(string playerName, SessionRecord session)
    {
        List<SessionRecord> sessions = new List<SessionRecord>();
        sessions.Add(session);

        string baseName = playerName + "_Partida" + session.number;

        List<string> files = new List<string>();
        files.Add(WriteFile(baseName + "_Palabras.csv", BuildWordsCsv(sessions)));
        files.Add(WriteFile(baseName + "_Acciones.csv", BuildActionsCsv(sessions)));

        Share(files, playerName + " - Partida " + session.number);
    }

    private static string BuildSessionsCsv(List<SessionRecord> sessions)
    {
        StringBuilder csv = new StringBuilder();
        AddRow(csv, "Partida", "Fecha", "Hora", "Lección", "Palabras de la lección", "Palabras completadas", "Duración (s)", "Tiempo medio por palabra (s)", "% sin ayuda", "Fallos", "Forma principal", "Intervalo pista al empezar (s)", "Intervalo pista al terminar (s)");

        foreach (SessionRecord s in sessions)
        {
            AddRow(csv,
                s.number.ToString(),
                s.StartDate.ToString("dd/MM/yyyy"),
                s.StartDate.ToString("HH:mm"),
                s.lessonTitle,
                s.lessonWordCount.ToString(),
                s.WordsCompleted.ToString(),
                FormatNumberToCsv(s.duration),
                FormatNumberToCsv(s.AverageWordTime),
                FormatNumberToCsv(s.PercentWithoutHelp),
                s.Errors.ToString(),
                ActionTextFormatter.InputText(s.MostInputUsed),
                FormatNumberToCsv(s.hintDelayTimeAtStart),
                FormatNumberToCsv(s.hintDelayTimeAtEnd));
        }

        return csv.ToString();
    }

    private static string BuildWordsCsv(List<SessionRecord> sessions)
    {
        StringBuilder csv = new StringBuilder();
        AddRow(csv, "Partida", "Nº palabra", "Palabra", "Letras", "Resultado", "Duración (s)", "Fallos", "Pistas", "Colocaciones automáticas", "Ampliaciones de imagen", "Arrastres", "Toques", "Intervalo pista (s)", "Intervalo colocación automática (s)");

        foreach (SessionRecord s in sessions)
        {
            foreach (WordRecord w in s.words)
            {
                AddRow(csv,
                    s.number.ToString(),
                    w.numberOnLesson.ToString(),
                    w.word,
                    w.LetterCount.ToString(),
                    ActionTextFormatter.ResultText(w.Result),
                    FormatNumberToCsv(w.duration),
                    w.Errors.ToString(),
                    w.Hints.ToString(),
                    w.AutoPlacements.ToString(),
                    w.Zooms.ToString(),
                    w.Drags.ToString(),
                    w.Taps.ToString(),
                    FormatNumberToCsv(w.hintDelay),
                    FormatNumberToCsv(w.autoPlaceDelay));
            }
        }

        return csv.ToString();
    }

    private static string BuildActionsCsv(List<SessionRecord> sessions)
    {
        StringBuilder csv = new StringBuilder();
        AddRow(csv, "Partida", "Nº palabra", "Palabra", "Segundo desde el inicio de la lección", "Acción", "Letra", "Indice letra", "Hueco", "Hueco correcto", "Forma usada", "Descripción");

        foreach (SessionRecord s in sessions)
        {
            foreach (WordRecord w in s.words)
            {
                foreach (ActionRecord a in w.actions)
                {
                    AddRow(csv,
                        s.number.ToString(),
                        w.numberOnLesson.ToString(),
                        w.word,
                        FormatNumberToCsv(a.time),
                        ActionTextFormatter.ActionName(a.type),
                        a.letter,
                        Index(a.letterIndex),
                        Index(a.slotIndex),
                        Index(a.correctSlotIndex),
                        ActionTextFormatter.InputText(a.inputUsed),
                        ActionTextFormatter.DescribeAction(a));
                }
            }
        }

        return csv.ToString();
    }

    private static void AddRow(StringBuilder csv, params string[] textValues)
    {
        for (int i = 0; i < textValues.Length; i++)
        {
            if (i > 0)
                csv.Append(Separator);

            csv.Append(textValues[i]);
        }

        csv.Append("\r\n");
    }

    private static string FormatNumberToCsv(float value)
    {
        return value.ToString("0.0", Spanish);
    }

    private static string Index(int index)
    {
        if (index < 0)
            return "";

        return (index + 1).ToString();
    }

    private static string WriteFile(string fileName, string content)
    {
        string folder = Path.Combine(Application.temporaryCachePath, "Export");
        Directory.CreateDirectory(folder);

        string path = Path.Combine(folder, fileName);
        File.WriteAllText(path, content, new UTF8Encoding(true));
        return path;
    }

    private static void Share(List<string> files, string message)
    {
        NativeShare share = new NativeShare();

        foreach (string file in files)
            share.AddFile(file, "text/csv");

        share.SetSubject(message);
        share.Share();
    }

}
