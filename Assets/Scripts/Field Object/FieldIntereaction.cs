using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FieldIntereaction : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField]
    int actionID;

    float timer;

    void Start()
    {
        timer = 0;
        //text.text = string.Empty;
    }

    // Update is called once per frame
    void Update()
    {
        if (timer > 0)
        {
            timer -= Time.deltaTime;
            if (timer <= 0)
            {
                timer = 0;
            }
        }
    }

    public void FieldTrigger()
    {
        switch(actionID)
        {
            case 0:
                GameInfo.nowStage++;
                if (GameInfo.nowStage <= 3) SceneManager.LoadScene("Shimura" + GameInfo.nowStage);
                else SceneManager.LoadScene("GameClear");
                break;
            case 1:
                break;
            default:
                break;
        }
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerStatus.isTrigger = gameObject;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerStatus.isTrigger = null;
        }
    }
}
