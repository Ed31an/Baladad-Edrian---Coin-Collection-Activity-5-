using UnityEngine;

public class MouseLook : MonoBehaviour
{
    public float mouseSensitivity = 100f;
    public Transform playerBody; // Drag the Player object here in Inspector

    float xRotation = 0f;

    void Start()
    {
        // Hides the mouse cursor and locks it to the center
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        // 1. Vertical Look (Camera rotates up/down)
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f); // Stops you from looking behind your head
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // 2. Horizontal Look (Rotates the whole Player body left/right)
        playerBody.Rotate(Vector3.up * mouseX);
    }
}