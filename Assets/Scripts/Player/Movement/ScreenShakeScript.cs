using UnityEngine;

public class ScreenShakeScript : MonoBehaviour
{


 
    private float shakeTimeLeft = 0f;
    private float currentAmount  = 0f;
    private Vector3 initialPosition;


    private void Awake()
    {
        
        initialPosition = transform.localPosition;

    }

    void Update()
    {

        if (shakeTimeLeft > 0f) {

            shakeTimeLeft -= Time.unscaledDeltaTime;
            transform.localPosition = initialPosition + Random.insideUnitSphere * currentAmount;

        }
        else
        {

            transform.localPosition = initialPosition;

        }

        
    }

    public void Shake(float amount, float duration)
    {

        currentAmount = amount;
        shakeTimeLeft = duration;

    }
}
