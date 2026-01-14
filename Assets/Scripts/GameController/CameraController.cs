using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{

    Transform playerObj;
    [Header("Camera Follow")]
    [SerializeField]
    Transform centerPos;
    [SerializeField]
    float horizontalRateLeft;
    [SerializeField] 
    float horizontalRateRight;
    [SerializeField]
    float verticalRateUp;
    [SerializeField] 
    float verticalRateDown;
    [SerializeField]
    GameObject background;


    // Update is called once per frame
    void Update()
    {
        if (playerObj != null && Time.timeScale != 0)
        {
            if (playerObj.position.x > centerPos.position.x + 9 * (1 - horizontalRateRight/5))
            {
                centerPos.position = new Vector3(playerObj.position.x - 9 * (1 - horizontalRateRight / 5), centerPos.position.y, 0);
                background.transform.localPosition -= new Vector3(.01f, 0, 0);
            }
            else if (playerObj.position.x < centerPos.position.x - 9 * (1 - horizontalRateLeft / 5))
            {
                centerPos.position = new Vector3(playerObj.position.x + 9 * (1 - horizontalRateLeft / 5), centerPos.position.y, 0);
                background.transform.localPosition += new Vector3(.01f, 0, 0);
            }
            if (playerObj.position.y >  centerPos.position.y + 5 * (1 - verticalRateUp / 5))
            {
                centerPos.position = new Vector3(centerPos.position.x, playerObj.position.y - 5 * (1 - verticalRateUp / 5), 0);
            }
            else if (playerObj.position.y < centerPos.position.y - 5 * (1 - verticalRateDown / 5))
            {
                centerPos.position = new Vector3(centerPos.position.x, playerObj.position.y + 5 * (1 - verticalRateDown / 5), 0);
            }
        }
        else
        {
            playerObj = GameObject.FindWithTag("Player").transform;
        }
    }
}
