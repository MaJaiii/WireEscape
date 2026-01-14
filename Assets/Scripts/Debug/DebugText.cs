using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DebugText : MonoBehaviour
{

    TextMeshProUGUI text;

    
    // Start is called before the first frame update
    void Start()
    {

        text = GetComponent<TextMeshProUGUI>();
    }

    // Update is called once per frame
    void Update()
    {
        if (PlayerStatus.isHang != null)
        {
            var fk = PlayerStatus.isHang.gameObject.GetComponent<FurikoLine>();
            var dist = (fk.endPos.position - fk.startPos.position).magnitude;
            text.text = "Wire Now Length: " + dist + "\nisPull Flag: " + fk.isPull;
        }
        else
        {
            text.text = "No Wire";
        }
    }
}
