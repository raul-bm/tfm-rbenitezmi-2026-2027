using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class HistoryStorageService : MonoBehaviour
{
    private string HistoryFolder => Path.Combine(Application.persistentDataPath, "History");

    private string GetHistoryPath(string playerId)
    {
        return Path.Combine(HistoryFolder, "history_" + playerId + ".json");
    }

    public PlayerHistory LoadHistory(string playerId)
    {
        string path = GetHistoryPath(playerId);

        if(!File.Exists(path))
            return new PlayerHistory();

        string json = File.ReadAllText(path);
        return JsonUtility.FromJson<PlayerHistory>(json) ?? new PlayerHistory();
    }

    private void SaveHistory(string playerId, PlayerHistory history)
    {
        Directory.CreateDirectory(HistoryFolder);

        string json = JsonUtility.ToJson(history, true);
        File.WriteAllText(GetHistoryPath(playerId), json);
    }

    public List<SessionRecord> GetSessions(string playerId)
    {
        List<SessionRecord> sessions = LoadHistory(playerId).sessions;

        sessions.Sort((a, b) => b.number.CompareTo(a.number));

        return sessions;
    }

    public SessionRecord GetSession(string playerId, int number)
    {
        foreach(SessionRecord session in LoadHistory(playerId).sessions)
        {
            if (session.number == number)
                return session;
        }

        return null;
    }

    public void SaveOrUpdateSession(string playerId, SessionRecord session)
    {
        PlayerHistory history = LoadHistory(playerId);
        int index = history.sessions.FindIndex(s => s.number == session.number);

        if(index >= 0)
            history.sessions[index] = session;
        else
            history.sessions.Add(session);

        SaveHistory(playerId, history);
    }

    public void DeleteHistory(string playerId)
    {
        string path = GetHistoryPath(playerId);

        if(File.Exists(path))
            File.Delete(path);
    }

    public List<WordRecord> GetLastCompletedWords(string playerId, int quantity)
    {
        List<SessionRecord> sessions = LoadHistory(playerId).sessions;
        sessions.Sort((a, b) => a.number.CompareTo(b.number));

        List<WordRecord> completedWords = new List<WordRecord>();

        foreach(SessionRecord session in sessions)
        {
            foreach(WordRecord word in session.words)
            {
                if(word.completed)
                    completedWords.Add(word);
            }
        }

        if (completedWords.Count > quantity)
            completedWords.RemoveRange(0, completedWords.Count - quantity);

        return completedWords;
    }
}