using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;


public class HealthBar : MonoBehaviour
{
    
    public Slider slider;

    public void SetMaxHealth(int Health)
    {
        slider.value = Health;
        slider.maxValue = Health;
    }

    public void SetHealth(int health)
    {
        slider.value = health;
    }
}