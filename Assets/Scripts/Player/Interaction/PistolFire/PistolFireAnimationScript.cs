using UnityEngine;
using UnityEngine.InputSystem;

public class PistolFire : MonoBehaviour
{

    [SerializeField] private Animator animator;

    public AudioSource audioSource;
    public AudioClip shootSound;


    public void PistolFireAnimation()
    {
        if (animator != null) {

            animator.ResetTrigger("Fire");
            animator.SetTrigger("Fire");

        } 
    }

    public void PistolSound()
    {
        if (audioSource != null && shootSound != null)
        {
            audioSource.PlayOneShot(shootSound);

        }
    }
}
