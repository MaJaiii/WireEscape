using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;
using static InputManager;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [SerializeField]
    string[] scene;

    [SerializeField]
    Image[] images;

    [SerializeField]
    Image[] imageNotSelected;

    [SerializeField]
    GameObject[] pages;

    [SerializeField]
    bool[] isFadeIn;

    [SerializeField]
    SceneTransit st;

    [SerializeField]
    AudioClip selectionChange;
    [SerializeField]
    AudioClip selectionConfirm;
    [SerializeField]
    AudioSource audioSource;

    [Header("Debug")]
    [SerializeField]
    int nowSelect = 0;
    [SerializeField]
    int nowPage = 0;
    [SerializeField]
    bool isClick;
    bool isMove;

    private void Start()
    
    {
        isClick = false;
        isMove = false;
        Action scrollUpAction = () =>
        {
            if (!isClick && !isMove)
            {
                isMove = true;
                audioSource.PlayOneShot(selectionChange);
                if (nowSelect == 0)
                {
                    nowSelect = scene.Length - 1;
                }
                else
                {
                    nowSelect--;
                }
            }
        };
        Action scrollDownAction = () =>
        {
            if(!isClick && !isMove)
            {
                isMove = true;
                audioSource.volume = 0.4f;
                audioSource.PlayOneShot(selectionChange);
                audioSource.volume = 0.2f;
                if (nowSelect == scene.Length - 1)
                {
                    nowSelect = 0;
                }
                else
                {
                    nowSelect++;
                }
            }
        };
        Action nextPage = () =>
        {
            if (!isClick && !isMove)
            {
                isMove = true;
                if(nowPage == pages.Length - 1)
                {
                    nowPage = 0;
                }
                else
                {
                    nowPage++;
                }
            }
        };
        Action prevPage = () =>
        {
            if (!isClick && !isMove)
            {
                isMove = true;
                if (nowPage == 0)
                {
                    nowPage = pages.Length - 1;
                }
                else
                {
                    nowPage--;
                }
            }
        };
        Action<KeyState> confirmAction = (KeyState state) =>
        {
            if (state == KeyState.wasPressedThisFrame)
            {
                if (!isClick && (st.ts == SceneTransit.TransitionStatus.None))
                {
                    isClick = true;
                    audioSource.volume = 0.4f;
                    audioSource.PlayOneShot(selectionConfirm);
                    audioSource.volume = 0.2f;
                    if (isFadeIn[nowSelect])
                    {
                        st.CallFadeIn(st.durationTranIn);
                    }
                    
                }
            }
        };
        InputManager.Instance.SetKeyEvent(UseButtonType.Menu, InputMaster.Entity.MenuKey.Left, scrollUpAction);
        InputManager.Instance.SetKeyEvent(UseButtonType.Menu, InputMaster.Entity.MenuKey.Right, scrollDownAction);
        //InputManager.Instance.SetKeyEvent(UseButtonType.Menu, InputMaster.Entity.MenuKey.Left, prevPage);
        //InputManager.Instance.SetKeyEvent(UseButtonType.Menu, InputMaster.Entity.MenuKey.Right, nextPage);
        InputManager.Instance.SetKeyEvent(UseButtonType.Menu, InputMaster.Entity.MenuKey.Enter, confirmAction, true);
    }

    private void Update()
    {
        if (Gamepad.current != null && Gamepad.current.leftStick.magnitude <= .4f)
        {
            isMove= false;
        }
        if (isClick && st.ts == SceneTransit.TransitionStatus.Active)
        {
            if (SceneManager.GetActiveScene().name.Contains("Clear") && scene[nowSelect] == "nextStage")
            {
                GameInfo.nowStage++;
                SceneManager.LoadScene("Shimura"+GameInfo.nowStage);
            }
            else if (SceneManager.GetActiveScene().name.Contains("Over") && scene[nowSelect] == "retry")
            {
                SceneManager.LoadScene("Shimura" + GameInfo.nowStage);
            }
            else SceneManager.LoadScene(scene[nowSelect]);
        }
        else if (scene.Length > 0 && images.Length > 0) 
        {
            for (int i = 0; i < scene.Length; i++)
            {
                if (images.Length <= i)
                {
                    Debug.Log("サイズオーバー");
                }
                else
                {
                    if (nowSelect == i)
                    {
                        images[i].gameObject.SetActive(true);
                        imageNotSelected[i].gameObject.SetActive(false);
                    }
                    else
                    {
                        images[i].gameObject.SetActive(false);
                        imageNotSelected[i].gameObject.SetActive(true);
                    }
                }
            }
        }
        if (pages.Length > 0)
        {
            for (int i = 0;i < pages.Length; i++)
            {
                if (nowPage == i)
                {
                    pages[i].gameObject.SetActive(true);
                }
                else
                {
                    pages[i].gameObject.SetActive(false);
                }
            }
        }
    }
}
