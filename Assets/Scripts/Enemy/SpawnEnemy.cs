using System.Collections;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.InputSystem;
public class SpawnEnemy : MonoBehaviour
{

    public GameObject Enemy;
    public GameObject Boss1Enemy;

    public GameObject Boss1;
    private PistolFireMechanicScript PFM;

    public int[] enemiesPerRound = { 10, 10, 20, 30, 30, 40, 40, 50, 60, 70, 80 };
    private Raycast rayScript;
    public Transform[] spawnPoints;
    private int lastSpawnedRound = -1;

    public int round = 0;
    public bool hasRoundStarted = false;

    bool hasSpawnedR0;
    bool hasSpawnedR1;
    bool hasSpawnedR2;


    //Completed steps
    public bool isCrank0Completed = false;
    public bool isCrank1Completed = false;
    public bool isCrank2Completed = false;
    public bool isCrank3Completed = false;


    
   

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
        

        if(hasRoundStarted && round > lastSpawnedRound)
        {

            lastSpawnedRound = round;
            StartRound(round);

        }







    }

    private IEnumerator Delay1() 
    {

        yield return new WaitForSeconds(10);

        SpawnEnemies(5);

        yield return new WaitForSeconds(5);

        SpawnEnemies(5);


    }


    public void SpawnEnemy1Boss(int howMany)
    {

        for (int i = 0; i < howMany; i++)
        {

            int index = Random.Range(0, spawnPoints.Length);
            Instantiate(Boss1Enemy, spawnPoints[index].position, spawnPoints[index].rotation);

        }

    }

    
    void SpawnBoss1() {


        int index = Random.Range(0, spawnPoints.Length);
        Instantiate(Boss1, spawnPoints[index].position, spawnPoints[index].rotation);

    }


    void SpawnEnemies(int howMany) {

        for (int i = 0; i < howMany; i++) {

            int index = Random.Range(0, spawnPoints.Length);
            Instantiate(Enemy, spawnPoints[index].position, spawnPoints[index].rotation);
        
        }

    }




    void StartRound(int r)
    {
        if (r < enemiesPerRound.Length)
        {
            SpawnEnemies(enemiesPerRound[r]);
        }


        switch (r)
        {
            case 1:
                StartCoroutine(Delay1());
                break;

            case 4:
                SpawnEnemy1Boss(5);
                break;

            case 10:
                SpawnBoss1();
                break;
        }
    }



}