using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System;
public class PistolFireMechanicScript : MonoBehaviour
{

    public GetPistolFromGround GPFG;
    public PistolFire PistolFireAnimationScript;
    public TextMeshProUGUI bulletsText;


    public ScreenShakeScript screenShake;


    public float fireDelay = 0.4f;
    float nextFireTime = 0f;

    public GameObject bulletholePrefab;
    public int bullets = 8;
    float bulletRegenTime = 2f;
    float BulletsRegenleft = 0f;

    public bool hasSuperRechargeUnlocked = false;
    [SerializeField] private bool isSuperChargeOnCooldown = false;
    private float nextSuperchargeTime = 0f;
    private float superChargeCooldown = 30f;

    public int PerkPoints = 0;
    private int kills;

    TextMeshProUGUI PerkText;


    void Start()
    {


        PerkText = GameObject.Find("PerkNumber").GetComponent<TextMeshProUGUI>();
        PerkText.text = PerkPoints.ToString();


    }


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

        if (Keyboard.current.tKey.wasPressedThisFrame)
        {
            if (hasSuperRechargeUnlocked)
            {
                if (!isSuperChargeOnCooldown)
                {
                    bullets = 8;
                    nextSuperchargeTime = Time.time + superChargeCooldown;
                    isSuperChargeOnCooldown = true;
                }

            }


        }

        if(isSuperChargeOnCooldown && Time.time >= nextSuperchargeTime)
        {
            isSuperChargeOnCooldown = false;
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

                            rotation = rotation * Quaternion.Euler(0f, 0f, UnityEngine.Random.Range(0f, 360f));

                            GameObject hole = Instantiate(bulletholePrefab, position, rotation);

                            Destroy(hole, 10f);


                            if (hitInfo.collider.CompareTag("Enemy"))
                            {

                                Destroy(hitInfo.collider.gameObject);
                                kills++;

                                if(kills % 5 == 0)
                                {

                                    PerkPoints++;
                                    PerkText.text = PerkPoints.ToString();

                                }


                            }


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