using UnityEngine;
using System.Collections;

public class PlayerAttack : MonoBehaviour
{
    private Animator anim;
    private PlayerController playerController;

    public GameObject firePrefab;
    public GameObject hitbox; // Kéo hitbox empty vào đây

    public float fireCooldown = 5f;
    public float hitboxActiveTime = 0.2f; // Thời gian hitbox bật (giây)

    [Header("UI")]
    public AbilityCooldownUI fireCooldownUI;

    private bool canCastFire = true;

    private void Start()
    {
        anim = GetComponent<Animator>();
        playerController = GetComponent<PlayerController>();

        // Tắt hitbox lúc đầu
        if (hitbox != null)
            hitbox.SetActive(false);
    }
    
    private void Update()
    {
        if (InputManager.Instance == null) return;

        // Hành động Tấn công cơ bản
        if (InputManager.Instance.AttackAction.WasPressedThisFrame())
        {   
            anim.SetTrigger("isAttack");
            StartCoroutine(ActivateHitbox());
        }

        // Hành động Skill (Lửa)
        if (InputManager.Instance.SkillAction.WasPressedThisFrame() && canCastFire)
        {
            SummonFire();
        }
    }

    private void SummonFire()
    {
        Vector3 pos = transform.position;

        float offset = 1f;
        Quaternion rotation = Quaternion.identity;

        // Ưu tiên lấy hướng từ PlayerController (logic gốc)
        if (playerController != null && playerController.GetFacingDirection() < 0)
        {
            pos.x -= offset;
            rotation = Quaternion.Euler(0, 180, 0); // Quay ngược đạn
        }
        else
        {
            pos.x += offset;
        }

        Instantiate(firePrefab, pos, rotation);

        if (fireCooldownUI != null)
        {
            fireCooldownUI.StartCooldown(fireCooldown);
        }

        StartCoroutine(FireCooldownRoutine());
    }

    private IEnumerator FireCooldownRoutine()
    {
        canCastFire = false;
        yield return new WaitForSeconds(fireCooldown);
        canCastFire = true;
    }

    public void ReduceCooldown(float amount)
    {
        fireCooldown -= amount;
        if (fireCooldown < 0.5f) fireCooldown = 0.5f; // Giới hạn tối thiểu
    }

    private IEnumerator ActivateHitbox()
    {
        if (hitbox != null)
        {
            hitbox.SetActive(true);
            yield return new WaitForSeconds(hitboxActiveTime);
            hitbox.SetActive(false);
        }
    }
}
