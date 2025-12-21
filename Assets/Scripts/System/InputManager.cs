using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance { get; private set; }

    public InputAction MoveAction { get; private set; }
    public InputAction AttackAction { get; private set; }
    public InputAction SkillAction { get; private set; }
    public InputAction TeleportAction { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeActions();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void InitializeActions()
    {
        // 1. Define Move (Vector2)
        MoveAction = new InputAction("Move", binding: "<Gamepad>/leftStick");
        MoveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d")
            .With("Up", "<Keyboard>/upArrow")
            .With("Down", "<Keyboard>/downArrow")
            .With("Left", "<Keyboard>/leftArrow")
            .With("Right", "<Keyboard>/rightArrow");

        // 2. Define Actions
        AttackAction = new InputAction("Attack", binding: "<Keyboard>/d");
        SkillAction = new InputAction("Skill", binding: "<Keyboard>/q");
        TeleportAction = new InputAction("Teleport", binding: "<Keyboard>/w");
        TeleportAction.AddBinding("<Keyboard>/upArrow");

        // 3. Load Overrides
        LoadBindingOverrides();
    }

    private void OnEnable()
    {
        MoveAction?.Enable();
        AttackAction?.Enable();
        SkillAction?.Enable();
        TeleportAction?.Enable();
    }

    private void OnDisable()
    {
        MoveAction?.Disable();
        AttackAction?.Disable();
        SkillAction?.Disable();
        TeleportAction?.Disable();
    }

    // --- REBINDING LOGIC ---

    public void StartRebinding(string actionName, int bindingIndex, System.Action<string> onComplete)
    {
        InputAction action = GetAction(actionName);
        if (action == null) return;

        action.Disable(); // Must disable to rebind

        var rebindOperation = action.PerformInteractiveRebinding(bindingIndex)
            .WithControlsExcluding("Mouse") // Avoid rebinding to mouse clicks accidentally
            .OnComplete(operation =>
            {
                action.Enable();
                operation.Dispose();
                
                // Save and Callback
                SaveBindingOverrides();
                if (onComplete != null)
                {
                    string newKeyName = InputControlPath.ToHumanReadableString(
                        action.bindings[bindingIndex].effectivePath,
                        InputControlPath.HumanReadableStringOptions.OmitDevice);
                    onComplete(newKeyName);
                }
            })
            .Start();
    }

    private InputAction GetAction(string name)
    {
        if (name == "Attack") return AttackAction;
        if (name == "Skill") return SkillAction;
        if (name == "Teleport") return TeleportAction;
        // Move is complex due to composite, usually we don't rebind 2D vector in simple UI
        return null;
    }

    public string GetBindingName(string actionName, int bindingIndex)
    {
        InputAction action = GetAction(actionName);
        if (action == null) return "";
        
        return InputControlPath.ToHumanReadableString(
            action.bindings[bindingIndex].effectivePath,
            InputControlPath.HumanReadableStringOptions.OmitDevice);
    }

    // --- SAVE / LOAD ---

    private void SaveBindingOverrides()
    {
        PlayerPrefs.SetString("Rebinds", JsonUtility.ToJson(new BindingWrapper 
        { 
            attack = AttackAction.SaveBindingOverridesAsJson(),
            skill = SkillAction.SaveBindingOverridesAsJson(),
            teleport = TeleportAction.SaveBindingOverridesAsJson()
        }));
        PlayerPrefs.Save();
    }

    private void LoadBindingOverrides()
    {
        if (PlayerPrefs.HasKey("Rebinds"))
        {
            string json = PlayerPrefs.GetString("Rebinds");
            BindingWrapper wrapper = JsonUtility.FromJson<BindingWrapper>(json);
            
            if (!string.IsNullOrEmpty(wrapper.attack)) AttackAction.LoadBindingOverridesFromJson(wrapper.attack);
            if (!string.IsNullOrEmpty(wrapper.skill)) SkillAction.LoadBindingOverridesFromJson(wrapper.skill);
            if (!string.IsNullOrEmpty(wrapper.teleport)) TeleportAction.LoadBindingOverridesFromJson(wrapper.teleport);
        }
    }

    [System.Serializable]
    private class BindingWrapper
    {
        public string attack;
        public string skill;
        public string teleport;
    }
}
