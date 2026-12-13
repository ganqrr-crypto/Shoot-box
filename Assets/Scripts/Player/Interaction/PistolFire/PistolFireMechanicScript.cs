using System;
using TMPro;

using UnityEngine;
using UnityEngine.InputSystem;
public class PistolFireMechanicScript : MonoBehaviour
{

    public GetPistolFromGround GPFG;
    public PistolFire PistolFireAnimationScript;
    public TextMeshProUGUI bulletsText;


    public ScreenShakeScript screenShake;


    private Boss boss1Script;

    public float fireDelay = 0.4f;
    float nextFireTime = 0f;

    public GameObject bulletholePrefab;
    public int bullets = 8;
    public int maxbullets = 8;
    float bulletRegenTime = 2f;
    float minbulletregTime = 0.5f;
    public float regenTimeReduction = 0.15f;
    float BulletsRegenleft = 0f;
    public float minfiredelay = 0.1f;
    public float firedelayRed = 0.03f;
    public bool hasSuperRechargeUnlocked = false;
    [SerializeField] private bool isSuperChargeOnCooldown = false;
    private float nextSuperchargeTime = 0f;
    private float superChargeCooldown = 30f;

    public int PerkPoints = 0;
    public int kills;

    TextMeshProUGUI PerkText;

    //perk text


    public Camera MainCamera;

    private GameObject PerkTextPopUp;
    private CanvasGroup PerkTextCanvasGroup;
    public float fadeSpeed = 2f;
    private float Alpha = 0f;

    private bool isFadedIn = false;

    public float perkTextCooldown = 3f;
    private float PerkTextNextTime = 0f;

    public float minSuperChargeCD = 8f;
    public float SuperChargeCooldownRed = 2f;


    void Start()
    {


        PerkText = GameObject.Find("PerkNumber").GetComponent<TextMeshProUGUI>();
        PerkText.text = PerkPoints.ToString();

        PerkTextPopUp = GameObject.Find("PerkTextCanvas");
        PerkTextCanvasGroup = PerkTextPopUp.GetComponent<CanvasGroup>();

        boss1Script = FindAnyObjectByType<Boss>();


    }





    void Update()
    {

      

        if (bullets < 8)
        {

            BulletsRegenleft -= Time.deltaTime;
            if (BulletsRegenleft <= 0f)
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
                    bullets = maxbullets;
                    nextSuperchargeTime = Time.time + superChargeCooldown;
                    isSuperChargeOnCooldown = true;
                }

            }


        }

        if (isSuperChargeOnCooldown && Time.time >= nextSuperchargeTime)
        {
            isSuperChargeOnCooldown = false;
        }


        if (GPFG.isPistolEquipped)
        {



            if (Mouse.current.leftButton.wasPressedThisFrame && Time.time >= nextFireTime)
            {


               

                if (bullets > 0)
                {

                   

                    nextFireTime = Time.time + fireDelay;

                    PistolFireAnimationScript.PistolFireAnimation();
                    PistolFireAnimationScript.PistolSound();
                    screenShake.Shake(0.05f, 0.1f);

                    bullets--;

                    int mask = ~LayerMask.GetMask("Player");

                    if (Physics.Raycast(MainCamera.transform.position, MainCamera.transform.forward, out RaycastHit hitInfo, 100f, mask, QueryTriggerInteraction.Ignore))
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

                            if (kills % 10 == 0)
                            {

                                PerkPoints++;
                                PerkText.text = PerkPoints.ToString();
                                ShowPerkText();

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

                        if (hitInfo.collider.CompareTag("Boss1"))
                        {

                            boss1Script.health -= 25;

                            if(boss1Script.health <= 0f)
                            {

                                Destroy(hitInfo.collider.gameObject);

                            }

                        }

                    }

                }



            }
        }
        bulletsText.text = bullets.ToString();


        PerkTextCanvasGroup.alpha = Mathf.MoveTowards(PerkTextCanvasGroup.alpha, Alpha, fadeSpeed * Time.unscaledDeltaTime);

        if(isFadedIn)
        {
            if(Time.time >= PerkTextNextTime)
            {

                HidePerkText();

            }
            
        }



        }


    public void UpgradeForNewRound()
    {

        maxbullets+=3;
        bullets+=2;
        fireDelay = MathF.Max(minfiredelay, fireDelay - firedelayRed);
        bulletRegenTime = Mathf.Max(minbulletregTime, bulletRegenTime - regenTimeReduction);
        superChargeCooldown = Mathf.Max(minSuperChargeCD, superChargeCooldown - SuperChargeCooldownRed);

    }
    void ShowPerkText()
    {

        Alpha = 1f;
        isFadedIn = true;
        PerkTextNextTime = Time.time + perkTextCooldown;

    }
    void HidePerkText()
    {

        Alpha = 0f;
        isFadedIn = false;
    }
    



    }