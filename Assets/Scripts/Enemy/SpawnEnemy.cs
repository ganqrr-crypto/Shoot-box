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

    private Raycast rayScript;
    public Transform[] spawnPoints;

    public int round = -1;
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
        

        if (round == 0 && !hasSpawnedR0)
        {

                hasSpawnedR0 = true;
                SpawnEnemies(10);
           

        }
        if(round == 1 && !hasSpawnedR1)
        {

                hasSpawnedR1 = true;
                SpawnEnemies(10);
                StartCoroutine(Delay1());
           
        }
        if(round == 2 && !hasSpawnedR2)
        {

            hasSpawnedR2 = true;
            SpawnEnemies(20);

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


}