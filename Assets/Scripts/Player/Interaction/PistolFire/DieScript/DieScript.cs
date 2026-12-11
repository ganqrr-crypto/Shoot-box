using UnityEngine;

public class DieScript : MonoBehaviour
{

    public bool hasPlayerDied;

    private ControlPanelManager CPM;
    private PlayerMovement PM;


    public float alpha = 0f;
    public GameObject DSCanvas;
    private CanvasGroup DSCanvasGroup;

    void Start()
    {
        PM = FindAnyObjectByType<PlayerMovement>();
        CPM = FindAnyObjectByType<ControlPanelManager>();
        DSCanvasGroup = DSCanvas.GetComponent<CanvasGroup>();

    }

    void Update()
    {

        if (hasPlayerDied)
        {

            alpha = 1f;

            Debug.Log("Player died");

            CPM.PauseTime();
            PM.canMove  = false;


        }

        DSCanvasGroup.alpha = Mathf.MoveTowards(DSCanvasGroup.alpha, alpha, 2f * Time.unscaledDeltaTime);



        if (DSCanvasGroup.alpha <= 0f) {
        
            DSCanvasGroup.blocksRaycasts = false;
            DSCanvasGroup.interactable = false;
        }
        else
        {

            DSCanvasGroup.blocksRaycasts = true;
            DSCanvasGroup.interactable = true;
        }
        
    }


    

}
