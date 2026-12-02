using UnityEngine;
using UnityEngine.UI;


[RequireComponent(typeof(Rigidbody2D), typeof(CapsuleCollider2D))]
public class Player : MonoBehaviour
{


    public static float RMH = -1f;

    private Rigidbody2D rb;

    [SerializeField] [Range(2.0f, 8.0f)] private float speed = 4.0f;
    private float speed1 = 4.0f;

    [SerializeField] [Range(4.0f,12.0f)] private float sprint = 8.0f;

    [SerializeField] [Range(10.0f, 20.0f)] private float jumpForce = 16.0f;
    [SerializeField] LayerMask _layer;

    [SerializeField] private GameObject _menu;

    [Header("Health")]
    [SerializeField] private float baseMaxHealth = 500f;
    [SerializeField] private Image hpBar;

    public Animator _animator;
    private string _walkAnim = "Walk";
    private string _runAnim = "Run";
    private string _hurtAnim = "Hurt";
    private string _detahAnim = "Death";
    //private string _attacAnim = "Attack";

    private IUpgradeableWeapon currentWeapon;

    private float currentHealth;
    private float maxHealth;
    private bool isDead;
    private UIManager uiManager;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;


    CapsuleCollider2D cc;

    private void Awake()
    {
        _animator.SetBool("isHasStandart", true);

        maxHealth = RMH > 0f ? RMH : baseMaxHealth;
        currentHealth = maxHealth;

        GameObject uimanagerObj = GameObject.FindGameObjectWithTag("UIManager");
        uiManager = uimanagerObj.GetComponent<UIManager>();

        if (hpBar != null)
            hpBar.fillAmount = 1f;
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        cc = GetComponent<CapsuleCollider2D>();
    }

    private void Update()
    {

        if (isDead)
            return;
            
        

        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");


        rb.linearVelocity = new Vector2(horizontal * speed, rb.linearVelocity.y);

        Vector2 checkPos = new Vector2(
                cc.bounds.center.x,
                cc.bounds.min.y - 0.05f
        );
        bool isGrounded = Physics2D.OverlapCircle(checkPos, 0.1f, _layer);

        _animator.SetBool("isGrounded", isGrounded);
        
        if (Input.GetKey(KeyCode.LeftShift))
        {
            speed = sprint;

        }


        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (uiManager.IsAnyUIOpen)
                uiManager.CloseCurrent();

            else
                uiManager.TryOpen(_menu);
        }
        
        else if (Input.GetKeyUp(KeyCode.LeftShift))
        {
            speed = speed1;
        }

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            Jump();
        }




        if (horizontal > 0)
        {
            transform.localScale = new Vector3(1.6635f, 1.6635f, 1.6635f);
        }
        else if (horizontal < 0)
        {
            transform.localScale = new Vector3(-1.6635f, 1.6635f, 1.6635f);
        }

        UpdateAnimation(horizontal);
    }

    public void SetWeapon(IUpgradeableWeapon weapon)
    {
        currentWeapon = weapon;
    }

    private void Jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);

        _animator.SetTrigger("Jump");
    }



    //----------------------------------
    //Health
    //----------------------------------



    public void ApplyDamage(float amount)
    {
        if (isDead)
            return;


        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);
        _animator.SetTrigger(_hurtAnim);

        if (hpBar != null)
            hpBar.fillAmount = currentHealth / maxHealth;

        Debug.Log($"<color=gray>{name} took {amount} damage, {currentHealth} HP left</color>");

        if (currentHealth <= 0f)
            Die();
    }

    private void Die()
    {
        if (isDead)
            return;

        _animator.SetTrigger(_detahAnim);

        isDead = true;


        Debug.Log($"<color=green>{name} died</color>");
    }


    //----------------------------------
    // Health
    //----------------------------------







    // Animations

    private void UpdateAnimation(float horizontal)
    {
        if (_animator == null) return;

        bool isMoving = Mathf.Abs(horizontal) > 0.01f;
        bool run = isMoving && Input.GetKey(KeyCode.LeftShift);
        bool walk = isMoving && !run;


        _animator.SetBool(_walkAnim, walk);
        _animator.SetBool(_runAnim, run);
    }

    public void AttackAnim(int index)
    {
        _animator.SetInteger("Combo", index);
        _animator.SetTrigger("Attack");
    }


    //public void SetWeapon(StandWeapon weapon)
    //{
    //    currentWeapon = weapon;
    //}
}


