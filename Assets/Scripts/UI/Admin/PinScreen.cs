using TMPro;
using UnityEngine;

public class PinScreen : MonoBehaviour
{
    private enum PinMode {  Enter, Create, Confirm }

    private const int ZerosToReset = 6;

    [SerializeField] private TMP_Text title;
    [SerializeField] private TMP_Text[] pinBoxes;
    [SerializeField] private GameObject adminMainPanel;
    [SerializeField] private ScreenNavigator navigator;

    private PinMode mode;
    private string typedPin = "";
    private string firstPin = "";
    private int zerosInARow = 0;

    private void OnEnable()
    {
        zerosInARow = 0;

        if (PinService.HasPin())
            StartMode(PinMode.Enter, "Introduzca el PIN");
        else
            StartMode(PinMode.Create, "Cree un PIN de 4 cifras");
    }

    public void PressDigit(int digit)
    {
        if (typedPin.Length >= PinService.PinLength)
            return;

        if(mode == PinMode.Enter)
        {
            if (digit == 0)
                zerosInARow++;
            else
                zerosInARow = 0;

            if(zerosInARow >= ZerosToReset)
            {
                zerosInARow = 0;
                StartMode(PinMode.Create, "Cree un PIN de 4 cifras");
                return;
            }
        }

        typedPin += digit.ToString();
        UpdatePinBoxes();

        if (typedPin.Length == PinService.PinLength)
            CheckTypedPin();
    }

    public void PressDelete()
    {
        zerosInARow = 0;

        if (typedPin.Length == 0)
            return;

        typedPin = typedPin.Substring(0, typedPin.Length - 1);
        UpdatePinBoxes();
    }

    public void GoBack()
    {
        SceneLoader.LoadMainMenu();
    }

    private void CheckTypedPin()
    {
        if(mode == PinMode.Enter)
        {
            if (PinService.CheckPin(typedPin))
                OpenAdminPanel();
            else
                StartMode(PinMode.Enter, "PIN incorrecto. Inténtelo de nuevo");
        }
        else if(mode == PinMode.Create)
        {
            firstPin = typedPin;
            StartMode(PinMode.Confirm, "Repita el PIN");
        }
        else if(mode == PinMode.Confirm)
        {
            if(typedPin == firstPin)
            {
                PinService.SetPin(typedPin);
                OpenAdminPanel();
            }
            else
            {
                StartMode(PinMode.Create, "Los PIN no coinciden. Empiece de nuevo");
            }
        }
    }

    private void StartMode(PinMode newMode, string message)
    {
        mode = newMode;
        title.text = message;
        typedPin = "";
        UpdatePinBoxes();
    }

    private void UpdatePinBoxes()
    {
        for(int i = 0; i < pinBoxes.Length; i++)
        {
            if (i < typedPin.Length)
                pinBoxes[i].text = typedPin[i].ToString();
            else
                pinBoxes[i].text = "";
        }
    }

    private void OpenAdminPanel()
    {
        navigator.ShowFirst(adminMainPanel);
    }
}
