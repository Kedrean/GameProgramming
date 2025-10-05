using UnityEngine;
using UnityEngine.UI;

public class HairStyle : MonoBehaviour
{
    public GameObject[] hairStyles;
    public Button leftButton;
    public Button rightButton;

    private int currentIndex = 0;

    void Start()
    {
        // Show only the first hairstyle
        for (int i = 0; i < hairStyles.Length; i++)
            hairStyles[i].SetActive(i == currentIndex);

        // Add button listeners
        leftButton.onClick.AddListener(PreviousHair);
        rightButton.onClick.AddListener(NextHair);
    }

    void PreviousHair()
    {
        hairStyles[currentIndex].SetActive(false);
        currentIndex = (currentIndex - 1 + hairStyles.Length) % hairStyles.Length;
        hairStyles[currentIndex].SetActive(true);
    }

    void NextHair()
    {
        hairStyles[currentIndex].SetActive(false);
        currentIndex = (currentIndex + 1) % hairStyles.Length;
        hairStyles[currentIndex].SetActive(true);
    }
}
