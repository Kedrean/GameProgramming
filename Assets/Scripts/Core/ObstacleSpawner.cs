using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public GameObject obstaclePrefab;
    public BeatDetector beatDetector;

    public Lane leftLane;
    public Lane rightLane;

    public float laneY = -0.21f;
    public float spawnX = 12f;

    void Start()
    {
        beatDetector.OnBeat += SpawnObstacle;

        float obstacleSpeed = obstaclePrefab.GetComponent<ObstacleMovement>().moveSpeed;
        float travelDistance = Mathf.Abs(spawnX);
        float travelTime = travelDistance / obstacleSpeed;

        // Use FIRST BEAT from BeatDetector
        float firstBeat = beatDetector.firstBeatTime;

        beatDetector.spawnOffset = firstBeat - travelTime;

        Debug.Log("SpawnOffset = " + beatDetector.spawnOffset +
                  " (firstBeat: " + firstBeat + ", travel: " + travelTime + ")");
    }

    void SpawnObstacle()
    {
        bool spawnRight = Random.value > 0.5f;

        float x = spawnRight ? spawnX : -spawnX;
        float direction = spawnRight ? -1f : 1f;

        GameObject obj = Instantiate(obstaclePrefab, new Vector3(x, laneY, 0f), Quaternion.identity);

        ObstacleMovement move = obj.GetComponent<ObstacleMovement>();
        move.direction = direction;

        if (spawnRight)
            rightLane.RegisterNote(move);
        else
            leftLane.RegisterNote(move);
    }
}
