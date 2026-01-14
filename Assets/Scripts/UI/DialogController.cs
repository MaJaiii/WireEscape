using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DialogController : MonoBehaviour
{
    [SerializeField]
    TextMeshProUGUI content;

    // Update is called once per frame
    void Update()
    {
        content.text = DialogDataBase.Entity.DialogDatas[DialogBoxInfo.dialogNowID].dialogParam.Dialog;
    }
}
