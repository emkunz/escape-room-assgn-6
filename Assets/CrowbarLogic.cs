using UnityEngine;

public class CrowbarLogic : MonoBehaviour
{
    [Header("References")]
    public GameObject hiddenKey;          // Drag your Key object here
    public AudioSource prySound;

    [Header("Open Animation Settings")]
    public Vector3 openPositionOffset = new Vector3(0f, 0.3f, 0.4f); 
    public Vector3 openRotationOffset = new Vector3(45f, 0f, 0f);
    public float openSpeed = 3f;

    private bool isOpened = false;
    private Vector3 targetPosition;
    private Quaternion targetRotation;

    void Start()
    {
        targetPosition = transform.position + openPositionOffset;
        targetRotation = transform.rotation * Quaternion.Euler(openRotationOffset);

        if (hiddenKey != null)
        {
            hiddenKey.SetActive(false);
        }
    }

    void Update()
    {
        if (isOpened)
        {
            transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * openSpeed);
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * openSpeed);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isOpened && other.CompareTag("Crowbar"))
        {
            OpenPanel();
        }
    }

    private void OpenPanel()
    {
        isOpened = true;

        if (hiddenKey != null)
        {
            hiddenKey.SetActive(true);
        }

        // if (prySound != null)
        // {
        //     prySound.Play();
        // }

        // TriggerHaptics();
    }

    // private void TriggerHaptics()
    // {
    //     OVRInput.SetControllerVibration(0.5f, 0.7f, OVRInput.Controller.RTouch);
    //     OVRInput.SetControllerVibration(0.5f, 0.7f, OVRInput.Controller.LTouch);
    //     Invoke(nameof(StopHaptics), 0.25f);
    // }

    // private void StopHaptics()
    // {
    //     OVRInput.SetControllerVibration(0f, 0f, OVRInput.Controller.RTouch);
    //     OVRInput.SetControllerVibration(0f, 0f, OVRInput.Controller.LTouch);
    // }
}