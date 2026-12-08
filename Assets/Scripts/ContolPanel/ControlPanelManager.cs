using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class ControlPanelManager : MonoBehaviour
{

    public GameObject ControlPanelCanvas;
    private CanvasGroup ControlPanelCanvasGroup;
    bool isControlPanelEnabled;
    public bool isGamePaused;

    private PlayerMovement PM;

    public float Alpha = 0f;
    public float fadeSpeed = 2f;

    void Start()
    {

        isGamePaused = true;
        Time.timeScale = 1.0f;

        PM = FindAnyObjectByType<PlayerMovement>();

        ControlPanelCanvasGroup = ControlPanelCanvas.GetComponent<CanvasGroup>();
        
    }

    void Update()
    {

        ControlPanelCanvasGroup.alpha = Mathf.MoveTowards(ControlPanelCanvasGroup.alpha, Alpha, fadeSpeed * Time.unscaledDeltaTime);


        if (ControlPanelCanvasGroup.alpha <= 0f)
        {

            ControlPanelCanvasGroup.blocksRaycasts = false;
            ControlPanelCanvasGroup.interactable = false;

        }
        else
        {

            ControlPanelCanvasGroup.blocksRaycasts = true;
            ControlPanelCanvasGroup.interactable = true;
        }

        if (Keyboard.current.mKey.wasPressedThisFrame)
        {



            if (isControlPanelEnabled)
            {

                ExitPanel();
             

            }
            else
            {
                isControlPanelEnabled = true;
                Alpha = 1f;
                PauseTime();
                PM.canMove = false;
            }


        }

        
    }

    public void PauseTime()
    {

        isGamePaused = true;
        Time.timeScale = 0.0f;
        AudioListener.pause = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

    }

    public void ResumeTime()
    {

        isGamePaused = false;   
        Time.timeScale= 1.0f;
        AudioListener.pause = false;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible= false;

    }

    public void ExitPanel()
    {

        isControlPanelEnabled = false;
        Alpha = 0f;
        ResumeTime();
        PM.canMove = true;

    }


}
