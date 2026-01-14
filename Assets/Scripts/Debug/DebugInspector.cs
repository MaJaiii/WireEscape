using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DebugInspector : MonoBehaviour
{
    [SerializeField]
    WireStatus wireStatus;
    [SerializeField]
    float wireMaxLength;

    [SerializeField]
    float aimAngle;

    [SerializeField]
    Transform isHang;

    [SerializeField]
    bool isGrounded;

    private void Update()
    {
        wireStatus = WireInfo.wireStatus;
        wireMaxLength = WireInfo.wireMaxLength;
        aimAngle = InputManager.aimAngle;
        isHang = PlayerStatus.isHang;
        isGrounded = PlayerStatus.isGrounded;   

    }
}
