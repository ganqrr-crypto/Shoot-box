using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class EnemyChase : MonoBehaviour
{

    public NavMeshAgent Agent;
    private Transform player;

    public LayerMask whatIsGround, whatIsPlayer;


    public Vector3 walkpoint;
    bool walkPointSet;
    public float walkPointRange;

    public float timeBetweenAttacks;
    bool alredyAttacked;

    public float sightRange, attackRange;
    public bool playerInSightRange, playerInAttackRange;
    public GameObject projectile;

    public float health;


    private void Awake()
    {

        player = FindAnyObjectByType<PlayerMovement>().transform;
        Agent = GetComponent<NavMeshAgent>();



    }


    private void Update()
    {


      //  if (Keyboard.current.hKey.wasPressedThisFrame)
        //{
        //
          //  Agent.isStopped = !Agent.isStopped;
          //
        //}
        

        playerInSightRange = Physics.CheckSphere(transform.position, sightRange, whatIsPlayer);
        playerInAttackRange = Physics.CheckSphere(transform.position, attackRange, whatIsPlayer);

        if (!playerInSightRange && !playerInAttackRange)
        {
            Patroling();
        }
        if (playerInSightRange && !playerInAttackRange)
        {

            ChasePlayer();

        }
        if(playerInSightRange && playerInAttackRange)
        {

            AttackPlayer();

        }

    }


    public void StopEnemy1Movement()
    {

        Agent.isStopped = true;
        Agent.velocity = Vector3.zero;



    }

    public void ResumeEnemy1Moving()
    {

        Agent.isStopped = false;

    }


    private void Patroling()
    {

        if (!walkPointSet)
        {

            SearchWalkPoint();

        }

        if(walkPointSet)
        {

            Agent.SetDestination(walkpoint);

        }

        Vector3 distanceTowardPoint = transform.position - walkpoint;

        if(distanceTowardPoint.magnitude < 1f)
        {

            walkPointSet = false;
        }

    }
    private void SearchWalkPoint()
    {

        float randomZ = Random.Range(-walkPointRange, walkPointRange);
        float randomX = Random.Range(-walkPointRange, walkPointRange);

        walkpoint = new Vector3(transform.position.x + randomX,transform.position.y, transform.position.z + randomZ);


        if(Physics.Raycast(walkpoint, -transform.up, 2f, whatIsGround))
        {
            walkPointSet = true;

        }
    }

    private void ChasePlayer()
    {

        Agent.SetDestination(player.position);

    }

    private void AttackPlayer()
    {
        Agent.SetDestination(transform.position);

        transform.LookAt(player);

        if (!alredyAttacked)
        {

            Rigidbody rb = Instantiate(projectile, transform.position, Quaternion.identity).GetComponent<Rigidbody>();
            rb.AddForce(transform.forward * 32f, ForceMode.Impulse);
            rb.AddForce(transform.up * 8f, ForceMode.Impulse);

            alredyAttacked = true;
            Invoke(nameof(ResetAttack), timeBetweenAttacks);
        }
    }

    private void ResetAttack()
    {

        alredyAttacked = false;
    }

    public void TakeDamage(int damage)
    {

        health -= damage;

        if(health <= 0)
        {

            Invoke(nameof(DestroyEnemy), 0.5f);

        }

    }

    private void DestroyEnemy()
    {

        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, sightRange);
    }
}
