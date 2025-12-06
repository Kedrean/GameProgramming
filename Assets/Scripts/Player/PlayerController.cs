using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float hitWindow = 0.2f; // seconds around perfect hit
    public Lane leftLane;
    public Lane rightLane;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
            leftLane.TryHit();

        if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
            rightLane.TryHit();
    }
}
