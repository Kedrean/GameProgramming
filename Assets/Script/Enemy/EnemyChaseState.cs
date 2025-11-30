using UnityEngine;

public class EnemyChaseState : StateMachineBehaviour
{
    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        var enemy = animator.GetComponent<EnemyBehavior>();
        if (enemy != null)
            enemy.StartChasing();
    }

    public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        var enemy = animator.GetComponent<EnemyBehavior>();
        if (enemy != null)
            enemy.ChasePlayer();
    }

    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        var enemy = animator.GetComponent<EnemyBehavior>();
        if (enemy != null)
            enemy.StopChasing();
    }
}
