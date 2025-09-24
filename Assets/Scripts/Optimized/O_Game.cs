using System.Collections.Generic;
using UnityEngine;

public class O_Game : MonoBehaviour
{
    private List<O_Enemy> enemies = new();

    public void AddEnemy(O_Enemy enemy)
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
