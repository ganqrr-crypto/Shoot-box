using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Raycast : MonoBehaviour
{
   
    void Start()
    {
        
    }

    [SerializeField] LayerMask TestLayermask;
    public GameObject InteractText;

    public GetPistolFromGround GPFG;

    public bool isPistolInInventory = false;

    public Camera playerCamera;

    void Update()
    {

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
    

        if (Physics.Raycast(transform.position, transform.TransformDirection(Vector3.forward), out RaycastHit hitInfo, 20f))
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

            if (Keyboard.current.eKey.wasReleasedThisFrame)
            {

                if (hitInfo.collider.CompareTag("GroundPistol"))
                {
                    if(GPFG != null)
                    {

                        GPFG.GetPistol();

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
}
