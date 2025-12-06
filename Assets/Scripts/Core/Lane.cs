using UnityEngine;
using System.Collections.Generic;

public class Lane : MonoBehaviour
{
    public List<ObstacleMovement> activeNotes = new List<ObstacleMovement>();
    public float hitX = 0f; // player's x-position
    public float hitWindow = 0.2f;

    public void RegisterNote(ObstacleMovement note)
    {
        activeNotes.Add(note);
    }

    public void TryHit()
    {
        if (activeNotes.Count == 0) return;

        ObstacleMovement note = activeNotes[0];

        float dist = Mathf.Abs(note.transform.position.x - hitX);

        if (dist <= hitWindow)
        {
            Debug.Log("GOOD HIT!");
            Destroy(note.gameObject);
        }
        else
        {
            Debug.Log("MISS!");
        }

        activeNotes.Remove(note);
    }
}
