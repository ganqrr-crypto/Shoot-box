using UnityEngine;
using UnityEngine.InputSystem;

public class PistolFireMechanicScript : MonoBehaviour
{

    public GetPistolFromGround GPFG;

    void Start()
    {

    }


    void Update()
    {

        if (GPFG.isPistolEquipped)
        {

            if (Mouse.current.leftButton.wasPressedThisFrame)
            {

                if (Physics.Raycast(transform.position, transform.TransformDirection(Vector3.forward), out RaycastHit hitInfo, 1000f))
                {

                    if (hitInfo.collider.CompareTag("Cube"))
                    {

                        //Destroy(hitInfo.collider.gameObject);
                        Debug.Log("Shot Cube");

                    }


                }


            }
        }
    }
}
