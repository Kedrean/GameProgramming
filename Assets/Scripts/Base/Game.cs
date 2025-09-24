using System.Collections.Generic;
using UnityEngine;

public class Game : MonoBehaviour
{
    private List<Enemy> enemies = new();

    public void AddEnemy(Enemy enemy)
    {
        enemies.Add(enemy);
    }

    public int TotalHP()
    {
        int totalHP = 0;
        foreach (var enemy in enemies)
        {
            totalHP += enemy.EnemyHP();
        }

        return totalHP;
    }
}
