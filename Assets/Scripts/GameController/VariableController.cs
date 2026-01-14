using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class PlayerStatus
{
    //Swinging Motion
    public static bool isGrounded;
    public static Transform isHang;
    public static Transform isTarget;
    public static float playerWireShootTimeLimit;
    public static float playerSpeed;
    public static float playerJumpForce;
    public static float playerJumpInput;
    public static int playerNowHP;
    public static int playerAttack;
    public static PlayerAnimStatus playerAnimStatus;
    public static GameObject isTrigger;
}

public enum PlayerAnimStatus
{
    Idle,
    Run,
    JumpUp,
    JumpDown,
    Spin,
    KnockBack,
    Death,
    Teleport
}

public enum WireStatus
{
    OnGo,
    OnGoBack,
    Hit,
    None
}

public enum EnemyStatus
{
    Idle,
    Trace,
    Pull,
    SelfDestroy
}
public class VariableController : MonoBehaviour
{
    public static VariableController instance;

    [Header("Player Related")]
    public float playerMoveSpeed;
    public float playerJumpForce;
    public float playerMaxJumpInput;
    public float playerMass;
    public float playerWireShootTimeLimit;
    public int playerNowHP;
    public Transform isTarget;

    [Header("Wire Related")]
    public float wireMaxLength;
    public float wireShootDuration;
    public float wireWidth;
    
    // Start is called before the first frame update
    void Start()
    {
        PlayerStatus.playerAnimStatus = PlayerAnimStatus.Idle;
        PlayerStatus.playerNowHP = 5;
    }

    // Update is called once per frame
    void Update()
    {
        //Player Related
        PlayerStatus.playerSpeed = playerMoveSpeed;
        PlayerStatus.playerJumpForce = playerJumpForce;
        PlayerStatus.playerJumpInput = playerMaxJumpInput;
        PlayerStatus.playerWireShootTimeLimit = playerWireShootTimeLimit;
        playerNowHP = PlayerStatus.playerNowHP;
        isTarget = PlayerStatus.isTarget;

        //Wire Related
        WireInfo.wireMaxLength = wireMaxLength;
        WireInfo.wireShootDuration = wireShootDuration;
    }
}
