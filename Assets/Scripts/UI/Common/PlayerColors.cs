using UnityEngine;

public static class PlayerColors
{
    private static readonly Color[] colors =
    {
        new Color32(192, 96, 77, 255),
        new Color32(126, 87, 194, 255),
        new Color32(96, 125, 139, 255),
        new Color32(141, 110, 99, 255),
        new Color32(30, 90, 168, 255)
    };

    public static Color GetColorFromId(string playerId)
    {
        if (string.IsNullOrEmpty(playerId))
            return colors[0];

        int sumValue = 0;

        foreach (char c in playerId)
            sumValue += c;

        return colors[sumValue % colors.Length];
    }

    public static string GetInitialFromName(string playerName)
    {
        if (string.IsNullOrEmpty(playerName))
            return "";

        return playerName.Trim().Substring(0, 1).ToUpper();
    }
}
