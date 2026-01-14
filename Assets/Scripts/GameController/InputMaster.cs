using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "InputMaster", menuName ="Master/CreateInputMaster")]
public class InputMaster : ScriptableObject
{
    private static InputMaster _entity;

    public static InputMaster Entity
    {
        get
        {
            if (_entity == null)
            {
                _entity = Resources.Load<InputMaster>("Master/InputMaster");
                if (_entity == null)    
                {
                    Debug.LogError(nameof(InputMaster) + "not found");
                }
            }
            return _entity;
        }
    }

    public FieldActionType FieldKey;
    public MenuActionType MenuKey;

}

public enum ButtonType
{
    A,
    B,
    X,
    Y,
    L1,
    R1,
    LS,
    RS,
    Start,
    Back,
    LX,
    LY,
    RX,
    RY,
    DX,
    DY,
    LR,
    LT,
    RT,
    DPad,
    Select,
}

[Serializable]
public struct AxisType
{
    public ButtonType type;
    public bool Negative;
}

[Serializable]
public class ActionType
{
    public ButtonType Enter;
    public ButtonType Cancel;
    public AxisType Left;
    public AxisType Right;
}

[Serializable]
public class MenuActionType : ActionType
{
    public ButtonType CharaSelectRight;
    public ButtonType CharaSelectLeft;
    public AxisType Up;
    public AxisType Down;
}

[Serializable]
public class FieldActionType : ActionType
{
    [Header("移動コマンド")]
    public ButtonType Jump;
    public ButtonType AimAngleX;
    public ButtonType AimAngleY;

    [Header("ワイヤ関係")]
    public ButtonType WireShoot;

    [Header("ゲームの進行")]
    public ButtonType Pause;
}
