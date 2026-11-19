using UnityEngine;

public class TrashRustle : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip paperRustleClip;
    public float cooldown = 0.5f;

    private float lastPlayTime = 0f;

    private void OnTriggerEnter(Collider other)
    {
        if (Time.time >= lastPlayTime + cooldown)
        {
            if (audioSource != null && paperRustleClip != null)
            {
                audioSource.PlayOneShot(paperRustleClip);
                lastPlayTime = Time.time;
            }
        }
    }
}