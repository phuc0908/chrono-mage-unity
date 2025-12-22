using UnityEngine;

public class ArcherBossController : MonoBehaviour
{
    [Header("Detection & Shooting")]
    public float shootRange = 10f;
    public float shootInterval = 2f;
    public GameObject arrowPrefab;
    public Transform shotPoint; // Vị trí tên bay ra

    [Header("Rotation")]
    public bool flipWhenFacingLeft = true;

    private float nextShootTime;
    private Transform player;
    private Animator animator;

    private void Start()
    {
        animator = GetComponent<Animator>();
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    private void Update()
    {
        if (player == null) return;

        float distance = Vector2.Distance(transform.position, player.position);

        // 1. Luôn xoay mặt về phía Player
        LookAtPlayer();

        // 2. Kiểm tra tầm bắn và thời gian hồi chiêu
        if (distance <= shootRange && Time.time >= nextShootTime)
        {
            Shoot();
            nextShootTime = Time.time + shootInterval;
        }
    }

    private void LookAtPlayer()
    {
        if (player.position.x > transform.position.x)
        {
            // Player bên phải
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
        else
        {
            // Player bên trái
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
    }

    private void Shoot()
    {
        if (animator != null)
        {
            animator.SetTrigger("attack");
        }
        else
        {
            // Nếu không có animator, bắn luôn lập tức
            SpawnArrow();
        }
    }

    // Hàm này có thể được gọi từ Animation Event để khớp với lúc thả dây cung
    public void SpawnArrow()
    {
        if (arrowPrefab != null && shotPoint != null)
        {
            Quaternion rotation = transform.localScale.x > 0 ? Quaternion.identity : Quaternion.Euler(0, 180, 0);
            Instantiate(arrowPrefab, shotPoint.position, rotation);
        }
    }

    private void OnDrawGizmosSelected()
    {
        // Vẽ tầm bắn trong Scene view
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, shootRange);
    }
}
