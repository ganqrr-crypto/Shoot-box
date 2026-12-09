using UnityEngine;

public class ProjectileScript : MonoBehaviour
{


    public float damage = 20f;

    void Start()
    {
        Destroy(gameObject, 5f);    
    }


    private void OnTriggerEnter(Collider other)
    {


        PlayerMovement player = other.GetComponent<PlayerMovement>();

        if(player != null)
        {
        
            player.takeDamage(damage);
            Destroy(gameObject);

        }
    }
}
