using System.Collections;
using System.Collections.Generic;
using GameData.Dialog;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif
using System.Linq;
using System.Data;
using System.IO;
using System;

[CreateAssetMenu(fileName = "DialogDataBase", menuName ="CreateDialogDataBase")]
public class DialogDataBase : ScriptableObject
{
    private static DialogDataBase _entity;

    public static DialogDataBase Entity
    {
        get
        {
            if (_entity == null)
            {
                _entity = Resources.Load<DialogDataBase>("Master/DialogDataBase");
                if (_entity == null)
                {
                    Debug.LogError("DialogDataBase not found");
                }
            }
            return _entity;
        }
    }

    public List<DialogInfo> DialogDatas = new();

    public DialogInfo GetDialogData(int id)
    {
        return DialogDatas.FirstOrDefault(x => x.dialogParam.ID == id);
    }

}

#if UNITY_EDITOR
[CustomEditor(typeof(DialogDataBase))]
public class DialogReaderEditor : Editor
{
    private DialogDataBase dialogReader;

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        dialogReader = (DialogDataBase)target;

        GUIStyle customButtonStyle = new GUIStyle(GUI.skin.button);
        customButtonStyle.normal.textColor = Color.yellow;
        if (GUILayout.Button("SetDialogData", customButtonStyle))
        {
            ReadDialogData();
        }
    }

    public void ReadDialogData()
    {
        dialogReader.DialogDatas.Clear();
        var data = DataReader.ReadData("DialogDataBase");
        for (int i = 1;i < data.Count; i++)
        {
            DialogInfo dd = new();
            dd.dialogParam.ID = int.Parse(data[i][0]);
            dd.dialogParam.Title = data[i][1];
            dd.dialogParam.Dialog = data[i][2];
            dialogReader.DialogDatas.Add(dd);

        }
    }
}
#endif

[Serializable]
public class DialogInfo
{
    public DialogParam dialogParam = new();
    public bool isSet = false;
}

public class DataReader
{
    public static List<string[]> ReadData(string fileName)
    {
        List<string[]> csvDatas = new();
        TextAsset csvData = Resources.Load(fileName) as TextAsset;
        if (csvData != null)
        {
            StringReader reader = new StringReader(csvData.text);
            while (reader.Peek() != -1)
            {
                string line = reader.ReadLine();
                csvDatas.Add(line.Split(','));
            }
        }
        return csvDatas;
    }
}