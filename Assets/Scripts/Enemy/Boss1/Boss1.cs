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


    

    public int phase = 1;
    bool isDead = false;

    bool isAttacking = false;

    NavMeshAgent agent;
    Transform player;
    Image healthFill;


    private void Start()
    {
        StartCoroutine(AttackLoop());
    }

    private void Awake()
    {

        agent = GetComponent<NavMeshAgent>();
        player = FindAnyObjectByType<PlayerMovement>().transform;
        playerM = FindAnyObjectByType<PlayerMovement>();


        GameObject bar = GameObject.Find("BossHealth");


        if (bar != null)
        {

            healthFill = bar.GetComponent<Image>();

        }
        

    }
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

            Vector3 spawnPos = transform.position + Vector3.up + transform.forward * 1.5f;
            GameObject shot = Instantiate(Projectile, spawnPos, transform.rotation);

            Rigidbody rb = shot.GetComponent<Rigidbody>();
            rb.AddForce(shot.transform.forward * 25f, ForceMode.Impulse);

        }
        else if (phase == 2)
        {

            attackRange = 2f;
            Destroy(gameObject.GetComponent<BoxCollider>());

            playerM.takeDamage(25);
            agent.speed = 100f; 
            agent.acceleration = 100f;
            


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
