using UnityEngine;
using System.Collections;
using UnityEngine.UI;
public class EnemyHealth : MonoBehaviour
{
    public static float RMH = -1f;

    [Header("Health")]
    [SerializeField] private float baseMaxHealth = 500f;
    [SerializeField] private Image hpBar;



    private float currentHealth;
    private float maxHealth;
    private bool isDead;
    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    private void Awake()
    {
        maxHealth = RMH > 0f ? RMH : baseMaxHealth;
        currentHealth = maxHealth;

        if (hpBar != null)
            hpBar.fillAmount = 1f;
    }

    public void ApplyDamage(float amount)
    {
        if (isDead) 
            return;

        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);

        if (hpBar != null)
            hpBar.fillAmount = currentHealth / maxHealth;

        if (currentHealth <= 0f)
            Die();
    }

    private void Die()
    {
        if (isDead)
            return;
        isDead = true;

        Destroy(gameObject);
    }

}
