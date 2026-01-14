using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using System.Threading;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.LowLevel;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance;
    [SerializeField]
    public static float aimAngle;

    string[] buttonInputCommandList;
    List<ButtonControl> buttonControlList;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            buttonInputCommandList = new string[]
            {
                "leftShoulder", "LS",
                "rightShoulder", "RS",
                "buttonSouth", "A",
                "buttonEast", "B",
                "buttonNorth", "Y",
                "buttonWest", "X",
                "leftTrigger", "LT",
                "rightTrigger", "RT",
                "start","Start",
                "select", "Select",
                "dpad", "DPad"
            };

            buttonControlList = new List<ButtonControl>();
            
            if (Gamepad.current != null)
            {
                var controls = Gamepad.current.allControls;
                foreach (var control in controls)
                {
                    Debug.Log(control);
                    if (control is ButtonControl buttoncontrol)
                    {
                        if (buttoncontrol.name.Contains("button") || buttoncontrol.name.Contains("Shoulder") || buttoncontrol.name.Contains("Trigger"))
                        {
                            buttonControlList.Add(buttoncontrol);
                        }
                        else if (buttoncontrol.name.Contains("start") || buttoncontrol.name.Contains("dpad") || buttoncontrol.name.Contains("select"))
                        {
                            buttonControlList.Add(buttoncontrol);
                        }
                    }
                }
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public class KeyTypeToAction
    {
        public Action<KeyState> action;
        public bool pressFlag;
        public KeyTypeToAction(Action<KeyState> action)
        {
            this.action = action;
        }
    }
    class ActionDataTable
    {
        public Dictionary<ButtonType, KeyTypeToAction> ButtonData = new();
        public Dictionary<AxisType, Action> AxisData = new();
        public Dictionary<KeyCode, Action> KeyDownData = new();
        public Dictionary<KeyCode, Action> KeyData = new();
    }

    ActionDataTable MenuAction = new();
    ActionDataTable MessageAction = new();
    ActionDataTable PlayerAction = new();
    ActionDataTable DebugAction = new();

    Dictionary<(UseButtonType, ButtonType), bool> _actionOnOffs = new();

    void ExecuteKeyboardAction(KeyCode code, bool downFlag)
    {

        ActionDataTable table = GameManager.Instance.state switch 
        {
            Now_State.Pause => PlayerAction,
            Now_State.Active => PlayerAction,
            Now_State.Menu => MenuAction,
            Now_State.Shop => MenuAction,
            Now_State.Message => MessageAction,
        };

        if (downFlag)
        {
            if (table.KeyDownData.ContainsKey(code))
            {
                //XXXX?.YYY()
                //when (XXXX != null), call YYY(). YYY() is module that exist in XXXX
                table.KeyDownData[code]?.Invoke();
            }
        }
        else
        {
            if (table.KeyDownData.ContainsKey(code))
            {
                table.KeyData[code]?.Invoke();
            }
        }
    }

    void ExecuteButtonAction(ButtonType buttonType,KeyState state = KeyState.wasPressedThisFrame)
    {
        ActionDataTable table = GameManager.Instance.state switch
        {
            Now_State.Active => PlayerAction,
            Now_State.Pause => PlayerAction,
            Now_State.Menu => MenuAction,
            Now_State.Shop => MenuAction,
            Now_State.Message => MessageAction,
        };
        if(table != null && table.ButtonData.ContainsKey(buttonType))
        {
            table.ButtonData[buttonType].action?.Invoke(state);
            
        }
    }

    void ExecuteAxisAction(ButtonType buttonType, bool negative)
    {
        AxisType type;
        type.Negative = negative;
        type.type = buttonType;
        if (MenuAction.AxisData.ContainsKey(type)) {MenuAction.AxisData[type]?.Invoke(); }
        if (PlayerAction.AxisData.ContainsKey(type)) {PlayerAction.AxisData[type]?.Invoke(); }
    }

    public bool CheckActionPress(UseButtonType useType, ButtonType type)
    {
        if (!_actionOnOffs.ContainsKey((useType, type))) { return false; }
        return _actionOnOffs[(useType, type)];
    }

    void CheckButtonState(ButtonControl button, ButtonType buttontype)
    {
        KeyState keystate;
        if (button.wasPressedThisFrame)
        {
            keystate = KeyState.wasPressedThisFrame;
        }
        else if (button.wasReleasedThisFrame)
        {
            keystate = KeyState.wasReleasedThisFrame;
        }
        else if (button.isPressed)
        {
            keystate = KeyState.isPressed;
        }
        ExecuteButtonAction(buttontype);
    }
    
    private void Update()
    {
        if (Input.anyKey)
        {
            foreach (KeyCode code in Enum.GetValues(typeof(KeyCode)))
            {
                if (Input.GetKey(code))
                {
                    ExecuteKeyboardAction(code, false);
                }
            }
            foreach (KeyCode code in Enum.GetValues(typeof(KeyCode)))
            {
                if (Input.GetKeyDown(code))
                {
                    ExecuteKeyboardAction(code, true);
                }
            }
        }
        if (Gamepad.current == null) return;
        foreach (var button in buttonControlList)
        {
            for (int i = 0; i < buttonInputCommandList.Length -1; i++)
            {
                if (buttonInputCommandList[i] == button.name)
                {
                    var key = (ButtonType)System.Enum.Parse(typeof(ButtonType), buttonInputCommandList[i + 1].ToString());
                    if (button.wasPressedThisFrame)
                    {
                        Debug.Log(key + " wasPressedThisFrame");
                        ExecuteButtonAction(key, KeyState.wasPressedThisFrame);
                    }
                    else if (button.wasReleasedThisFrame)
                    {
                        ExecuteButtonAction(key, KeyState.wasReleasedThisFrame);
                    }
                    else if (button.isPressed)
                    {
                        ExecuteButtonAction(key, KeyState.isPressed);
                    }

                }
            }
        }
        if (Gamepad.current.leftStick.ReadValue().x >= .8f)
        {
            ExecuteAxisAction(ButtonType.LX, false);
            _actionOnOffs[(UseButtonType.Menu, ButtonType.LX)] = true;
        }
        if (Gamepad.current.leftStick.ReadValue().x <= -.8f)
        {
            ExecuteAxisAction(ButtonType.LX, true);
            _actionOnOffs[(UseButtonType.Menu, ButtonType.LX)] = true;
        }
        if (Gamepad.current.leftStick.ReadValue().y >= .8f)
        {
            ExecuteAxisAction(ButtonType.LY, false);
            _actionOnOffs[(UseButtonType.Menu, ButtonType.LY)] = true;
        }
        if (Gamepad.current.leftStick.ReadValue().y <= -.8f)
        {
            ExecuteAxisAction(ButtonType.LY, true);
            _actionOnOffs[(UseButtonType.Menu, ButtonType.LY)] = true;
        }
        if (Gamepad.current.leftStick.ReadValue().magnitude <= .4f)
        {
            _actionOnOffs[(UseButtonType.Menu, ButtonType.LX)] = false;
            _actionOnOffs[(UseButtonType.Menu, ButtonType.LY)] = false;
            PlayerController.isMove = 0;
            aimAngle = Mathf.Infinity;
        }
        else
        {
            aimAngle = Mathf.Atan2(Gamepad.current.leftStick.ReadValue().y, Gamepad.current.leftStick.ReadValue().x) * Mathf.Rad2Deg;
        }
        if (Gamepad.current.rightStick.ReadValue().x >= .8f)
        {
            ExecuteAxisAction(ButtonType.RX, false);
            _actionOnOffs[(UseButtonType.Menu, ButtonType.RX)] = true;
        }
        if (Gamepad.current.rightStick.ReadValue().x <= -.8f)
        {
            ExecuteAxisAction(ButtonType.RX, true);
            _actionOnOffs[(UseButtonType.Menu, ButtonType.RX)] = true;
        }
        if (Gamepad.current.rightStick.ReadValue().y >= .8f)
        {
            ExecuteAxisAction(ButtonType.RY, false);
            _actionOnOffs[(UseButtonType.Menu, ButtonType.RY)] = true;
        }
        if (Gamepad.current.rightStick.ReadValue().y <= -.8f)
        {
            ExecuteAxisAction(ButtonType.RY, true);
            _actionOnOffs[(UseButtonType.Menu, ButtonType.RY)] = true;
        }
        if (Gamepad.current.rightStick.ReadValue().magnitude <= .8f)
        {
            _actionOnOffs[(UseButtonType.Menu, ButtonType.RX)] = false;
            _actionOnOffs[(UseButtonType.Menu, ButtonType.RY)] = false;
        }
    }

    [Serializable]
    public enum KeyState
    {
        wasPressedThisFrame,
        wasReleasedThisFrame,
        isPressed,
    }

    public void SetKeyEvent(UseButtonType useButtonType, ButtonType buttonType, Action<KeyState> action,bool deleteFlag=false)
    {

        ActionDataTable table = useButtonType switch
        {
            UseButtonType.Player => PlayerAction,
            UseButtonType.Menu => MenuAction,
            UseButtonType.Message => MessageAction,
        };
        if (deleteFlag) 
        { 
            table.ButtonData.Remove(buttonType); 
            _actionOnOffs.Remove((useButtonType, buttonType)); 
        }
        table.ButtonData.Add(buttonType,new KeyTypeToAction(action));
        _actionOnOffs.Add((useButtonType,buttonType),false);
    }

    public void SetKeyEvent(UseButtonType useButtonType, AxisType buttonType, Action action)
    {
        ActionDataTable table = useButtonType switch
        {
            UseButtonType.Player => PlayerAction,
            UseButtonType.Menu => MenuAction,
            UseButtonType.Message => MessageAction,
        };
        if (!table.AxisData.ContainsKey(buttonType))
        {
            table.AxisData.Add(buttonType, action);
        }
        else
        {
            table.AxisData.Remove(buttonType);
            table.AxisData.Add(buttonType, action) ;
        }
    }
}

public enum UseButtonType
{
    Player,
    Menu,
    Message,
    Debug,
}

