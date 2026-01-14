using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SceneTransit : MonoBehaviour
{
    [SerializeField]
    Image blindObj;
    [SerializeField]
    public float durationTranIn;
    [SerializeField]
    public float durationTranOut;
    [SerializeField]
    public TransitionStatus ts;
    [SerializeField]
    public AudioSource bgm;

    float timer;
    float volume;

    public enum TransitionStatus
    {
        None,
        FadeIn,
        FadeOut,
        Active
    }
    
    // Start is called before the first frame update
    void Start()
    {
        volume = bgm.volume;
        if (ts == TransitionStatus.FadeOut)
        {
            ts = TransitionStatus.Active;
            CallFadeOut(durationTranOut);
        }
        else if (ts == TransitionStatus.FadeIn)
        {
            ts = TransitionStatus.None;
            CallFadeIn(durationTranIn);
        }
    }

    // Update is called once per frame
    void Update()
    {
        switch(ts)
        {
            case TransitionStatus.FadeIn:
                timer -= Time.deltaTime;
                if (timer < 0) timer = 0;
                blindObj.color = new Color (blindObj.color.r, blindObj.color.g , blindObj.color.b , (1-timer) / durationTranIn) ;
                bgm.volume = (timer / durationTranIn * volume);
                if (timer == 0) ts = TransitionStatus.Active;
                break;
            case TransitionStatus.FadeOut:
                timer -= Time.deltaTime;
                if (timer < 0) timer = 0;
                bgm.volume = ((1 - timer) / durationTranIn * volume);
                blindObj.color = new Color (blindObj.color.r, blindObj.color.g, blindObj.color.b, timer / durationTranIn);
                if (timer == 0) ts = TransitionStatus.None;
                break;
            default:
                break;
        }
    }

    public void CallFadeIn(float duration)
    {
        if (ts == TransitionStatus.None)
        {
            ts = TransitionStatus.FadeIn;
            timer = duration;
        }
        
    }

    public void CallFadeOut(float duration)
    {
        if (ts == TransitionStatus.Active)
        {
            ts = TransitionStatus.FadeOut;
            timer = duration;
        }
    }
}
