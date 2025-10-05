using UnityEngine;
using UnityEngine.UI;

public class Pants : MonoBehaviour
{
    public GameObject[] pants;
    public Button leftButton;
    public Button rightButton;

    private int currentIndex = 0;

    void Start()
    {
        // Show only the first pants model
        for (int i = 0; i < pants.Length; i++)
            pants[i].SetActive(i == currentIndex);

        // Add button listeners
        leftButton.onClick.AddListener(PreviousPants);
        rightButton.onClick.AddListener(NextPants);
    }

    void PreviousPants()
    {
        pants[currentIndex].SetActive(false);
        currentIndex = (currentIndex - 1 + pants.Length) % pants.Length;
        pants[currentIndex].SetActive(true);
    }

    void NextPants()
    {
        pants[currentIndex].SetActive(false);
        currentIndex = (currentIndex + 1) % pants.Length;
        pants[currentIndex].SetActive(true);
    }
}
