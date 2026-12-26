using System.Collections.Generic;

public enum PlayerLifeTag
{
    Ciudad,
    Pueblo,
    Mar,
    Costura
}

public static class PlayerLifeTagFilter
{
    public static bool IsForPlayer(List<PlayerLifeTag> wordTags, List<PlayerLifeTag> playerTags)
    {
        if (wordTags.Count == 0)
            return true;

        foreach(PlayerLifeTag tag in wordTags)
        {
            if (playerTags.Contains(tag))
                return true;
        }

        return false;
    }
}