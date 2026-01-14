using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public Now_Mode mode;
    public Now_State state;
    public GameObject player;
    public GameObject playerObj;
    public string lastScene;
    public Now_Mode lastMode;

    float pressTimer;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        pressTimer = 0;
        //FPS Setting
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;
        GameInfo.nowStage = 1;
    }

    private void Update()
    {


        if (SceneManager.GetActiveScene().name != lastScene)
        {
            lastScene = SceneManager.GetActiveScene().name;
            if (playerObj != null) Destroy(playerObj);
            if (SceneManager.GetActiveScene().name.Contains("Shimura"))
            {
                PlayerStatus.playerNowHP = 5;
                GameManager.Instance.mode = Now_Mode.Field;
                GameManager.Instance.state = Now_State.Active;
                if (mode == Now_Mode.Field && playerObj == null)
                {
                    playerObj = Instantiate(player, new Vector2(0, 0), Quaternion.identity);
                    playerObj.GetComponent<PlayerController>().Initialized();
                }
            }
            else
            {
                GameManager.Instance.mode = Now_Mode.Menu;
                GameManager.Instance.state = Now_State.Menu;
                
            }
        }
        else if (!SceneManager.GetActiveScene().name.Contains("Shimura"))
        {
            GameManager.Instance.mode = Now_Mode.Menu;
            GameManager.Instance.state = Now_State.Menu;
        }

        if (SceneManager.GetActiveScene().name.Contains("Shimura"))
        {
            if (Input.GetKey(KeyCode.Escape))
            {
                pressTimer += Time.deltaTime;
                if (pressTimer > 3)
                {
                    SceneManager.LoadScene("title");
                    pressTimer = 0;
                }
            }
            if (Input.GetKeyUp(KeyCode.Escape)) pressTimer = 0;
            
            if (PlayerStatus.playerNowHP <= 0 && GameObject.Find("CanvasGroup").GetComponent<SceneTransit>().ts == SceneTransit.TransitionStatus.Active)
            {
                SceneManager.LoadScene("GameOver");
                return;
            }
        }


        if (GameManager.Instance.state == Now_State.Message || GameManager.Instance.state == Now_State.Pause)
        {
            Time.timeScale = 0;
        }
        else
        {
            Time.timeScale = 1;
        }
    }


}


public static class WireInfo
{
    public static WireStatus wireStatus;
    public static float wireNowLength;
    public static float wireMaxLength;
    public static float wireShootDuration;
    public static float wireNowAngle;

}

public static class DialogBoxInfo
{
    public static int dialogNowID;
    public static int dialogEndID;
    public static string dialogNowContent;
}

public static class GameInfo
{
    public static int nowStage;
}

public enum Now_Mode
{
    Field,
    Menu,
}

public enum Now_State
{
    Menu,
    Message,
    Active,
    Shop,
    Pause
}
