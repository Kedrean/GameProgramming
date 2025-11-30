using UnityEngine;

public class Telekinesis : MonoBehaviour
{
    [Header("References")]
    public Camera cam;
    public Transform holdPoint;

    [Header("Settings")]
    public float grabRange = 15f;
    public float pullForce = 40f;     // Pull strength toward hold point
    public float maxHoldDistance = 2f;
    public float throwForce = 700f;

    private Rigidbody heldObject;
    private bool isPulling = false;

    void Update()
    {
        // Right click ? grab OR drop
        if (Input.GetMouseButtonDown(1))
        {
            if (heldObject == null)
                TryStartPull();
            else
                DropObject();
        }

        // Left click ? throw
        if (heldObject != null && Input.GetMouseButtonDown(0))
        {
            ThrowObject();
        }

        // Physics movement
        if (isPulling)
            PullObject();
        else if (heldObject != null)
            HoldObjectInPlace();
    }

    // --- Pickup object ---
    void TryStartPull()
    {
        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

        if (Physics.Raycast(ray, out RaycastHit hit, grabRange))
        {
            if (hit.collider.CompareTag("TelekinesisObject"))
            {
                Rigidbody rb = hit.collider.GetComponent<Rigidbody>();
                if (rb == null) return;

                heldObject = rb;
                heldObject.useGravity = false;
                heldObject.linearDamping = 6f;

                isPulling = true;
            }
        }
    }

    // --- Pull toward player ---
    void PullObject()
    {
        if (heldObject == null) return;

        float distance = Vector3.Distance(heldObject.position, holdPoint.position);

        // Reached hold point ? switch to stable holding
        if (distance < maxHoldDistance)
        {
            isPulling = false;
            return;
        }

        // Apply pulling force
        Vector3 direction = (holdPoint.position - heldObject.position).normalized;
        heldObject.AddForce(direction * pullForce, ForceMode.Acceleration);
    }

    // --- Keep object floating ---
    void HoldObjectInPlace()
    {
        Vector3 direction = holdPoint.position - heldObject.position;
        heldObject.linearVelocity = direction * 20f; // stable holding speed
    }

    // --- Drop object ---
    void DropObject()
    {
        if (heldObject == null) return;
        heldObject.useGravity = true;
        heldObject.linearDamping = 1f;
        heldObject = null;
        isPulling = false;
    }

    // --- Throw object ---
    void ThrowObject()
    {
        if (heldObject == null) return;

        heldObject.useGravity = true;
        heldObject.linearDamping = 1f;
        heldObject.AddForce(cam.transform.forward * throwForce);

        heldObject = null;
        isPulling = false;
    }
}
