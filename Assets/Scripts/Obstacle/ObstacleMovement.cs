using UnityEngine;

public class ObstacleMovement : MonoBehaviour
{
    public float moveSpeed = 6f;
    public float direction = -1f; // right-center or left-center

    public bool isHittable = false;
    public float hitWindow = 0.5f;  // distance around x=0 where hit is allowed

    private bool alreadyPassed = false;

    void Update()
    {
        transform.Translate(Vector2.right * direction * moveSpeed * Time.deltaTime);

        float x = transform.position.x;

        // 1. Enter hittable zone near center
        if (!alreadyPassed && Mathf.Abs(x) <= hitWindow)
            isHittable = true;

        // 2. If it has crossed past the center -> MISS
        if (!alreadyPassed && isHittable && (direction > 0 && x >= 0 || direction < 0 && x <= 0))
        {
            alreadyPassed = true;
            Miss();
        }

        // 3. Cleanup far away
        if (Mathf.Abs(x) > 20f)
            Destroy(gameObject);
    }

    public void Hit()
    {
        ScoreManager.Instance.RegisterHit();
        Destroy(gameObject);
    }

    private void Miss()
    {
        ScoreManager.Instance.RegisterMiss();
        Destroy(gameObject);
    }
}
