using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class Enemy1Boss : MonoBehaviour
{


    public GameObject projectile;
    public float attackRange = 15f;
    public float attackCooldown = 1f;
    bool isAttacking;
    NavMeshAgent agent;

    Transform player;

    private PlayerMovement playerM;

    [SerializeField] private float acceleration;
    [SerializeField] private float speed;
    private float distance;


    void Start()
    {
        StartCoroutine(AttackLoop());
    }

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        player = FindAnyObjectByType<PlayerMovement>().transform;
        playerM = FindAnyObjectByType<PlayerMovement>();

        agent.speed = speed;
        agent.acceleration = acceleration;
    }


    void Update()
    {


        distance = Vector3.Distance(transform.position, player.position);

        if (!isAttacking)
        {

            if (distance > attackRange)
            {

                agent.isStopped = false;
                agent.SetDestination(player.position);




            }

            else
            {

                agent.isStopped = true;
                transform.LookAt(new Vector3(player.position.x, transform.position.y, player.position.z));

            }
        }



       

    }


    private IEnumerator AttackLoop()
    {


        while (true)
        {

            if (distance <= attackRange)
            {
                isAttacking = true;
                agent.isStopped = true;

                yield return new WaitForSeconds(0.5f);

                transform.LookAt(new Vector3(player.position.x, transform.position.y, player.position.z));
                Attack();

                yield return new WaitForSeconds(attackCooldown);

                isAttacking = false;



            }

            else
            {

                yield return null;
            }


        }

    }

    void Attack()
    {

        if(distance < attackRange)
        {

            TakeDamage(10);


        }

    }


    public void TakeDamage(float damage)
    {

        playerM.health -= damage;

    }



}




