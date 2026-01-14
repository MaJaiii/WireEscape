using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetMarking : MonoBehaviour
{

    [SerializeField]
    Transform markerObj;
    [SerializeField]
    float z = 0;

    // Update is called once per frame
    void Update()
    {
        z += Time.deltaTime * 10;
        if (z >= 360) z -= 360;
        if (PlayerStatus.isTarget == this.transform && PlayerStatus.isHang == null)
        {
            markerObj.gameObject.SetActive(true);
            markerObj.rotation = Quaternion.Euler(new Vector3(0,0,z));
        }
        else
        {
            markerObj.gameObject.SetActive(false);
        }
    }

}
