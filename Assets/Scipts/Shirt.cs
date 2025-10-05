using UnityEngine;
using UnityEngine.UI;

public class Shirt : MonoBehaviour
{
    public GameObject[] shirts;
    public Button leftButton;
    public Button rightButton;

    private int currentIndex = 0;

    void Start()
    {
        // Show only the first shirt
        for (int i = 0; i < shirts.Length; i++)
            shirts[i].SetActive(i == currentIndex);

        // Add button listeners
        leftButton.onClick.AddListener(PreviousShirt);
        rightButton.onClick.AddListener(NextShirt);
    }

    void PreviousShirt()
    {
        shirts[currentIndex].SetActive(false);
        currentIndex = (currentIndex - 1 + shirts.Length) % shirts.Length;
        shirts[currentIndex].SetActive(true);
    }

    void NextShirt()
    {
        shirts[currentIndex].SetActive(false);
        currentIndex = (currentIndex + 1) % shirts.Length;
        shirts[currentIndex].SetActive(true);
    }
}
