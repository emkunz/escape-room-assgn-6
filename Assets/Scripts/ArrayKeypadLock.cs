using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ArrayKeypadLock : MonoBehaviour
{
    public int[] solution = {8,2,7,4,3,3,5};
    public UnityEvent onCodeCorrect;
    
    private List<int> playerInput = new List<int>();

    public void PressNumber(int number)
    {
        playerInput.Add(number);
        if (playerInput.Count == solution.Length)
        {
            CheckCode();
        }
    }

    public void ClearInput()
    {
        playerInput.Clear();
    }

    public void Backspace()
    {
        if (playerInput.Count > 0)
        {
           playerInput.RemoveAt(playerInput.Count - 1); 
        }
    }

    public void DestroyThyself()
    {
        Destroy(this);
    }

    private void CheckCode()
    {
        bool isMatch = true;

        for (int i = 0; i < solution.Length; i++)
        {
            if (playerInput[i] != solution[i])
            {
                isMatch = false;
                break;
            }
        }
        if (isMatch)
        {
            onCodeCorrect.Invoke();
        }
        playerInput.Clear();
    }
}
