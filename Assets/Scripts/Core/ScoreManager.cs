using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    public Text scoreText;
    public Slider hpSlider;   // 0–100%

    private float score = 0f;
    private float hp = 100f;

    void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        scoreText.text = "Score: " + Mathf.FloorToInt(score);
        hpSlider.value = hp;

        if (hp <= 0)
        {
            Debug.Log("GAME OVER");
            Time.timeScale = 0f;
        }
    }

    public void RegisterHit()
    {
        score += 150; // osu! style hit reward
        hp = Mathf.Min(100f, hp + 3f); // small heal
    }

    public void RegisterMiss()
    {
        hp -= 8f; // punish like osu
    }
}
