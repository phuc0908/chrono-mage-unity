using UnityEngine;

public class LightningBolt : MonoBehaviour
{
    [SerializeField] private int damage = 30;
    [SerializeField] private float lifeTime = 1f;

    private void Start()
    {
        // Tự hủy sau khi diễn xong animation
        Destroy(gameObject, lifeTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
            }
        }
    }
}
