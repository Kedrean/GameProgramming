using UnityEngine;

public class Manager : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        Game game = new Game();

        game.AddEnemy(new Enemy(EnemyType.Melee));
        game.AddEnemy(new Enemy(EnemyType.Melee));
        game.AddEnemy(new Enemy(EnemyType.Ranged));
        game.AddEnemy(new Enemy(EnemyType.Magic));
        game.AddEnemy(new Enemy(EnemyType.Tank));

        int totalHP = game.TotalHP();

        Debug.Log("Total HP: " + totalHP);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
