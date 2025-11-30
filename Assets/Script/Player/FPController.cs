using UnityEngine;

public class FPController : MonoBehaviour
{
    public float moveSpeed = 6f;
    public float mouseSensitivity = 150f;
    public Transform cameraHolder;

    float xRotation = 0f;
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;

        // Force reset BEFORE reading any rotation values
        transform.rotation = Quaternion.identity;
        cameraHolder.localRotation = Quaternion.identity;

        // Reset internal rotation variables too
        xRotation = 0f;
    }

    void Update()
    {
        Look();
        Move();
    }

    void Look()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        // Rotate camera up/down
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);
        cameraHolder.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // Rotate player left/right
        transform.Rotate(Vector3.up * mouseX);
    }

    void Move()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 moveDir = transform.right * x + transform.forward * z;

        transform.position += moveDir * moveSpeed * Time.deltaTime;
    }
}
