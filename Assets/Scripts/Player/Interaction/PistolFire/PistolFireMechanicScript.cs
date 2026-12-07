using UnityEngine;
using UnityEngine.InputSystem;

public class PistolFireMechanicScript : MonoBehaviour
{

    public GetPistolFromGround GPFG;
    public PistolFire PistolFireAnimationScript;

    void Start()
    {

    }
    public float fireDelay = 0.4f;
    float nextFireTime = 0f;

    public GameObject bulletholePrefab;



    void Update()
    {

        if (GPFG.isPistolEquipped)
        {




            if (Mouse.current.leftButton.wasPressedThisFrame && Time.time >= nextFireTime) 
            {
                nextFireTime = Time.time + fireDelay;

                PistolFireAnimationScript.PistolFireAnimation();
                PistolFireAnimationScript.PistolSound();
                
                
                

                if (Physics.Raycast(transform.position, transform.TransformDirection(Vector3.forward), out RaycastHit hitInfo, 1000f))
                {

                    Vector3 position = hitInfo.point + hitInfo.normal * 0.1f;

                    Quaternion rotation = Quaternion.LookRotation(-hitInfo.normal);

                    rotation = rotation * Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));

                    GameObject hole = Instantiate(bulletholePrefab, position, rotation);

                    Destroy(hole, 10f);


                    if (hitInfo.collider.CompareTag("Cube"))
                    {

                        //Destroy(hitInfo.collider.gameObject);
                       // Debug.Log("Shot Cube");

                    }

                    if (hitInfo.collider.CompareTag("PistolTest"))
                    {

                        Destroy(hitInfo.collider.gameObject);

                    }


                }


            }
        }
    }
}
