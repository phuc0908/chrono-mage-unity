using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private float deathAnimationTime = 0.5f;

    [SerializeField] private HealthBar healthBar; // Kéo thanh máu riêng của Boss vào đây

    private int currentHealth;
    private bool isDead = false;
    public bool IsDead => isDead; // Thêm dòng này
    private Animator animator;

    private void Start()
    {
        currentHealth = maxHealth;
        animator = GetComponent<Animator>();

        if (healthBar != null)
        {
            healthBar.UpdateHealthBar(currentHealth, maxHealth);
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        if (currentHealth < 0)
            currentHealth = 0;

        if (healthBar != null)
        {
            healthBar.UpdateHealthBar(currentHealth, maxHealth);
        }

        if (currentHealth == 0)
        {
            Die();
        }
    }

    private void Die()
    {
        isDead = true;

        if (animator != null)
            animator.SetTrigger("die");

        // Tắt movement
        EnemyMovement movement = GetComponent<EnemyMovement>();
        if (movement != null)
            movement.enabled = false;

        // Tắt collider
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
            col.enabled = false;

        // Tắt damage zone
        EnemyTriggerDamage damageZone = GetComponentInChildren<EnemyTriggerDamage>();
        if (damageZone != null)
            damageZone.gameObject.SetActive(false);

        if (healthBar != null)
            healthBar.gameObject.SetActive(false);

        Destroy(gameObject, deathAnimationTime);
    }
}
