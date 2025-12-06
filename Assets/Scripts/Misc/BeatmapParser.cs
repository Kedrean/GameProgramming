using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class BeatmapParser
{
    public static List<float> ParseBeatTimes(string osuFilePath)
    {
        List<float> beatTimes = new List<float>();

        if (!File.Exists(osuFilePath))
        {
            Debug.LogError("Osu file not found: " + osuFilePath);
            return beatTimes;
        }

        string[] lines = File.ReadAllLines(osuFilePath);

        bool inHitObjects = false;
        foreach (string line in lines)
        {
            if (line.StartsWith("[HitObjects]"))
            {
                inHitObjects = true;
                continue;
            }
            if (inHitObjects)
            {
                if (string.IsNullOrWhiteSpace(line))
                    break;

                // HitObject format: x,y,time,type,hitSound,extras
                string[] parts = line.Split(',');
                if (parts.Length >= 3)
                {
                    if (float.TryParse(parts[2], out float timeMs))
                    {
                        // Convert ms to seconds
                        float timeSec = timeMs / 1000f;
                        beatTimes.Add(timeSec);
                    }
                }
            }
        }

        return beatTimes;
    }
}
