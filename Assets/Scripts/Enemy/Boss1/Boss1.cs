using UnityEngine.UI;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class Boss : MonoBehaviour
{


    public float maxHealth = 500f;
    public float health = 500f;


    public GameObject Projectile;
    public float attackRange = 15f;
    public float attackCooldown = 1f;

    public PlayerMovement playerM;

    private SpawnEnemy spawnEnemy;

    

    public int phase = 1;
    bool isDead = false;

    bool isAttacking = false;

    NavMeshAgent agent;
    Transform player;
    Image healthFill;

    public bool hasBossDied;


    private void Start()
    {
        StartCoroutine(AttackLoop());
    }

    private void Awake()
    {

        agent = GetComponent<NavMeshAgent>();
        player = FindAnyObjectByType<PlayerMovement>().transform;
        playerM = FindAnyObjectByType<PlayerMovement>();
        spawnEnemy = FindAnyObjectByType<SpawnEnemy>();

        GameObject bar = GameObject.Find("BossHealth");


        if (bar != null)
        {

            healthFill = bar.GetComponent<Image>();

        }
        

    }


    bool HasSpawnedstage1Enemies = false;
    bool hasSpawnedStage2Eneimes = false;

    void Update()
    {

        

        if (isDead)
        {

            return;

        }

        float distance = Vector3.Distance(transform.position, player.transform.position);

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

        if(healthFill != null)
        {

            healthFill.fillAmount = health / maxHealth;

        }

        if(health < 200)
        {

            phase = 2;

        }

        if (!HasSpawnedstage1Enemies)
        {
            

            if (health < 400)
            {

                HasSpawnedstage1Enemies = true;
                spawnEnemy.SpawnEnemy1Boss(10);

            }

            

        }

        if (!hasSpawnedStage2Eneimes)
        {

            if(health < 175)
            {

                hasSpawnedStage2Eneimes = true;
                spawnEnemy.SpawnEnemy1Boss(17);


            }

        }



        if(health <= 0)
        {

            hasBossDied = true;

        }
    }




    private IEnumerator AttackLoop()
    {

        while (!isDead)
        {

            float distance = Vector3.Distance(transform.position, player.position);

            if(distance <= attackRange)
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

        if (phase == 1)
        {

            Vector3 spawnPos = transform.position + Vector3.up + transform.forward * 5.5f;
            GameObject shot = Instantiate(Projectile, spawnPos, transform.rotation);

            Rigidbody rb = shot.GetComponent<Rigidbody>();
            rb.AddForce(shot.transform.forward * 25f, ForceMode.Impulse);

        }
        else if (phase == 2)
        {

            attackRange = 2f;
            Destroy(gameObject.GetComponent<BoxCollider>());

            float Distance = Vector3.Distance(transform.position, player.position);
            if (Distance <= attackRange)
            {
                playerM.takeDamage(25);
            }


            agent.speed = 50f; 
            agent.acceleration = 50f;
            
            


        }
    }



    public void TakeDamage(float damage)
    
    {

        if (isDead)
        {
            return;

        }


        health -= damage;

        if(health <= 0f)
        {

            die();

        }

    
    }

    void die()
    {

        isDead = true;
        StopAllCoroutines();
        agent.isStopped = true;
        Destroy(gameObject, 0.5f);

    }

}
