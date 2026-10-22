using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Health : MonoBehaviour
{
    public Slider healthSlider;
    public int maxHealth = 100;
    public int currentHealth;
    public Image healthFill;

    public TMP_Text healthText;
   

    void Start()
    {
        currentHealth = maxHealth;
        healthSlider.maxValue = maxHealth = 100;
        healthSlider.value = currentHealth;

        healthFill.color = Color.green;

        UpdateHealthUI();
    }


    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        UpdateHealthUI();

        healthSlider.value = currentHealth;

        

        if(currentHealth <= 0)
        {
            Death();
        }
    }

    private void UpdateHealthUI()
    {
        healthSlider.value = currentHealth;

        healthText.text = "HP " + currentHealth + " / " + maxHealth;

        healthFill.color = Color.Lerp(Color.red, Color.green,currentHealth/(float)maxHealth);


    }


    void Death()
    {
        Debug.Log(gameObject.name + " died");
        GameManager.Instance.GameOver();
        //Destroy(gameObject)
        
    }
}
