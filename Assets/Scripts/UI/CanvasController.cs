using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CanvasController : MonoBehaviour
{

    [SerializeField]
    GameObject[] cans;
    

    // Update is called once per frame
    void Update()
    {
        if (Application.isPlaying)
        {
            if (GameManager.Instance.state == Now_State.Pause)
            {
                cans[0].SetActive(true);
            }
            else
            {
                cans[0].SetActive(false);
            }
            if (GameManager.Instance.state == Now_State.Message)
            {
                cans[1]?.SetActive(true) ;
            }
            else
            {
                cans[1]?.SetActive(false);
            }
        }
    }
}
