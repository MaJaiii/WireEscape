using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHPDisplay : MonoBehaviour
{
    [SerializeField]
    GameObject hpWindow;
    [SerializeField]
    GameObject[] hpObj;

    int lastHp;
    float timer;

    private void Update()
    {
        for (int i = 0; i < hpObj.Length; i++)
        {
            if (i < PlayerStatus.playerNowHP)
            {
                hpObj[i].SetActive(true);
            }
            else
            {
                hpObj[i].SetActive(false);
            }
        }
        if (lastHp != PlayerStatus.playerNowHP)
        {
            lastHp = PlayerStatus.playerNowHP;
            timer = 2;
            hpWindow.SetActive(true);
        }
        if (timer > 0)
        {
            timer -= Time.deltaTime;
            if (timer <= 0) 
            { 
                timer = 0;
                hpWindow.SetActive(false);
            }
        }

    }
}
