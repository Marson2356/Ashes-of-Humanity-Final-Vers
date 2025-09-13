using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GameLogic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyBrain : MonoBehaviour, IDamageable
{
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private EnemySO config;
    [SerializeField] private LayerMask _structureLayer;
    [SerializeField] private ZombieAnimationMeneger animationManager;
    [SerializeField] private float speedSmoothTime = 0.1f;

    private float currentAnimSpeed = 0f;
    private IDamageable currentTarget;
    private EnergyShield shield;
    public Transform mainTarget;

    private bool isAttacking;
    private float _baseAttackDistance;
    private float _baseStoppingDistance;
    private bool _usingShieldRange;

    private bool _isStunned = false;
    private float _stunDuration = 0f;

    private int _currentHealth;

    private bool IsDie;

    private void Awake()
    {
        mainTarget = TowerManager.Instance.GetTransform();
        if (animationManager == null)
            animationManager = GetComponentInChildren<ZombieAnimationMeneger>();
    }

    private void Start()
    {
        agent.speed = config.speed;
        _baseAttackDistance = config.attackDistance;
        _baseStoppingDistance = agent.stoppingDistance;
        _currentHealth = config.maxHealth;

        InvokeRepeating(nameof(FindBestTarget), 0f, 0.5f);
        animationManager.PlayIdle();
        shield = FindObjectOfType<EnergyShield>();
    }

    private void Update()
    {
        if (StunRealization()) return; 

        if (currentTarget != null)
            agent.SetDestination(currentTarget.GetPosition());
        else
            agent.SetDestination(mainTarget.position);

        float targetSpeed = Mathf.Clamp01(agent.velocity.magnitude / config.speed);
        currentAnimSpeed = Mathf.Lerp(currentAnimSpeed, targetSpeed, Time.deltaTime / speedSmoothTime);
        animationManager.SetSpeed(currentAnimSpeed);

        if (currentAnimSpeed > 0.01f)
            animationManager.PlayMove();
        else
            animationManager.PlayIdle();

        if (!isAttacking && currentTarget != null)
            StartCoroutine(AttackRoutine());
    }

    private void FindBestTarget()
    {
        if (shield != null && shield.IsAlive && currentTarget != shield)
        {
            SwitchTarget(shield);
            ApplyShieldRange(shield);
            return;
        }

        Collider[] hits = Physics.OverlapSphere(transform.position, config.agroRange, _structureLayer);
        List<Structure> structures = hits
            .Select(h => h.GetComponent<Structure>())
            .Where(s => s != null && s.IsAlive)
            .OrderByDescending(s => s.GetStructure().priority)
            .ToList();

        if (structures.Count > 0)
        {
            if (structures[0] != currentTarget)
                SwitchTarget(structures[0]);
        }
        else
        {
            StopAttack();
            currentTarget = null;
        }
    }

    public void SwitchTarget(IDamageable newTarget)
    {
        if (_usingShieldRange) ResetShieldRange();
        StopAttack();
        currentTarget = newTarget;

        if (newTarget is EnergyShield es)
            ApplyShieldRange(es);
    }

    private void ApplyShieldRange(EnergyShield shieldTarget)
    {
        agent.stoppingDistance = config.attackDistance;
        _usingShieldRange = true;
    }

    private void ResetShieldRange()
    {
        agent.stoppingDistance = _baseStoppingDistance;
        _usingShieldRange = false;
    }

    private IEnumerator AttackRoutine()
    {
        isAttacking = true;
        while (currentTarget != null && currentTarget.IsAlive && !_isStunned)
        {
            Vector3 targetPos = currentTarget.GetPosition();
            float dist = Vector3.Distance(transform.position, targetPos);

            if (currentTarget == shield)
                dist -= shield.GetRadius();

            if (dist <= config.attackDistance)
            {
                animationManager.PlayAttack();
                currentTarget.TakeDamage(config.damage);
                yield return new WaitForSeconds(config.attackTimer);
            }
            else
            {
                yield return null;
            }
        }
        isAttacking = false;
    }

    private void StopAttack()
    {
        isAttacking = false;
        StopAllCoroutines();
    }

    public void TakeDamage(int damage)
    {
        _currentHealth -= damage;
        if (_currentHealth <= 0)
        {
            Die();
        }
    }

    public bool IsAlive => _currentHealth > 0;

    public Vector3 GetPosition() => transform.position;

    public void Die()
    {
        if (!IsDie)
        {
            IsDie = true;
            StopAttack();
            agent.enabled = false;
            animationManager.PlayDead();
            this.enabled = false;
        }
    }

    private bool StunRealization()
    {
        if (_isStunned)
        {
            _stunDuration -= Time.deltaTime;
            agent.isStopped = true;  
            StopAttack();             
            animationManager.PlayIdle();

            if (_stunDuration <= 0f)
            {
                _isStunned = false;
                agent.isStopped = false; 
            }
            return true;
        }
        return false;
    }

    public void Stun(float duration)
    {
        _isStunned = true;
        _stunDuration = duration;
    }

    private void OnDrawGizmosSelected()
    {
        if (config != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, config.agroRange);
        }
    }
}
