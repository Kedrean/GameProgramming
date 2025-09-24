using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tank : O_Enemy
{
    public override int EnemyHP()
    {
        return 20;
    }

    public override int EnemyDamage()
    {
        return 5;
    }
}
