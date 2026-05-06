using UnityEngine;

public class FPSController : MonoBehaviour
{
    public float moveSpeed = 4f;
    public float mouseSensitivity = 2f;

    CharacterController controller;
    Transform cameraHolder;
    float rotationX = 0f;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        cameraHolder = transform.Find("CameraHolder");
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // Movement
        float h = Input.GetAxis("Horizontal"); // A D keys
        float v = Input.GetAxis("Vertical");   // W S keys
        Vector3 move = transform.right * h + transform.forward * v;
        controller.Move(move * moveSpeed * Time.deltaTime);

        // Gravity
        controller.Move(Vector3.down * 9.8f * Time.deltaTime);

        // Mouse look left/right — rotates the whole player
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        transform.Rotate(Vector3.up * mouseX);

        // Mouse look up/down — rotates only the camera
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;
        rotationX -= mouseY;
        rotationX = Mathf.Clamp(rotationX, -80f, 80f);
        cameraHolder.localRotation = Quaternion.Euler(rotationX, 0f, 0f);
    }
}