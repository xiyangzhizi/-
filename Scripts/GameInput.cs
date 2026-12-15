using System;
using UnityEngine;
using UnityEngine.InputSystem;


public class GameInput : MonoBehaviour
{
    // 保存按键覆盖的 PlayerPrefs 键名
    private const string BindingsSaveKey = "PlayerInputSet.KeyBindings";

    public static GameInput instance { get; private set; }

    public event EventHandler OnInteractAction;
    public event EventHandler OnOperateAction;
    public event EventHandler OnPauseAction;

    
    public event Action OnBindingsChanged;

    private PlayerInputSet gameContral;
    private InputActionRebindingExtensions.RebindingOperation rebindingOperation;

    
    public bool IsRebinding => rebindingOperation != null;

    public enum BindingsType
    {
        Up,
        Down,
        Left,
        Right,
        Interact,
        Operate,
        Pause
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        InitInput();
    }

    private void InitInput()
    {
        if (gameContral != null)
        {
            return;
        }

        gameContral = new PlayerInputSet();

        // 先加载上次保存的按键修改，再订阅事件，保证第一帧读到的就是自定义按键
        LoadBindings();

        gameContral.Player.Interact.performed += Interact_Performed;
        gameContral.Player.Operate.performed += Operate_Performed;
        gameContral.Player.Pause.performed += Pause_performed;
    }

    private void OnEnable()
    {
        // 不依赖 Awake 的执行顺序，确保控制器一定存在
        InitInput();
        gameContral.Enable();
    }

