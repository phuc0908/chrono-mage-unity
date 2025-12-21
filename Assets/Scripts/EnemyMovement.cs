using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [Header("Patrol")]
    public float moveSpeed = 2f;
    public float patrolDistance = 3f;

    [Header("Chase")]
    public float chaseRange = 5f;
    public float chaseSpeed = 3f;
    public float attackRange = 1.5f; // Khoảng cách dừng lại để tấn công
    public bool canFly = false; // Tick nếu enemy bay (đuổi theo cả chiều dọc)

    [Header("Sprite")]
    public bool flipSpriteDirection = false; // Tick nếu sprite gốc quay ngược

    private Vector3 startPosition;
    private int moveDirection = 1;
    private Transform player;
    private bool isChasing = false;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        startPosition = transform.position;
        spriteRenderer = GetComponent<SpriteRenderer>();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            player = playerObj.transform;
    }

    void Update()
    {
        // Check player trong tầm
        if (player != null)
        {
            float distanceToPlayer = Vector2.Distance(transform.position, player.position);
            isChasing = distanceToPlayer <= chaseRange;
        }

        // Chase hoặc Patrol
        if (isChasing)
        {
            ChasePlayer();
        }
        else
        {
            Patrol();
        }

        // Flip sprite
        if (spriteRenderer != null)
        {
            bool shouldFlip = moveDirection > 0;
            if (flipSpriteDirection) shouldFlip = !shouldFlip;
            spriteRenderer.flipX = shouldFlip;
        }
    }

    void Patrol()
    {
        // Đến biên phải → quay trái
        if (transform.position.x >= startPosition.x + patrolDistance)
            moveDirection = -1;
        // Đến biên trái → quay phải
        else if (transform.position.x <= startPosition.x - patrolDistance)
            moveDirection = 1;

        // Di chuyển
        transform.Translate(Vector2.right * moveDirection * moveSpeed * Time.deltaTime);
    }

    void ChasePlayer()
    {
        // Hướng về phía Player (ngang)
        if (player.position.x > transform.position.x)
            moveDirection = 1;
        else
            moveDirection = -1;

        // Tính khoảng cách đến Player
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        // Nếu đã trong tầm tấn công → dừng lại
        if (distanceToPlayer <= attackRange)
        {
            return; // Không di chuyển, chỉ đứng tấn công
        }

        // Di chuyển về phía Player
        if (canFly)
        {
            // Bay: đuổi theo cả ngang + dọc
            Vector2 direction = (player.position - transform.position).normalized;
            transform.Translate(direction * chaseSpeed * Time.deltaTime);
        }
        else
        {
            // Đi bộ: chỉ đuổi theo chiều ngang
            transform.Translate(Vector2.right * moveDirection * chaseSpeed * Time.deltaTime);
        }
    }

    void OnDrawGizmosSelected()
    {
        // Patrol range (vàng)
        Gizmos.color = Color.yellow;
        Vector3 pos = Application.isPlaying ? startPosition : transform.position;
        Gizmos.DrawLine(pos + Vector3.left * patrolDistance, pos + Vector3.right * patrolDistance);

        // Chase range (đỏ)
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, chaseRange);

        // Attack range (cam) - dừng lại ở đây
        Gizmos.color = new Color(1f, 0.5f, 0f); // Cam
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
