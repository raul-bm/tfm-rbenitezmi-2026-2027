using System;
using System.Collections.Generic;

[Serializable]
public class PlayerProfile
{
    public const float DefaultHintDelay = 15f;

    public string id;
    public string name;
    public string photoRoute = "";
    public float hintDelay = DefaultHintDelay;
    public int lastSessionNumber;
    public List<PlayerLifeTag> playerLifeTags = new List<PlayerLifeTag>();

    public float AutoPlaceDelay => hintDelay * 2f;

    public bool HasPhoto()
    {
        return !string.IsNullOrEmpty(photoRoute);
    }

    public string InitialLetter()
    {
        if (string.IsNullOrEmpty(name))
            return "?";

        return name.Substring(0, 1).ToUpper();
    }
}

[Serializable]
public class PlayerDatabase
{
    public List<PlayerProfile> players = new List<PlayerProfile>();
}
