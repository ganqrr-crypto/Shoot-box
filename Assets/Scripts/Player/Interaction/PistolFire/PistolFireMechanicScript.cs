using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
public class PistolFireMechanicScript : MonoBehaviour
{

    public GetPistolFromGround GPFG;
    public PistolFire PistolFireAnimationScript;
    public TextMeshProUGUI bulletsText;


    public ScreenShakeScript screenShake;

    void Start()
    {



    }
    public float fireDelay = 0.4f;
    float nextFireTime = 0f;

    public GameObject bulletholePrefab;
    public int bullets = 8;
    float bulletRegenTime = 2f;
    float BulletsRegenleft = 0f;


    void Update()
    {

        if(bullets < 8)
        {

            BulletsRegenleft -= Time.deltaTime;
            if(BulletsRegenleft <= 0f)
            {

                bullets += 1;
                BulletsRegenleft = bulletRegenTime;
            }

        }


        if (GPFG.isPistolEquipped)
        {



                if (Mouse.current.leftButton.wasPressedThisFrame && Time.time >= nextFireTime)
                {




                    if (bullets > 0)
                    {

                        BulletsRegenleft = 1.5f;

                        nextFireTime = Time.time + fireDelay;

                        PistolFireAnimationScript.PistolFireAnimation();
                        PistolFireAnimationScript.PistolSound();
                        screenShake.Shake(0.05f, 0.1f);

                        bullets--;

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
            bulletsText.text = bullets.ToString();

        }



    }