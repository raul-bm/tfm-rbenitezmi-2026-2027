using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

public static class RuntimeMediaLoader
{
    public static Sprite LoadSprite(string relativePath)
    {
        if (string.IsNullOrEmpty(relativePath))
            return null;

        string fullPath = Path.Combine(Application.persistentDataPath, relativePath);
        if (!File.Exists(fullPath))
            return null;

        byte[] data = File.ReadAllBytes(fullPath);
        Texture2D texture = new Texture2D(2, 2);
        if (!texture.LoadImage(data))
            return null;

        return Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
    }

    public static IEnumerator LoadAudioClip(string relativePath, Action<AudioClip> onLoaded)
    {
        if (string.IsNullOrEmpty(relativePath))
        {
            onLoaded?.Invoke(null);
            yield break;
        }

        string fullPath = Path.Combine(Application.persistentDataPath, relativePath);
        string uri = "file:///" + fullPath.Replace("\\", "/");

        using (UnityWebRequest req = UnityWebRequestMultimedia.GetAudioClip(uri, AudioType.WAV))
        {
            yield return req.SendWebRequest();

            if (req.result == UnityWebRequest.Result.Success)
                onLoaded?.Invoke(DownloadHandlerAudioClip.GetContent(req));
            else
                onLoaded?.Invoke(null);
        }
    }
}
