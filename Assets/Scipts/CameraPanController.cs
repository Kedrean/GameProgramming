using UnityEngine;

public class CameraPanController : MonoBehaviour
{
    [Header("Camera Targets")]
    private Vector3 leftPosition = new Vector3(-2.1f, 1.5f, 10f);
    private Quaternion leftRotation = Quaternion.Euler(0f, -90f, 0f);

    private Vector3 rightPosition = new Vector3(2.1f, 1.5f, 10f);
    private Quaternion rightRotation = Quaternion.Euler(0f, 90f, 0f);

    [Header("Settings")]
    public float moveSpeed = 3f;
    public float rotationSpeed = 300f;

    private Vector3 currentTargetPosition;
    private Quaternion currentTargetRotation;
    private bool isMoving = false;
    private bool isAtRight = false;
    private bool hasCanvasOpened = false; // tracks first button click

    void Start()
    {
        // Initialize camera at the left side
        transform.position = leftPosition;
        transform.rotation = leftRotation;

        currentTargetPosition = leftPosition;
        currentTargetRotation = leftRotation;
    }

    void Update()
    {
        if (isMoving)
        {
            transform.position = Vector3.MoveTowards(transform.position, currentTargetPosition, moveSpeed * Time.deltaTime);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, currentTargetRotation, rotationSpeed * Time.deltaTime);

            if (Vector3.Distance(transform.position, currentTargetPosition) < 0.01f &&
                Quaternion.Angle(transform.rotation, currentTargetRotation) < 0.5f)
            {
                isMoving = false;
            }
        }
    }

    public void HandleCharacterSelect()
    {
        // First click → just open canvas
        if (!hasCanvasOpened)
        {
            hasCanvasOpened = true;
            return; // don’t move yet
        }

        // After canvas is open → toggle camera movement
        isAtRight = !isAtRight;

        if (isAtRight)
        {
            currentTargetPosition = rightPosition;
            currentTargetRotation = rightRotation;
        }
        else
        {
            currentTargetPosition = leftPosition;
            currentTargetRotation = leftRotation;
        }

        isMoving = true;
    }
}
