using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Raycast : MonoBehaviour
{



    [SerializeField] LayerMask TestLayermask;
    public GameObject InteractText;

    public GetPistolFromGround GPFG;

    public bool isPistolInInventory = false;

    public Camera playerCamera;

    public GameObject CrankPivot;
    public float CrankPivotCurrentZ;
    public float crankPivotCurrentZAdditoner = 0;

    public bool canRotateCrank = true;
    public int crankLevel = 0;

    public bool isCrankPulled = true;

    private SpawnEnemy SE;

    private PistolFireMechanicScript PFM;



    public int[] killstofinishround = { 10, 30, 50, 80, 110, 145, 190, 240, 300, 370, 450 };

    private bool crankReady = true;
    public bool roundactive = false;
    public float crankrotangle = 30f;

    void Start()
    {
        CrankPivotCurrentZ = CrankPivot.transform.rotation.z;

        SE = FindAnyObjectByType<SpawnEnemy>();

        PFM = FindAnyObjectByType<PistolFireMechanicScript>();
    }

    void Update()
    {

        checkroundend();




        bool lookingAtCube = false;

        if (Mouse.current.leftButton.wasPressedThisFrame)
            if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out RaycastHit hit, 5f))
            {
                Button button = hit.collider.GetComponent<Button>();
                if (button != null)
                {
                    button.onClick.Invoke();
                }
            }

        int mask = ~LayerMask.GetMask("Player");
        if (Physics.Raycast(transform.position, transform.TransformDirection(Vector3.forward), out RaycastHit hitInfo, 20f, mask, QueryTriggerInteraction.Ignore)) 
        {

            if (hitInfo.collider.CompareTag("Cube"))
            {
                if (InteractText != null)
                {
                    InteractText.SetActive(true);
                }
                lookingAtCube = true;

                //Debug.Log("Tag check working");

                if (Keyboard.current.eKey.wasPressedThisFrame)
                {

                    Destroy(hitInfo.collider.gameObject);
                    lookingAtCube = false;

                }

            }

            if (Keyboard.current.fKey.wasReleasedThisFrame)
            {

                if (hitInfo.collider.CompareTag("GroundPistol"))
                {
                    if (GPFG != null)
                    {

                        GPFG.GetPistol();

                    }


                }

            }

            if (hitInfo.collider.CompareTag("Crank"))
            {

                if (Keyboard.current.fKey.wasPressedThisFrame)
                {


                    if (canRotateCrank)
                    {
                        if (crankLevel < 11)
                        {

                            if (crankReady)
                            {

                                pullcrank();

                            }

                        }

                    }
                }



            }
            if (hitInfo.collider.CompareTag("SR"))
            {

                if (Keyboard.current.fKey.wasPressedThisFrame)
                {


                    if (!SE.hasRoundStarted)
                    {








                    }
                }

            }


            //Debug.Log("Hit Somehting");
            //Debug.DrawRay(transform.position, transform.forward * hitInfo.distance, Color.red);

        }
        else
        {
            //Debug.Log("Hit Nothing");
            //Debug.DrawRay(transform.position, transform.forward * 20, Color.green);
        }
        if (InteractText != null)
        {
            InteractText.SetActive(lookingAtCube);
        }
    }


    void checkroundend()
    {

        if (!roundactive)
        {
            return;
        }

        int index = SE.round - 1; 
        if(index < killstofinishround.Length && PFM.kills >= killstofinishround[index])
        {

            roundactive = false;
            crankReady = true;
            SE.hasRoundStarted = false;

        }


    }

    void pullcrank()
    {

        crankReady = false;
        roundactive = true;
        crankLevel++;
        SE.round++;
        SE.hasRoundStarted = true;
        CrankPivot.transform.Rotate(0f, 0f, crankrotangle);

        PFM.UpgradeForNewRound();


    }
}
