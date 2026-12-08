using UnityEngine;
using UnityEngine.AI;

/* Makes enemies follow and attack the player */

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(CharacterCombat))]
public class EnemyController : MonoBehaviour
{
    public float lookRadius = 10f;
    public float attackRange = 2f;   // used instead of stoppingDistance alone

    Transform target;
    NavMeshAgent agent;
    CharacterCombat combatManager;

    void Start()
    {
        if (Player.instance == null)
        {
            Debug.LogError("No Player in the scene (Player.instance is null).", this);
            enabled = false;
            return;
        }

        target = Player.instance.transform;
        agent = GetComponent<NavMeshAgent>();
        combatManager = GetComponent<CharacterCombat>();

        // Make sure the agent stops close enough to be in attack range
        agent.stoppingDistance = attackRange * 0.9f;
    }

    void Update()
    {
        float distance = Vector3.Distance(target.position, transform.position);

        if (distance <= lookRadius)
        {
            agent.SetDestination(target.position);

            if (distance <= attackRange)
            {
                combatManager.Attack(Player.instance.playerStats);
                FaceTarget();
            }
        }
        else if (agent.hasPath)
        {
            agent.ResetPath(); // stop chasing when the player leaves the radius
        }
    }

    void FaceTarget()
    {
        Vector3 direction = target.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f) return; // avoids zero-vector warning

        Quaternion lookRotation = Quaternion.LookRotation(direction.normalized);
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 5f);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, lookRadius);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}