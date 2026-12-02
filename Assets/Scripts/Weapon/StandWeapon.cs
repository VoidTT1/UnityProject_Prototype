using System.Collections;
using UnityEngine;



public class StandWeapon : MonoBehaviour, IUpgradeableWeapon
{
    [SerializeField] private Transform _attackPoint;
    [SerializeField] private LayerMask _enemyLay;

    [Header("Values")]
    [SerializeField] private float _comboBreakTime = 5f;
    [SerializeField] private float _attackLockTime = 0.5f;
    [SerializeField] private float _coldown = 1f;

    [Header("DataBase")]
    [SerializeField] private DataBase data;
    [SerializeField] private BoostValue boost;

    public float _damage = 25f;
    private float _attackRange = 0.5f;


    private int _comboSteps = 0;
    private float _lastAttackTime = -999f;

    private bool canAttack = true;
    private bool isTaken;

    private Player player;

    public int WeaponId => data.id;

    private void Awake()
    {
        player = GetComponentInParent<Player>();
        player = GetComponent<Player>();
        RecalculateStats();
    }

    private void OnEnable()
    {
        if (player == null)
            player = GetComponent<Player>();
        player = GetComponentInParent<Player>();

        canAttack = true;
        RecalculateStats();
    }

    private void Update()
    {
        if (!isTaken)
            return;

        if (Input.GetMouseButtonDown(0))
        {
            Attack();
        }
    }

    private void Attack()
    {
        if (!canAttack)
            return;

        TryAnimAttack();
        if (_attackPoint != null)
        {
            Collider2D[] hitEnemy = Physics2D.OverlapCircleAll(_attackPoint.position, _attackRange, _enemyLay);

            foreach (Collider2D enemyCol in hitEnemy)
            {
                EnemyHealth health = enemyCol.GetComponent<EnemyHealth>();
                if (health != null)
                    health.ApplyDamage(_damage);
            }
        }



        float delay = (_comboSteps == 3) ? _coldown : _attackLockTime;
        StartCoroutine(Cooldown(delay));
    }

    private void TryAnimAttack()
    {
        if (Time.time - _lastAttackTime > _comboBreakTime)
            _comboSteps = 0;

        _comboSteps++;
        if (_comboSteps > 3)
            _comboSteps = 1;

        _lastAttackTime = Time.time; 
        if (player !=null)
            player.AttackAnim(_comboSteps);
    }

    private IEnumerator Cooldown(float delay)
    {
        canAttack = false;
        yield return new WaitForSeconds(delay);
        canAttack = true;

        if (delay >= _coldown)
            _comboSteps = 0;
    }


    private void RecalculateStats()
    {
        float baseDamage = data != null ? data.damage : 25f;
        float baseRange = data != null ? data.range : 0.5f;

        _damage = baseDamage + (boost != null ? boost.bonusDamage : 0f);
        _attackRange = baseRange + (boost != null ? boost.bonusRange : 0f);
    }

    public void ApplyUpgrade(BoostValue value)
    {
        boost = value;
        RecalculateStats();
    }

    public void UpgradeDamage()
    {
        if (boost == null)
            boost = new BoostValue();

        boost.level++;

        float step = data != null ? data.damageLevel : 2f;
        boost.bonusDamage += step;

        RecalculateStats();
    }





    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(_attackPoint.position, _attackRange);
    }

    public void IsTaken(bool state)
    {
        isTaken = state;
    }
}