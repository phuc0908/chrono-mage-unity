using UnityEngine;

public class EnemyTriggerDamage : MonoBehaviour
{
    [SerializeField] private int damage = 20;
    [SerializeField] private float damageInterval = 1f; // Thời gian giữa các lần damage

    private float lastDamageTime = -999f;
    private PlayerHealth playerInZone;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInZone = other.GetComponentInParent<PlayerHealth>();
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInZone = null;
        }
    }

    void Update()
    {
        // Nếu Player đang trong zone và đã qua cooldown
        if (playerInZone != null && Time.time - lastDamageTime >= damageInterval)
        {
            playerInZone.TakeDamage(damage);
            lastDamageTime = Time.time;
        }
    }
}
