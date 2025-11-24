using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float patrolSpeed = 2f;
    [SerializeField] private float chaseSpeed = 4f;
    [SerializeField] private float detectionRange = 5f;
    
    [Header("Attack")]
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private float attackCooldown = 1f;
    [SerializeField] private int attackDamage = 15;
    
    private Transform player;
    private Rigidbody2D rb;
    private float attackTimer;
    private Vector2 patrolDirection = Vector2.right;
    private bool isChasing;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);
        
        isChasing = distanceToPlayer < detectionRange;
        attackTimer -= Time.deltaTime;

        if (isChasing)
        {
            Chase();
            if (distanceToPlayer < attackRange && attackTimer <= 0)
                Attack();
        }
        else
        {
            Patrol();
        }
    }

    void Patrol()
    {
        rb.velocity = new Vector2(patrolDirection.x * patrolSpeed, rb.velocity.y);
    }

    void Chase()
    {
        Vector2 direction = (player.position - transform.position).normalized;
        rb.velocity = new Vector2(direction.x * chaseSpeed, rb.velocity.y);
        
        if (direction.x != 0)
            transform.localScale = new Vector3(Mathf.Sign(direction.x), 1, 1);
    }

    void Attack()
    {
        attackTimer = attackCooldown;
        Health playerHealth = player.GetComponent<Health>();
        if (playerHealth != null)
            playerHealth.TakeDamage(attackDamage);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
}