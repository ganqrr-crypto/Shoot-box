using UnityEngine;
using UnityEngine.InputSystem;
public class SpawnEnemy : MonoBehaviour
{

    public GameObject Enemy;

    void Start()
    {
        


    }

  
    void Update()
    {

        if (Keyboard.current.jKey.wasPressedThisFrame)
        {

            Instantiate(Enemy, transform.position, transform.rotation);
            

        }
        
    }
}
