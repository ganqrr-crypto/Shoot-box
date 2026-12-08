using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;


public class SkillTreeManager : MonoBehaviour, IPointerClickHandler
{

    private CanvasGroup canvasgroup;

    public UnityEvent onMiddleClick;
    
    public GameObject SkillDesc;
    public float fadeSpeed = 2f;
    float Alpha = 0f;
    bool isFadedIn = false;

    private Image image;
    private PlayerMovement PM;
  
    private void Awake()
    {
        canvasgroup = SkillDesc.GetComponent<CanvasGroup>();

        image = GetComponent<Image>();
    }

    private void Start()
    {
        PM = FindAnyObjectByType<PlayerMovement>();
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

        image.color = Color.yellow;

        if (gameObject.CompareTag("Dash")){

            PM.isDashUnlocked = true;

        }
        else if (gameObject.CompareTag("DoubleJump"))
        {

            PM.EnableDoubleJump();

        }

    }
    public void makeSquareNormal()
    {

        image.color = Color.grey;

        if (gameObject.CompareTag("Dash"))
        {
            PM.isDashUnlocked = false;
        }
        else if (gameObject.CompareTag("DoubleJump"))
        {

            PM.DisableDoubleJump();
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
