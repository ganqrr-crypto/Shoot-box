using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.InputSystem;
public class SpawnEnemy : MonoBehaviour
{

    public GameObject Enemy;
    private PistolFireMechanicScript PFM;

    private Raycast rayScript;
    public Transform[] spawnPoints;

    public int round = 0;
    public bool hasRoundStarted = false;

    bool HasfinishedSpawning0 = false;
    bool hasfinishedSpawning1 = false;


    //Completed steps
    bool isCrank0Completed = false;
    bool isCrank1Completed = false;
    bool isCrank2Completed = false;
    bool isCrank3Completed = false;

    //Cooldowns

    //15s cooldown
    public float cooldown = 15f;
    float NextUseTime = 0f;
    bool iscooldown1Complete = false;

    //

    //7s cooldown

    public float Cooldown2 = 6f;
    float nextUseTimeCD2 = 0f;
    bool hasSpawned3rd;

    void Start()
    {
        PFM = FindAnyObjectByType<PistolFireMechanicScript>();
        rayScript = FindAnyObjectByType<Raycast>();

    }


    void Update()
    {

        if (Keyboard.current.jKey.wasPressedThisFrame)
        {

           


        }

        else if(hasRoundStarted && round == 1 && !hasfinishedSpawning1)
        {

            hasfinishedSpawning1 = true;
            SpawnEnemies(10);
            NextUseTime = Time.time + cooldown;

        }


        else if(hasRoundStarted && round == 1)
        {

            if(!iscooldown1Complete && Time.time >= NextUseTime)
            {


                iscooldown1Complete = true;
                SpawnEnemies(5);
                nextUseTimeCD2 = Time.time + Cooldown2;

            }


        }
        else if(iscooldown1Complete && !hasSpawned3rd)
        {

            hasSpawned3rd = true;
            SpawnEnemies(5);


        }



        if (PFM.kills == 10)
        {

            hasRoundStarted = false;
            isCrank0Completed = true;
            rayScript.hasPulledCrank = false;
            
        }
        else if (PFM.kills == 25)
        {

            hasRoundStarted = false;
            isCrank1Completed = true;

        }




    }



    void SpawnEnemies(int howMany) {

        for (int i = 0; i < howMany; i++) {

            int index = Random.Range(0, spawnPoints.Length);
            Instantiate(Enemy, spawnPoints[index].position, spawnPoints[index].rotation);
        
        }

    }


}