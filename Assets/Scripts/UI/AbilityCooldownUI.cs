using UnityEngine;
using UnityEngine.UI;

public class AbilityCooldownUI : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Image cooldownFill;

    private bool isCooldown = false;
    private float cooldownTime;
    private float cooldownTimer;

    private void Start()
    {
        if (cooldownFill != null)
        {
            cooldownFill.fillAmount = 0; // Ban đầu không có cooldown
        }
    }

    private void Update()
    {
        if (isCooldown)
        {
            cooldownTimer -= Time.deltaTime;

            if (cooldownFill != null)
            {
                cooldownFill.fillAmount = cooldownTimer / cooldownTime;
            }

            if (cooldownTimer <= 0)
            {
                isCooldown = false;
                if (cooldownFill != null) cooldownFill.fillAmount = 0;
            }
        }
    }

    public void StartCooldown(float time)
    {
        cooldownTime = time;
        cooldownTimer = time;
        isCooldown = true;
    }
}
