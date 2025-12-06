using UnityEngine;
using System;
using System.Collections.Generic;
using System.IO;

public class BeatDetector : MonoBehaviour
{
    [Header("Audio Source (.wav)")]
    public AudioSource audioSource;

    [Header("Beat Timing")]
    public float spawnOffset = 0.5f;  // time in seconds before beat to spawn obstacle

    [Header("Beatmap (.osu)")]
    public string osuFileName;

    public event Action OnBeat;

    public float firstBeatTime { get; private set; }

    private List<float> beatTimes;
    private int nextBeatIndex = 0;

    void Start()
    {
        nextBeatIndex = 0;

        string path = Path.Combine(Application.streamingAssetsPath, osuFileName);
        beatTimes = BeatmapParser.ParseBeatTimes(path);
        beatTimes.Sort();

        if (beatTimes.Count > 0)
        {
            firstBeatTime = beatTimes[0];
            Debug.Log("First beat at: " + firstBeatTime);
        }
    }

    void Update()
    {
        if (!audioSource.isPlaying || beatTimes.Count == 0)
            return;

        if (nextBeatIndex < beatTimes.Count &&
            audioSource.time >= beatTimes[nextBeatIndex] - spawnOffset)
        {
            OnBeat?.Invoke();
            nextBeatIndex++;
        }
    }
}
