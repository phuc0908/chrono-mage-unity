using UnityEngine;

public class ArrowProjectile : MonoBehaviour
{
    [Header("Settings")]
    public float speed = 12f;
    public int damage = 20;
    public float maxDistance = 15f;

    private Vector3 startPosition;

    private void Start()
    {
        startPosition = transform.position;
        Destroy(gameObject, 5f);
    }

    private void Update()
    {
        // Di chuyển
        transform.Translate(Vector3.right * speed * Time.deltaTime);

        // Nếu bay quá tầm xa quy định thì biến mất
        if (Vector2.Distance(startPosition, transform.position) >= maxDistance)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Nếu trúng Player
        if (other.CompareTag("Player"))
        {
            PlayerHealth player = other.GetComponentInParent<PlayerHealth>();
            if (player != null)
            {
                player.TakeDamage(damage);
            }
            Destroy(gameObject);
        }
        else if (other.CompareTag("Ground") ) 
        {
            Destroy(gameObject);
        }
    }
}
