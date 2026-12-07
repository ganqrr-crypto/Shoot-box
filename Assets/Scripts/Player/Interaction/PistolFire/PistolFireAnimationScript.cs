using UnityEngine;
using UnityEngine.InputSystem;

public class PistolFire : MonoBehaviour
{

    [SerializeField] private Animator animator;

    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {

            animator.SetTrigger("Fire");

        }
    }
}
