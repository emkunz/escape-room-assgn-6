using UnityEngine;

public class KeypadButton : MonoBehaviour
{
    public int buttonNumber;
    public ArrayKeypadLock keypadManager;

    public void OnButtonPressed()
    {
        if (keypadManager != null)
        {
            keypadManager.PressNumber(buttonNumber);
        }
    }
}