using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Move Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float sprintMultiplier = 1.5f; // Hệ số tăng tốc khi giữ Shift

    [Header("Teleport Settings")]
    [SerializeField] private float teleportDistance = 3f;
    [SerializeField] private float teleportCooldown = 0.5f;
    [SerializeField] private float teleportUpDistance = 2f;
    [SerializeField] private float teleportUpOffsetWhenMoving = 1f;

    [Header("Teleport Stack UI")]
    [SerializeField] private TeleportStackUI teleportStackUI;

    private float lastTeleportTime = -999f;

    private Animator animator;
    private Rigidbody2D rb;
    private SpriteRenderer sprite;

    private float moveX;
    private int facingDirection = 1; // 1 = phải, -1 = trái

    private void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();

        // Set scale cố định
        transform.localScale = new Vector3(5f, 5f, 5f);
    }

    private void Update()
    {
        if (InputManager.Instance == null) return;
        
        HandleMovement();
        HandleTeleport();
        UpdateAnimations();
    }

    private void HandleMovement()
    {
        moveX = 0f;
        
        // Dùng Action "Move" trả về Vector2 (x, y)
        Vector2 input = InputManager.Instance.MoveAction.ReadValue<Vector2>();
        
        // Nếu input.x khác 0 thì lấy giá trị đó (-1 hoặc 1)
        if (Mathf.Abs(input.x) > 0.1f)
        {
            moveX = input.x > 0 ? 1f : -1f;
            facingDirection = (int)moveX;
        }

        // Lật sprite
        sprite.flipX = facingDirection == -1;
    }

    private void FixedUpdate()
    {
        float currentSpeed = moveSpeed;

        // Giữ Shift để chạy nhanh
        if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
        {
            currentSpeed = moveSpeed * sprintMultiplier;
        }

        rb.linearVelocity = new Vector2(moveX * currentSpeed, rb.linearVelocity.y);
    }

    private void HandleTeleport()
    {
        // Dùng Action "Teleport"
        if (InputManager.Instance.TeleportAction.WasPressedThisFrame())
        {
            if (Time.time - lastTeleportTime >= teleportCooldown)
            {
                // Nếu có TeleportStackUI thì phải còn stack mới teleport được
                if (teleportStackUI != null)
                {
                    if (!teleportStackUI.UseStack()) return;
                }

                DoTeleport();
                lastTeleportTime = Time.time;
            }
        }
    }

    private void DoTeleport()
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


    public int GetFacingDirection()
    {
        return facingDirection;
    }

    private void UpdateAnimations()
    {
        bool isRunning = Mathf.Abs(moveX) > 0.1f;
        animator.SetBool("isRunning", isRunning);
    }
}
