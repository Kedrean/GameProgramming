using UnityEngine;
using UnityEngine.AI;

public class EnemyBehavior : MonoBehaviour
{
    private NavMeshAgent agent;
    private Animator animator;

    public Transform pointA, pointB;
    [HideInInspector] public Transform currentTarget;

    public float chaseRadius = 10f;
    public Transform playerPosition;
    private Vector3 lastPlayerPosition;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
    }

    private void Start()
    {
        // Start Idle state by default
        SetAnimatorStates(idle: true, patrolling: false, chasing: false);

        currentTarget = pointA;
        agent.isStopped = true;

        if (playerPosition != null)
            lastPlayerPosition = playerPosition.position;
    }

    private void Update()
    {
        if (playerPosition == null) return;

        float distanceToPlayer = Vector3.Distance(transform.position, playerPosition.position);

        // Debug logs to track state and movement
        Debug.Log($"DistanceToPlayer: {distanceToPlayer}, States - Idle: {animator.GetBool("isIdle")}, Patrol: {animator.GetBool("isPatrolling")}, Chase: {animator.GetBool("isChasing")}");
        Debug.Log($"Agent - hasPath: {agent.hasPath}, pathPending: {agent.pathPending}, remainingDistance: {agent.remainingDistance}, isStopped: {agent.isStopped}, velocity: {agent.velocity.magnitude}");

        if (distanceToPlayer <= chaseRadius)
        {
            if (!animator.GetBool("isChasing"))
            {
                SetAnimatorStates(idle: false, patrolling: false, chasing: true);
            }
        }
        else
        {
            if (animator.GetBool("isChasing"))
            {
                SetAnimatorStates(idle: false, patrolling: true, chasing: false);
            }
        }
    }

    private void SetAnimatorStates(bool idle, bool patrolling, bool chasing)
    {
        animator.SetBool("isIdle", idle);
        animator.SetBool("isPatrolling", patrolling);
        animator.SetBool("isChasing", chasing);
    }

    // --- Idle state control ---
    public void StartIdle()
    {
        agent.isStopped = true;
        agent.ResetPath();
    }

    // --- Patrol state control ---
    public void StartPatrol()
    {
        agent.isStopped = false;
        agent.speed = 3.5f;

        if (currentTarget == null)
            currentTarget = pointA;

        agent.SetDestination(currentTarget.position);
    }

    public void Patrol()
    {
        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.1f)
        {
            currentTarget = (currentTarget == pointA) ? pointB : pointA;
            agent.SetDestination(currentTarget.position);
        }
    }

    public void StopPatrol()
    {
        agent.isStopped = true;
        agent.ResetPath();
    }

    // --- Chase state control ---
    public void StartChasing()
    {
        agent.isStopped = false;
        agent.speed = 5f;

        if (playerPosition != null)
            lastPlayerPosition = playerPosition.position;
    }

    public void ChasePlayer()
    {
        if (playerPosition == null) return;

        if (Vector3.Distance(lastPlayerPosition, playerPosition.position) > 0.1f || !agent.hasPath)
        {
            agent.SetDestination(playerPosition.position);
            lastPlayerPosition = playerPosition.position;
        }
    }

    public void StopChasing()
    {
        agent.isStopped = true;
        agent.ResetPath();
    }
}
