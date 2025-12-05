using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Move Settings")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("Teleport Settings")]
    [SerializeField] private float teleportDistance = 3f;
    [SerializeField] private float teleportCooldown = 0.5f;
    [SerializeField] private float teleportUpDistance = 2f;
    [SerializeField] private float teleportUpOffsetWhenMoving = 1f;

    private float lastTeleportTime = -999f;

    private Animator animator;
    private Rigidbody2D rb;
    private SpriteRenderer sprite;

    private float moveX;
    private int facingDirection = 1; // 1 = phải, -1 = trái

    void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();

        // Set scale cố định
        transform.localScale = new Vector3(2f, 2f, 2f);
    }

    void Update()
    {
        HandleMovement();
        HandleTeleport();
        UpdateAnimations();
    }

    void HandleMovement()
    {
        moveX = 0f;

        // Nhấn phím qua trái
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            moveX = -1f;
            facingDirection = -1;
        }

        // Nhấn phím qua phải
        if (Input.GetKey(KeyCode.RightArrow))
        {
            moveX = 1f;
            facingDirection = 1;
        }

        // Lật sprite
        sprite.flipX = facingDirection == -1;
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveX * moveSpeed, rb.linearVelocity.y);
    }

    void HandleTeleport()
    {
        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
        {
            if (Time.time - lastTeleportTime >= teleportCooldown)
            {
                DoTeleport();
                lastTeleportTime = Time.time;
            }
        }
    }

    void DoTeleport()
    {
        Vector3 targetPos;

        if (Mathf.Abs(moveX) < 0.1f)
        {
            // Teleport thẳng lên khi đứng yên
            targetPos = transform.position + new Vector3(0, teleportUpDistance, 0);
        }
        else
        {
            // Teleport chéo khi đang chạy
            targetPos = transform.position +
                new Vector3(facingDirection * teleportDistance, teleportUpOffsetWhenMoving, 0);
        }

        transform.position = targetPos;
    }


    void UpdateAnimations()
    {
        bool isRunning = Mathf.Abs(moveX) > 0.1f;
        animator.SetBool("isRunning", isRunning);
    }
}
