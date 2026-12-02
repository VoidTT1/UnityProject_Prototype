using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Animator))]
public class EnemyAI2D : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform player;
    [SerializeField] private string playerTag = "Player";

    [Header("Detection")]
    [SerializeField] private float detectionRadius = 8f;
    [SerializeField] private float loseSightTime = 2f;
    [SerializeField] private LayerMask obstacleMask;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 2.5f;
    [SerializeField] private float stopDistance = 1.2f;

    [Header("Attack")]
    [SerializeField] private Transform attackPoint;
    [SerializeField] private float attackRadius = 0.6f;
    [SerializeField] private float attackDamage = 10f;
    [SerializeField] private float attackCooldown = 1.1f;
    [SerializeField] private float attackWindup = 0.25f;
    [SerializeField] private LayerMask playerMask;

    [Header("Animation")]
    [SerializeField] private Animator animator;
    [SerializeField] private string walkBool = "Walk";
    [SerializeField] private string attackTrigger = "Attack";

    private Rigidbody2D rb;
    private Vector2 homePos;
    private float loseSightTimer;
    private float nextAttackTime;
    private bool isAttacking;
    private bool isChasing;
    private bool facingRight = true;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (animator == null) animator = GetComponent<Animator>();
        homePos = transform.position;
    }

    private void Start()
    {
        if (player == null)
            FindPlayer();
    }

    private void Update()
    {
        if (player == null)
        {
            FindPlayer();
            SetMoveAnimation(false);
            return;
        }

        float dist = Vector2.Distance(transform.position, player.position);
        bool seesPlayer = dist <= detectionRadius && HasLineOfSight();

        if (seesPlayer)
        {
            isChasing = true;
            loseSightTimer = loseSightTime;

            if (dist <= stopDistance)
                TryAttack();
        }
        else if (isChasing)
        {
            loseSightTimer -= Time.deltaTime;
            if (loseSightTimer <= 0f)
                isChasing = false;
        }
    }

    private void FixedUpdate()
    {
        if (isAttacking || player == null)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            return;
        }

        if (isChasing)
        {
            float dist = Vector2.Distance(transform.position, player.position);

            if (dist > stopDistance)
            {
                Vector2 dir = ((Vector2)player.position - rb.position).normalized;
                rb.linearVelocity = new Vector2(dir.x * moveSpeed, rb.linearVelocity.y);
                Face(dir.x);
                SetMoveAnimation(true);
            }
            else
            {
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
                SetMoveAnimation(false);
            }
        }
        else
        {
            Vector2 homeDir = homePos - rb.position;
            if (homeDir.magnitude > 0.1f)
            {
                homeDir.Normalize();
                rb.linearVelocity = new Vector2(homeDir.x * (moveSpeed * 0.5f), rb.linearVelocity.y);
                Face(homeDir.x);
                SetMoveAnimation(true);
            }
            else
            {
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
                SetMoveAnimation(false);
            }
        }
    }

    private void FindPlayer()
    {
        GameObject go = GameObject.FindGameObjectWithTag(playerTag);
        if (go != null)
            player = go.transform;
    }

    private bool HasLineOfSight()
    {
        if (obstacleMask.value == 0 || player == null)
            return true;

        Vector2 origin = attackPoint != null ? (Vector2)attackPoint.position : rb.position;
        Vector2 target = player.position;
        Vector2 dir = target - origin;
        float dist = dir.magnitude;

        if (dist <= 0.01f)
            return true;

        RaycastHit2D hit = Physics2D.Raycast(origin, dir.normalized, dist, obstacleMask);
        return hit.collider == null || hit.transform == player;
    }

    private void TryAttack()
    {
        if (isAttacking || Time.time < nextAttackTime)
            return;

        StartCoroutine(AttackRoutine());
    }

    private IEnumerator AttackRoutine()
    {
        isAttacking = true;
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);

        if (animator != null)
            animator.SetTrigger(attackTrigger);

        yield return new WaitForSeconds(attackWindup);
        DealDamage();

        nextAttackTime = Time.time + attackCooldown;
        yield return new WaitForSeconds(Mathf.Max(0f, attackCooldown - attackWindup));

        isAttacking = false;
    }

    private void DealDamage()
    {
        if (attackPoint == null)
            return;

        Collider2D[] hits = Physics2D.OverlapCircleAll(attackPoint.position, attackRadius, playerMask);
        foreach (Collider2D hit in hits)
        {
            var hp = hit.GetComponent<Player>();
            if (hp != null)
                hp.ApplyDamage(attackDamage);
        }
    }

    private void Face(float xDir)
    {
        if (Mathf.Abs(xDir) < 0.01f)
            return;

        bool shouldFaceRight = xDir < 0f;
        if (shouldFaceRight == facingRight)
            return;

        facingRight = shouldFaceRight;
        Vector3 s = transform.localScale;
        s.x = Mathf.Abs(s.x) * (facingRight ? 1f : -1f);
        transform.localScale = s;
    }

    private void SetMoveAnimation(bool moving)
    {
        if (animator == null)
            return;

        animator.SetBool(walkBool, moving);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);

        if (attackPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
        }
    }
}