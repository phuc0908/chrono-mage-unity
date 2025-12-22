using UnityEngine;

public class MiniBossController : MonoBehaviour
{
    [Header("Melee Settings")]
    [SerializeField] private int meleeDamage = 20;
    [SerializeField] private float meleeRange = 2f;
    [SerializeField] private float meleeCooldown = 2f;

    [Header("Skill Settings (Lightning)")]
    [SerializeField] private GameObject lightningPrefab;
    [SerializeField] private float skillCooldown = 5f;
    [SerializeField] private float skillDelay = 1.0f; // Tăng lên 1s theo yêu cầu
    [SerializeField] private float skillRange = 10f; // Tầm đánh tuyệt chiêu

    private float lastSkillTime;
    private float lastMeleeTime;
    private Transform player;
    private Animator animator;

    private void Start()
    {
        lastSkillTime = Time.time;
        lastMeleeTime = -999f;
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

        // 1. Ưu tiên Skill triệu hồi sét (mỗi 5s + trong tầm đánh)
        if (distance <= skillRange && Time.time - lastSkillTime >= skillCooldown)
        {
            StartCoroutine(CastLightning());
            lastSkillTime = Time.time;
        }
        // 2. Nếu không dùng skill và đang ở gần Player -> Đánh thường
        else if (distance <= meleeRange && Time.time - lastMeleeTime >= meleeCooldown)
        {
            PerformMeleeAttack();
            lastMeleeTime = Time.time;
        }
    }

    private void PerformMeleeAttack()
    {
        if (animator != null)
        {
            animator.SetTrigger("attack");
        }

        // Gây sát thương (Có thể dùng Animation Event để chính xác hơn, 
        // ở đây tạm thời gây sát thương trực tiếp khi trigger animation)
        PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(meleeDamage);
        }
    }

    private System.Collections.IEnumerator CastLightning()
    {
        if (animator != null)
        {
            animator.SetTrigger("skill");
        }

        Vector3 spawnPos = player.position;
        yield return new WaitForSeconds(skillDelay);

        if (lightningPrefab != null)
        {
            Instantiate(lightningPrefab, spawnPos, Quaternion.identity);
        }
    }
}
