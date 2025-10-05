using UnityEngine;

public class ChangeChar : MonoBehaviour
{
    public CameraPanController cameraPanController;
    public GameObject characterSelectCanvas;

    public void OnCharacterSelect()
    {
        // First click: open canvas
        if (!characterSelectCanvas.activeSelf)
        {
            characterSelectCanvas.SetActive(true);
        }

        // Always tell the camera controller about the click
        cameraPanController.HandleCharacterSelect();
    }
}
