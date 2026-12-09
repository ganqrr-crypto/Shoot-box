using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using TMPro;


public class SkillTreeManager : MonoBehaviour, IPointerClickHandler
{

    private CanvasGroup canvasgroup;

    public UnityEvent onMiddleClick;
    
    public GameObject SkillDesc;
    public float fadeSpeed = 2f;
    float Alpha = 0f;
    bool isFadedIn = false;

    private GameObject MainCameraObject;
    private PistolFireMechanicScript PFM;

    private Image image;
    private PlayerMovement PM;

    private TextMeshProUGUI PerkPointText;

   
  
    private void Awake()
    {
        canvasgroup = SkillDesc.GetComponent<CanvasGroup>();

        image = GetComponent<Image>();
    }

    private void Start()
    {
        PM = FindAnyObjectByType<PlayerMovement>();
        MainCameraObject = GameObject.Find("Main Camera");
        PFM = MainCameraObject.GetComponent<PistolFireMechanicScript>();
        PerkPointText = GameObject.Find("PerkNumber").GetComponent<TextMeshProUGUI>();
    }

    void Update()
    {

        canvasgroup.alpha = Mathf.MoveTowards(canvasgroup.alpha, Alpha, fadeSpeed * Time.unscaledDeltaTime);

        if(canvasgroup.alpha <= 0f)
        {

            canvasgroup.blocksRaycasts = false;
            canvasgroup.interactable = false;

        }
        else
        {

            canvasgroup.blocksRaycasts = true;
            canvasgroup.interactable = true;

        }
            
    }

   


    public void OnPointerClick(PointerEventData eventData)
    {

        if(eventData.button == PointerEventData.InputButton.Middle)
        {

            onMiddleClick.Invoke();

        }

    }



    public void makeSquareYellow()
    {

   
        if (PFM.PerkPoints > 0)
        {
            image.color = Color.yellow;

            if (gameObject.CompareTag("Dash"))
            {

                PM.isDashUnlocked = true;
                PFM.PerkPoints--;
                PerkPointText.text = PFM.PerkPoints.ToString();

            }
            else if (gameObject.CompareTag("DoubleJump"))
            {

                PM.EnableDoubleJump();
                PFM.PerkPoints--;
                PerkPointText.text = PFM.PerkPoints.ToString();

            }
            else if (gameObject.CompareTag("SuperCharge"))
            {

                PFM.hasSuperRechargeUnlocked = true;
                PFM.PerkPoints--;
                PerkPointText.text = PFM.PerkPoints.ToString();
            }
            else if (gameObject.CompareTag("TimeSlow"))
            {



            }
        }
    }
    public void makeSquareNormal()
    {

      

        if (gameObject.CompareTag("Dash"))
        {
            image.color = Color.grey;

            if (PM.isDashUnlocked)
            {

                PM.isDashUnlocked = false;
                PFM.PerkPoints++;
                PerkPointText.text = PFM.PerkPoints.ToString();


            }
        }
        else if (gameObject.CompareTag("DoubleJump"))
        {
            if(PM.maxJumps == 2)
            {

                PM.DisableDoubleJump();
                PFM.PerkPoints++;
                PerkPointText.text = PFM.PerkPoints.ToString();
            }
  
        }
        else if (gameObject.CompareTag("SuperCharge"))
        {
            if (PFM.hasSuperRechargeUnlocked)
            {

                PFM.hasSuperRechargeUnlocked = false;
                PFM.PerkPoints++;
                PerkPointText.text = PFM.PerkPoints.ToString();
            }

          
        }
    }
    public void FadeIn()
    {

        Alpha = 1f;

    }

    public void FadeOut()
    {

        Alpha = 0f;

    }


    public void toggleFade()
    {

        if (isFadedIn)
        {
            isFadedIn = false;
            FadeOut();

        }
        else
        {
            isFadedIn = true;
            FadeIn();
        }


    }
}
