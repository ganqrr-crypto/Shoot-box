using System.Collections;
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

    bool hasSpawnedR0;
    bool hasSpawnedR1;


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


        if (hasRoundStarted && !hasSpawnedR0)
        {

            hasSpawnedR0 = true;
            SpawnEnemies(10);

        }
        if(isCrank0Completed && hasRoundStarted && !hasSpawnedR1)
        {

            hasSpawnedR1 = true;
            SpawnEnemies(10);
            StartCoroutine(Delay1());
        }





        if (PFM.kills == 10 && !isCrank0Completed)
        {

            hasRoundStarted = false;
            isCrank0Completed = true;
            rayScript.isCrankPulled = false;
            
        }
        else if (PFM.kills == 20 && !isCrank1Completed)
        {
            rayScript.isCrankPulled = false;
            hasRoundStarted = false;
            isCrank1Completed = true;

        }




    }

    private IEnumerator Delay1() 
    {

        yield return new WaitForSeconds(10);

        SpawnEnemies(5);

        yield return new WaitForSeconds(5);

        SpawnEnemies(5);


    }

    



    void SpawnEnemies(int howMany) {

        for (int i = 0; i < howMany; i++) {

            int index = Random.Range(0, spawnPoints.Length);
            Instantiate(Enemy, spawnPoints[index].position, spawnPoints[index].rotation);
        
        }

    }


}