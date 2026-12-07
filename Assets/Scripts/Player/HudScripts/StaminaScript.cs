using UnityEngine;
using UnityEngine.UI;

public class StaminaScript : MonoBehaviour
{

    public PlayerMovement PM;

    public Image staminaFill;

    

    void Update()
    {

        staminaFill.fillAmount = PM.stamina / PM.maxStamina;

    }
}
