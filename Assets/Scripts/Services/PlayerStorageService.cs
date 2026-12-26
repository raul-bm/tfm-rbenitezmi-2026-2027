using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class PlayerStorageService : MonoBehaviour
{
    private const string DefaultPlayerKeyPlayerPrefs = "default_player_created";

    [SerializeField] private HistoryStorageService historyService;
    [SerializeField] private CustomLessonStorageService lessonService;

    private string DbPath => Path.Combine(Application.persistentDataPath, "players.json");

    public PlayerDatabase LoadAll()
    {
        if (!File.Exists(DbPath))
            return new PlayerDatabase();

        string json = File.ReadAllText(DbPath);
        return JsonUtility.FromJson<PlayerDatabase>(json) ?? new PlayerDatabase();
    }

    public void SaveAll(PlayerDatabase db)
    {
        string json = JsonUtility.ToJson(db, true);
        File.WriteAllText(DbPath, json);
    }

    public List<PlayerProfile> GetAllPlayers()
    {
        return LoadAll().players;
    }

    public PlayerProfile GetPlayer(string playerId)
    {
        if (string.IsNullOrEmpty(playerId))
            return null;

        foreach(PlayerProfile player in LoadAll().players)
        {
            if (player.id == playerId)
                return player;
        }

        return null;
    }

    public PlayerProfile CreateNewPlayer()
    {
        PlayerProfile player = new PlayerProfile();
        player.id = Guid.NewGuid().ToString("N");
        player.name = "";
        return player;
    }

    public void SaveOrUpdatePlayer(PlayerProfile player)
    {
        PlayerDatabase db = LoadAll();
        PlayerProfile saved = db.players.Find(p => p.id == player.id);

        if(saved == null)
        {
            db.players.Add(player);
        }
        else
        {
            saved.name = player.name;
            saved.photoRoute = player.photoRoute;
            saved.playerLifeTags = player.playerLifeTags;
        }

        SaveAll(db);
    }

    public void SetHintDelay(string playerId, float hintDelay)
    {
        PlayerDatabase db = LoadAll();
        PlayerProfile player = db.players.Find(p => p.id == playerId);

        if (player == null)
            return;

        player.hintDelay = hintDelay;
        SaveAll(db);
    }

    public int NextSessionNumber(string playerId)
    {
        PlayerDatabase db = LoadAll();
        PlayerProfile player = db.players.Find(p => p.id == playerId);

        if(player == null)
            return 0;

        player.lastSessionNumber++;
        SaveAll(db);
        return player.lastSessionNumber;
    }

    public string SavePhotoFile(string playerId, Texture2D texture)
    {
        string folder = Path.Combine(Application.persistentDataPath, "Players");
        Directory.CreateDirectory(folder);

        string relativePath = Path.Combine("Players", playerId + ".jpg");
        string fullPath = Path.Combine(Application.persistentDataPath, relativePath);

        File.WriteAllBytes(fullPath, texture.EncodeToJPG(85));
        return relativePath;
    }

    public Sprite LoadPhoto(PlayerProfile player)
    {
        if (player == null || !player.HasPhoto())
            return null;

        return RuntimeMediaLoader.LoadSprite(player.photoRoute);
    }

    public void DeletePlayer(string playerId)
    {
        PlayerDatabase db = LoadAll();
        PlayerProfile player = db.players.Find(p => p.id == playerId);

        if (player == null)
            return;

        db.players.Remove(player);
        SaveAll(db);

        if(player.HasPhoto())
        {
            string photoPath = Path.Combine(Application.persistentDataPath, player.photoRoute);
            if(File.Exists(photoPath))
                File.Delete(photoPath);
        }

        historyService.DeleteHistory(playerId);
        lessonService.DeleteAllLessonsOfPlayer(playerId);
        AlbumStorageService.DeleteAlbum(playerId);

        if (GameSession.CurrentPlayerId == playerId)
            GameSession.ClearPlayer();
    }

    // El método solo creará el jugador Invitado si aun no se ha creado, es decir, la primera vez que se juega
    public void CreateDefaultPlayer()
    {
        if (PlayerPrefs.HasKey(DefaultPlayerKeyPlayerPrefs))
            return;

        if(GetAllPlayers().Count == 0)
        {
            PlayerProfile defaultPlayer = CreateNewPlayer();
            defaultPlayer.name = "Invitado";
            SaveOrUpdatePlayer(defaultPlayer);
        }

        PlayerPrefs.SetInt(DefaultPlayerKeyPlayerPrefs, 1);
        PlayerPrefs.Save();
    }

    public List<PlayerLifeTag> GetPlayerLifeTags(string playerId)
    {
        PlayerProfile player = GetPlayer(playerId);

        if(player == null)
            return new List<PlayerLifeTag>();

        return player.playerLifeTags;
    }
}