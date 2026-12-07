using UnityEngine;
using UnityEngine.InputSystem;

public class GetPistolFromGround : MonoBehaviour
{

    [SerializeField] public bool isPistolEquipped;
    public GameObject GroundPistol;
    public GameObject PlayerPistol;

    public Raycast RaycastScript;


    void Start()
    {
        
    }


    void Update()
    {


        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            TogglePistol();

        }
    }

    public void GetPistol()
    {
        isPistolEquipped= true;
        RaycastScript.isPistolInInventory = true;
        GroundPistol.SetActive(false);
        PlayerPistol.SetActive(true);


    }

    public void TogglePistol()
    {

        if (isPistolEquipped){

            UnequipPistol();

        }
          


        else
        {
            EquipPistol();
        }
 
    }

    public void UnequipPistol()
    {
        isPistolEquipped = false;

        if (RaycastScript.isPistolInInventory)
        {
            PlayerPistol.SetActive(false);

        }
    }
    public void EquipPistol()
    {

        isPistolEquipped = true;
        if (RaycastScript.isPistolInInventory)
        {
            PlayerPistol.SetActive(true);
        }


    }

    
}
