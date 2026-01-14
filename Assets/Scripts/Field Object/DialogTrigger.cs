using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogTrigger : MonoBehaviour
{
    [SerializeField]
    int startID;
    [SerializeField]
    int endID;

    bool isTrigger = false;

    private void Start()
    {
        if (startID > endID)
        {
            Debug.LogError(name + " dialog ID error! Check if StartID and EndID was set correctly");
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player") || isTrigger || startID > endID || PlayerStatus.playerNowHP <= 0 || (PlayerStatus.playerAnimStatus != PlayerAnimStatus.Idle && PlayerStatus.playerAnimStatus != PlayerAnimStatus.Run)) return;
        isTrigger = true;
        DialogBoxInfo.dialogNowID = startID;
        DialogBoxInfo.dialogEndID = endID;
        GameManager.Instance.state = Now_State.Message;
    }

}
