using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private float deathAnimationTime = 0.5f;

    private int currentHealth;
    private bool isDead = false;
    private Animator animator;

    private void Start()
    {
        currentHealth = maxHealth;
        animator = GetComponent<Animator>();
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        if (currentHealth < 0)
            currentHealth = 0;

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

        Destroy(gameObject, deathAnimationTime);
    }
}
