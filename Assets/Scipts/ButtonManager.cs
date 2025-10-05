using UnityEngine;
using UnityEngine.UI;

public class ButtonManager : MonoBehaviour
{
    public Button mainButton;
    public Button[] additionalButtons;

    void Start()
    {
        mainButton.onClick.AddListener(OnMainButtonClick);

        // Hide all additional buttons initially
        foreach (Button button in additionalButtons)
        {
            button.gameObject.SetActive(false);
        }
    }

    void OnMainButtonClick()
    {
        // Show all additional buttons when main button is clicked
        foreach (Button button in additionalButtons)
        {
            button.gameObject.SetActive(true);
        }
    }
}
