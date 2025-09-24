using UnityEngine;

public class O_Manager : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        O_Game game = new O_Game();

        game.AddEnemy(new Tank());

        int totalHP = game.TotalHP();

        Debug.Log("Total HP: " + totalHP);
    }
}
