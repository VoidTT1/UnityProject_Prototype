//using UnityEngine;
//using System.Collections;
//using UnityEngine.UI;
//public class PlayerHealth : MonoBehaviour
//{
//    //По сути то же самое что и EnenmyHealth :/

//    public static float RMH = -1f;

//    [Header("Health")]
//    [SerializeField] private float baseMaxHealth = 500f;
//    [SerializeField] private Image hpBar;

//    private Player player;

//    private string _hurtAnim = "Hurt";
//    private string _detahAnim = "Death";

//    private float currentHealth;
//    private float maxHealth;
//    private bool isDead;


//    //public float CurrentHealth => currentHealth;
//    //public float MaxHealth => maxHealth;


//    private void Awake()
//    {
//        maxHealth = RMH > 0f ? RMH : baseMaxHealth;
//        currentHealth = maxHealth;

//        if (hpBar != null)
//            hpBar.fillAmount = 1f;
        
//        player = GetComponent<Player>();
//    }

//    public void ApplyDamage(float amount)
//    {
//        if (isDead)
//            return;


//        currentHealth -= amount;
//        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);
//        player._animator.SetTrigger("Hurt");

//        if (hpBar != null)
//            hpBar.fillAmount = currentHealth / maxHealth;

//        Debug.Log($"<color=gray>{name} took {amount} damage, {currentHealth} HP left</color>");

//        if (currentHealth <= 0f)
//            Die();
//    }

//    private void Die()
//    {
//        if (isDead)
//            return;
//        player._animator.SetTrigger(_detahAnim);
//        isDead = true;
        

//        Debug.Log($"<color=green>{name} died</color>");
//        Time.timeScale = 0f;
//    }

//}
