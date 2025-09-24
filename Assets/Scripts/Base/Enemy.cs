using UnityEngine;

public enum EnemyType
{
    Melee,
    Ranged,
    Magic,
    Tank
}

public class Enemy : MonoBehaviour
{
    public EnemyType enemyType;

    public Enemy(EnemyType type)
    {
        this.enemyType = type;
    }

    public int EnemyHP()
    {
        switch (enemyType)
        {
            case EnemyType.Melee:
                return 10;
            case EnemyType.Ranged:
                return 5;
            case EnemyType.Magic:
                return 5;
            case EnemyType.Tank:
                return 20;
            default:
                return 0;
        }

    }
}
