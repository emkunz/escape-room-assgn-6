
using UnityEngine;
using UnityEngine.UI;

public class ObjectNameButton : MonoBehaviour
{
    public GameObject targetObject;

    public void ReturnObjectName()
    {
        if (targetObject != null)
        {
            Debug.Log("Object Name: " + targetObject.name);
        }
        else
        {
            Debug.LogWarning("No object assigned!");
        }
    }
}
