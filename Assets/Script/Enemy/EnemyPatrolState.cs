using UnityEngine;

public class EnemyPatrolState : StateMachineBehaviour
{
    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        var enemy = animator.GetComponent<EnemyBehavior>();
        if (enemy != null)
        {
            if (enemy.currentTarget == null)
                enemy.currentTarget = enemy.pointA;

            enemy.StartPatrol();
        }
    }

    public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        var enemy = animator.GetComponent<EnemyBehavior>();
        if (enemy != null)
            enemy.Patrol();
    }

    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        var enemy = animator.GetComponent<EnemyBehavior>();
        if (enemy != null)
            enemy.StopPatrol();
    }
}
