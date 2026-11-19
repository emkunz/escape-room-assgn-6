using UnityEngine;
using Oculus.Interaction;

public class KeypadButton : MonoBehaviour
{
    public int buttonNumber;
    public ArrayKeypadLock keypadManager;
    public RayInteractable rayInteractable;

    private void OnEnable()
    {
        if (rayInteractable != null)
            rayInteractable.WhenPointerEventRaised += HandlePointerEvent;
    }

    private void OnDisable()
    {
        if (rayInteractable != null)
            rayInteractable.WhenPointerEventRaised -= HandlePointerEvent;
    }

    private void HandlePointerEvent(PointerEvent evt)
    {
        if (evt.Type == PointerEventType.Select)
        {
            OnButtonPressed();
        }
    }
    public void OnButtonPressed()
    {
        transform.localScale *= 0.9f; 
        if (keypadManager != null)
        {
            keypadManager.PressNumber(buttonNumber);
        }
    }
}