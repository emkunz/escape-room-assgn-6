using UnityEngine;

public class LockAudio : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip buttonBeepClip;

    public void PlayBeep()
    {
        if (audioSource != null && buttonBeepClip != null)
        {
            audioSource.PlayOneShot(buttonBeepClip);
        }
    }
}