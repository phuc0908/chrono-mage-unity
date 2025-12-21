using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    public enum ItemType
    {
        Health,
        TeleportRefill,
        FireCooldown,
        AddTime
    }

    [Header("Settings")]
    public ItemType itemType;

    [Header("Values")]
    [Tooltip("Dùng cho Health")]
    public int healAmount = 200;
    
    [Tooltip("Dùng cho FireCooldown (Giảm bao nhiêu giây)")]
    public float reduceCooldownAmount = 1f;

    [Tooltip("Dùng cho AddTime (Thêm bao nhiêu giây)")]
    public float timeToAdd = 30f;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            ApplyEffect(other.gameObject);
            Destroy(gameObject);
        }
    }

    void ApplyEffect(GameObject player)
    {
        switch (itemType)
        {
            case ItemType.Health:
                PlayerHealth health = player.GetComponent<PlayerHealth>();
                if (health != null) health.Heal(healAmount);
                break;

            case ItemType.TeleportRefill:
                PlayerController controller = player.GetComponent<PlayerController>();
                if (controller != null)
                {
                    TeleportStackUI ui = FindFirstObjectByType<TeleportStackUI>();
                    if (ui != null) ui.RefillFullStack();
                }
                break;

            case ItemType.FireCooldown:
                PlayerAttack attack = player.GetComponent<PlayerAttack>();
                if (attack != null) attack.ReduceCooldown(reduceCooldownAmount);
                break;

            case ItemType.AddTime:
                LevelTimer timer = FindFirstObjectByType<LevelTimer>();
                if (timer != null) timer.AddTime(timeToAdd);
                break;
        }
    }
}
