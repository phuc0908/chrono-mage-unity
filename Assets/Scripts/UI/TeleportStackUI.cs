using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class TeleportStackUI : MonoBehaviour
{
    [Header("UI")]
    public Image cooldownFill;
    public TMP_Text stackText;


    [Header("Settings")]
    public int maxStack = 6;
    public float cooldownTime = 5f;

    private int currentStack;
    private float cooldownTimer;

    void Start()
    {
        currentStack = maxStack;
        UpdateUI();
    }

    void Update()
    {
        HandleCooldown();
    }

    // GỌI KHI DÙNG TELEPORT
    public bool UseStack()
    {
        if (currentStack <= 0) return false;

        currentStack--;
        cooldownTimer = 0f;
        UpdateUI();
        return true;
    }

    void HandleCooldown()
    {
        if (currentStack >= maxStack) return;

        cooldownTimer += Time.deltaTime;
        cooldownFill.fillAmount = Mathf.Clamp01(cooldownTimer / cooldownTime);

        if (cooldownTimer >= cooldownTime)
        {
            currentStack++;
            cooldownTimer = 0f;
            cooldownFill.fillAmount = 0f;
            UpdateUI();
        }
    }


    public void RefillFullStack()
    {
        currentStack = maxStack;
        cooldownTimer = 0f;
        if (cooldownFill != null) cooldownFill.fillAmount = 0f;
        UpdateUI();
    }

    void UpdateUI()
    {
        stackText.text = currentStack.ToString();

        // Khi full stack thì không hiện cooldown
        if (currentStack == maxStack)
            cooldownFill.fillAmount = 0f;
    }
}
