using UnityEngine;

public static class PinService
{
    public const int PinLength = 4;
    public const string PinKey = "admin_pin";

    public static bool HasPin()
    {
        return PlayerPrefs.HasKey(PinKey);
    }

    public static void SetPin(string pin)
    {
        PlayerPrefs.SetString(PinKey, pin);
        PlayerPrefs.Save();
    }

    public static bool CheckPin(string pin)
    {
        if (!HasPin())
            return false;

        return PlayerPrefs.GetString(PinKey) == pin;
    }

    public static void ClearPin()
    {
        PlayerPrefs.DeleteKey(PinKey);
        PlayerPrefs.Save();
    }
}