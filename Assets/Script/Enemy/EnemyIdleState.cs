using UnityEngine;
using System.Threading.Tasks;

public class EnemyIdleState : StateMachineBehaviour
{
    public override async void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        var enemy = animator.GetComponent<EnemyBehavior>();
        if (enemy != null)
        {
            enemy.StartIdle();

            // Wait x seconds then switch to patrol
            await Task.Delay(1000);

            animator.SetBool("isIdle", false);
            animator.SetBool("isPatrolling", true);
        }
    }
}