    private void OnDisable()
    {
        CancelRebinding();

        if (gameContral != null)
        {
            gameContral.Disable();
        }
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }
    }

    
    public void ReBinding(BindingsType bindingType, Action<bool, string> onFinished = null)
    {
        if (gameContral == null)
        {
            onFinished?.Invoke(false, "输入系统尚未初始化");
            return;
        }

        if (rebindingOperation != null)
        {
            onFinished?.Invoke(false, "正在修改其它按键，请稍候");
            return;
        }

        InputAction action = GetAction(bindingType);
        int index = GetBindingIndex(bindingType);

        
        gameContral.Player.Disable();
        if (action.enabled)
        {
            action.Disable();
        }

        rebindingOperation = action.PerformInteractiveRebinding(index)
            .WithControlsExcluding("Mouse")
            .WithCancelingThrough("<Keyboard>/escape")
            .OnMatchWaitForAnother(0.1f)
            .OnComplete(operation => FinishRebinding(action, index, bindingType, operation, onFinished, false))
            .OnCancel(operation => FinishRebinding(action, index, bindingType, operation, onFinished, true))
            .Start();
    }

    //取消正在进行的按键修改
    public void CancelRebinding()
    {
        if (rebindingOperation == null)
        {
            return;
        }

        rebindingOperation.Cancel();
    }

    private void FinishRebinding(InputAction action, int index, BindingsType bindingType,
        InputActionRebindingExtensions.RebindingOperation operation, Action<bool, string> onFinished, bool canceled)
    {
        string message = canceled ? "已取消" : null;
        bool success = false;

        if (!canceled)
        {
            string newPath = operation.selectedControl != null ? operation.selectedControl.path : null;
            if (string.IsNullOrEmpty(newPath))
            {
                message = "没有识别到按键";
            }
            else if (IsDuplicateBinding(action, index, newPath))
            {
                // 新按键和别的功能冲突：撤销这次覆盖，保留原来的按键
                action.RemoveBindingOverride(index);
                message = "该按键已被其它功能占用";
            }
            else
            {
                success = true;
                SaveBindings();
            }
        }

        
        rebindingOperation = null;
        operation.Dispose();

        action.Disable();
        gameContral.Player.Enable();

        if (success)
        {
            OnBindingsChanged?.Invoke();
        }

        onFinished?.Invoke(success, message);
    }

    
    private bool IsDuplicateBinding(InputAction rebindingAction, int rebindingIndex, string newPath)
    {
        InputActionMap map = gameContral.Player.Get();

        for (int a = 0; a < map.actions.Count; a++)
        {
            InputAction action = map.actions[a];
            int bindingCount = action.bindings.Count;
            for (int i = 0; i < bindingCount; i++)
            {
                if (action == rebindingAction && i == rebindingIndex)
                {
                    continue;
                }

                string path = action.bindings[i].effectivePath;
                if (string.IsNullOrEmpty(path))
                {
                    continue;
                }

                if (string.Equals(path, newPath, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
        }

        return false;
    }

    
    public void SaveBindings()
    {
        if (gameContral == null)
        {
            return;
        }

        string json = gameContral.asset.SaveBindingOverridesAsJson();
        PlayerPrefs.SetString(BindingsSaveKey, json);
        PlayerPrefs.Save();
    }

    
    public void LoadBindings()
    {
        if (gameContral == null)
        {
            return;
        }

        string json = PlayerPrefs.GetString(BindingsSaveKey, string.Empty);
        if (string.IsNullOrEmpty(json))
        {
            return;
        }

        try
        {
            gameContral.asset.LoadBindingOverridesFromJson(json);
        }
        catch (Exception e)
        {
            Debug.LogWarning("读取按键配置失败，已使用默认按键：" + e.Message);
        }
    }

    
    public void ResetBinding(BindingsType bindingType)
    {
        if (gameContral == null)
        {
            return;
        }

        InputAction action = GetAction(bindingType);
        action.RemoveBindingOverride(GetBindingIndex(bindingType));

        SaveBindings();
        OnBindingsChanged?.Invoke();
    }

    //把所有按键恢复成默认值
    public void ResetAllBindings()
    {
        if (gameContral == null)
        {
            return;
        }

        gameContral.asset.RemoveAllBindingOverrides();
        PlayerPrefs.DeleteKey(BindingsSaveKey);
        PlayerPrefs.Save();

        OnBindingsChanged?.Invoke();
    }
    public string GetBindingsDisplay(BindingsType bindingsType)
    {
        if (gameContral == null)
        {
            return string.Empty;
        }

        InputAction action = GetAction(bindingsType);
        int index = GetBindingIndex(bindingsType);
        if (index < 0 || index >= action.bindings.Count)
        {
            return string.Empty;
        }

        return action.GetBindingDisplayString(index);
    }

    private InputAction GetAction(BindingsType bindingsType)
    {
        switch (bindingsType)
        {
            case BindingsType.Up:
            case BindingsType.Down:
            case BindingsType.Left:
            case BindingsType.Right:
                return gameContral.Player.Movement;
            case BindingsType.Interact:
                return gameContral.Player.Interact;
            case BindingsType.Operate:
                return gameContral.Player.Operate;
            case BindingsType.Pause:
            default:
                return gameContral.Player.Pause;
        }
    }

    private int GetBindingIndex(BindingsType bindingsType)
    {
        
        switch (bindingsType)
        {
            case BindingsType.Up:
                return 1;
            case BindingsType.Down:
                return 2;
            case BindingsType.Left:
                return 3;
            case BindingsType.Right:
                return 4;
            default:
                return 0;
        }
    }

    private void Pause_performed(InputAction.CallbackContext context)
    {
        OnPauseAction?.Invoke(this, EventArgs.Empty);
    }

    private void Operate_Performed(InputAction.CallbackContext context)
    {
        OnOperateAction?.Invoke(this, EventArgs.Empty);
    }

    private void Interact_Performed(InputAction.CallbackContext context)
    {
        OnInteractAction?.Invoke(this, EventArgs.Empty);
    }

    public Vector3 GetMovementDirectionNormalized()
    {
        if (gameContral == null)
        {
            return Vector3.zero;
        }

        Vector2 inputVector2 = gameContral.Player.Movement.ReadValue<Vector2>();
        if (inputVector2.sqrMagnitude < 0.01f)
        {
            return Vector3.zero;
        }

        Vector3 direction = new Vector3(inputVector2.x, 0f, inputVector2.y);
        return direction.normalized;
    }
}
