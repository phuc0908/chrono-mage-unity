using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class RebindUI : MonoBehaviour
{
    [Header("Buttons")]
    public Button attackButton;
    public Button skillButton;

    [Header("Button Text Labels")]
    public TextMeshProUGUI attackText;
    public TextMeshProUGUI skillText;

    private void Start()
    {
        UpdateUI();
    }

    public void OnClickRebindAttack()
    {
        attackText.text = "Waiting...";
        // 0 is usually the first binding index
        InputManager.Instance.StartRebinding("Attack", 0, (newName) => 
        {
            UpdateUI();
        });
    }

    public void OnClickRebindSkill()
    {
        skillText.text = "Waiting...";
        InputManager.Instance.StartRebinding("Skill", 0, (newName) => 
        {
            UpdateUI();
        });
    }

    private void UpdateUI()
    {
        if (InputManager.Instance != null)
        {
            attackText.text = InputManager.Instance.GetBindingName("Attack", 0);
            skillText.text = InputManager.Instance.GetBindingName("Skill", 0);
        }
    }
}
