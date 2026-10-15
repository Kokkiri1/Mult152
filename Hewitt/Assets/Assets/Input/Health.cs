using UnityEngine;
using UnityEngine.UI;

public class Health : MonoBehaviour
{
    public Slider healthSlider;
    public int maxHealth = 100;
    public int currentHealth;

   

    void Start()
    {
        currentHealth = maxHealth;
        healthSlider.maxValue = maxHealth = 100;
        healthSlider.value = currentHealth;
    }


    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        healthSlider.value = currentHealth;

        if(currentHealth <= 0)
        {
            Death();
        }
    }


    void Death()
    {
        Debug.Log(gameObject.name + " died");
        Destroy(gameObject);
        
    }
}
