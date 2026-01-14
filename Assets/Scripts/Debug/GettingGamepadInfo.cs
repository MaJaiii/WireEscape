using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GettingGamepadInfo : MonoBehaviour
{

    public Text text;

    float timer = 0;

    private void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Gamepad.current == null)
        {
            text.text = "Gamepad not found...\nPlease check gamepad connection";
            timer = 0;
        }
        else
        {
            text.text = "Gamepad connected\nLaunching WireEscape...";
            timer += Time.deltaTime;
            if (timer > 2)
            {
                SceneManager.LoadScene("title");
            }
        }
    }
}
