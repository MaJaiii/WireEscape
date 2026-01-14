using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GameData.Dialog
{
    public class DialogData : MonoBehaviour
    {
        public string ID;
        public DialogParam param = new();
        public bool isCollected = false;

        public DialogParam GetDialog()
        {
            gameObject.SetActive(false);
            isCollected = true;
            return param;
        }

    }

    [Serializable]
    public class DialogParam
    {
        public string Name = "";
        public int ID;
        public string Title;
        public string Dialog;
        public string[] choice;
        public int[] NextID;
    }
}
