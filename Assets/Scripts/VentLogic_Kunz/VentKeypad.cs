
using UnityEngine;
using System.Collections;

public class VentKeypad : MonoBehaviour
{
    [Header("Keypad Settings")]
    public string correctCode = "82777443333555";
    private string enteredCode = "";

    [Header("Vent Settings")]
    public Transform ventDoor;
    public float openAngle = 90f;
    public float openSpeed = 2f;

    private bool isOpen = false;

    // Call this when a number button is clicked
    public void PressNumber(string number)
    {
        if (isOpen) return;

        enteredCode += number;

        Debug.Log("Entered Code: " + enteredCode);

        CheckCode();
    }

    // Remove last number
    public void Backspace()
    {
        if (isOpen) return;

        if (enteredCode.Length > 0)
        {
            enteredCode = enteredCode.Substring(
                0, enteredCode.Length - 1);
        }

        Debug.Log("Entered Code: " + enteredCode);
    }

    // Clear entire code
    public void ClearCode()
    {
        if (isOpen) return;

        enteredCode = "";

        Debug.Log("Code Cleared");
    }

    // Check if code is correct
    private void CheckCode()
    {
        if (enteredCode == correctCode)
        {
            Debug.Log("Correct Code! Opening Vent!");

            isOpen = true;
            StartCoroutine(OpenVent());
        }
        else if (enteredCode.Length >= correctCode.Length)
        {
            Debug.Log("Incorrect Code!");
            enteredCode = "";
        }
    }

    // Animate vent opening
    private IEnumerator OpenVent()
    {
        Quaternion startRotation = ventDoor.localRotation;

        Quaternion endRotation =
            startRotation * Quaternion.Euler(0, openAngle, 0);

        float timer = 0f;

        while (timer < 1f)
        {
            timer += Time.deltaTime * openSpeed;

            ventDoor.localRotation = Quaternion.Slerp(
                startRotation,
                endRotation,
                timer
            );

            yield return null;
        }

        ventDoor.localRotation = endRotation;
    }
}
