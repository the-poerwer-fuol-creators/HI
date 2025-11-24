using UnityEngine;

public class CombatSystem : MonoBehaviour
{
    [Header("Attack")]
    [SerializeField] private float attackCooldown = 0.5f;
    [SerializeField] private float attackRange = 1.2f;
    [SerializeField] private int attackDamage = 10;
    [SerializeField] private Transform attackPoint;
    
    [Header("Mana")]
    [SerializeField] private float maxMana = 100f;
    [SerializeField] private float manaRegenRate = 5f;
    [SerializeField] private float spellManaCost = 30f;
    
    private float attackTimer;
    private float currentMana;
    private int facingDirection = 1;

    void Start()
    {
        currentMana = maxMana;
    }

    void Update()
    {
        UpdateFacingDirection();
        RegenerateMana();
        UpdateAttackCooldown();

        if (Input.GetMouseButtonDown(0) && attackTimer <= 0)
            Attack();

        if (Input.GetMouseButtonDown(1) && currentMana >= spellManaCost)
            CastSpell();
    }

    void UpdateFacingDirection()
    {
        facingDirection = (int)Mathf.Sign(transform.localScale.x);
    }

    void Attack()
    {
        attackTimer = attackCooldown;
        
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(
            attackPoint.position, 
            attackRange, 
            LayerMask.GetMask("Enemy")
        );

        foreach (Collider2D enemy in hitEnemies)
        {
            Health enemyHealth = enemy.GetComponent<Health>();
            if (enemyHealth != null)
                enemyHealth.TakeDamage(attackDamage);
        }
    }

    void CastSpell()
    {
        currentMana -= spellManaCost;
    }

    void RegenerateMana()
    {
        if (currentMana < maxMana)
            currentMana += manaRegenRate * Time.deltaTime;
    }

    void UpdateAttackCooldown()
    {
        attackTimer -= Time.deltaTime;
    }

    public float GetManaPercent() => currentMana / maxMana;
}