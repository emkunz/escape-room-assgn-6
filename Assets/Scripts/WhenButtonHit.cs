
using UnityEngine;

public class WhenButtonHit : MonoBehaviour
{
    public VentKeypad keypad;

    [Header("Button Settings")]
    public string buttonValue;

    private void OnMouseDown()
    {
        if (buttonValue == "Backspace")
        {
            keypad.Backspace();
        }
        else if (buttonValue == "Clear")
        {
            keypad.ClearCode();
        }
        else
        {
            keypad.PressNumber(buttonValue);
        }
    }
}


//82777443333555 - CODE