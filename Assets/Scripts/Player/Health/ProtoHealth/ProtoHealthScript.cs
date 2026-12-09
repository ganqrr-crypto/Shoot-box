using UnityEngine;
using UnityEngine.UI;

public class ProtoHealthScript : MonoBehaviour
{


    private PlayerMovement PM;

    private Image ImageFill;

    private void Start()
    {
        PM = FindAnyObjectByType<PlayerMovement>();
        ImageFill = gameObject.GetComponent<Image>();
    }

    void Update()
    {

        ImageFill.fillAmount = PM.health / PM.maxHealth;
        
    }
}
