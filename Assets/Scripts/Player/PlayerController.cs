    using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using static InputManager;

public class PlayerController : MonoBehaviour
{
    GameObject playerObj;
    Rigidbody2D rb2;
    Animator animator;
    AudioSource audioSource;

    float speed;
    float jumpForce;            
    float maxJumpInput;

    bool isDead = false;

    HangerCheck hc;

    [SerializeField]
    GameObject[] hpCounter;
    [SerializeField]
    float groundCheckDistance;
    [SerializeField]
    float wallCheckDistance;

    [SerializeField]
    AudioClip[] sFX;

    public static int isMove = 0;
    float jumpTimer = 0;
    bool isJump = false;
    Vector3 releaseStartPos = Vector3.zero;
    float releaseStartAngle;
    float releaseTimer = 0;

    GameObject hDamageObj;
    GameObject vDamageObj;

    public void Initialized()
    {
        //Initialize
        playerObj = gameObject;
        rb2 = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        speed = PlayerStatus.playerSpeed;
        jumpForce = PlayerStatus.playerJumpForce;
        maxJumpInput = PlayerStatus.playerJumpInput;
        animator.SetBool("isDead", false);
        audioSource.Play();
        
        Action<KeyState> nextDialogAction = (KeyState state) =>
        {
            if (state == KeyState.wasPressedThisFrame)
            {
                if (DialogBoxInfo.dialogNowID == DialogBoxInfo.dialogEndID)
                {
                    GameManager.Instance.state = Now_State.Active;
                }
                else
                {
                    DialogBoxInfo.dialogNowID++;
                }
            }
        };
        Action<KeyState> jumpAction = (KeyState state) =>
        {
            if (PlayerStatus.playerNowHP > 0)
            {
                if (GameManager.Instance.state == Now_State.Active)
                {
                    if (state == KeyState.wasPressedThisFrame)
                    {
                        if (PlayerStatus.isTrigger != null)
                        {
                            PlayerStatus.isTrigger.GetComponent<FieldIntereaction>()?.FieldTrigger();
                        }
                        //if player is grounded and didn't activate the jump command, activate the jump flag
                        else if (PlayerStatus.isGrounded && !isJump)
                        {
                            audioSource.PlayOneShot(sFX[1]);
                            ChangeAnimStatus(PlayerAnimStatus.JumpUp);
                            isJump = true;
                            rb2.velocity = new Vector2(speed * isMove, 0);
                            rb2.AddForce(transform.up * jumpForce * 25);
                        }
                    }
                    else if (state == KeyState.wasReleasedThisFrame)
                    {
                        //Disactivate the jump flag
                        isJump = false;
                    }
                    else if (state == KeyState.isPressed)
                    {
                        //if jump command input duration is still within the range assigned while the jump flag is activating
                        if (jumpTimer <= maxJumpInput && isJump)
                        {
                            //Apply jump force
                            rb2.AddForce(new Vector2(isMove * 1.1f, 0.3f * (jumpForce - jumpTimer * Time.deltaTime)));
                            jumpTimer += Time.deltaTime;
                            //if at that frame duration just reach the boundary of the range assigned while the jump flag is activating, then disactivate the jump flag
                            if (jumpTimer >= maxJumpInput && isJump) isJump = false;
                        }
                    }
                }
                else if (GameManager.Instance.state == Now_State.Message)
                {
                    if (DialogBoxInfo.dialogNowID == DialogBoxInfo.dialogEndID)
                    {
                        GameManager.Instance.state = Now_State.Active;
                    }
                    else
                    {
                        DialogBoxInfo.dialogNowID++;
                    }
                }
            }
        };
        Action leftAction = () =>
        {
            if (GameManager.Instance.state == Now_State.Active && PlayerStatus.playerNowHP > 0)
            {
                isMove = -1;
                GetComponent<SpriteRenderer>().flipX = true;
            }
        };
        Action rightAction = () =>
        {
            if (GameManager.Instance.state == Now_State.Active && PlayerStatus.playerNowHP > 0)
            {
                isMove = 1;
                GetComponent<SpriteRenderer>().flipX = false;
            }
        };
        Action<KeyState> pauseAction = (KeyState state) =>
        {
            if (state == KeyState.wasPressedThisFrame && PlayerStatus.playerNowHP > 0)
            {
                if (GameManager.Instance.state == Now_State.Active)
                {
                    Time.timeScale = 0;
                    GameManager.Instance.state = Now_State.Pause;
                }
                else if (GameManager.Instance.state == Now_State.Pause)
                {
                    Time.timeScale = 1;
                    GameManager.Instance.state = Now_State.Active;
                }
            }
        };
        InputManager.Instance.SetKeyEvent(UseButtonType.Player, InputMaster.Entity.FieldKey.Jump, jumpAction, true);
        InputManager.Instance.SetKeyEvent(UseButtonType.Player, InputMaster.Entity.FieldKey.Left, leftAction);
        InputManager.Instance.SetKeyEvent(UseButtonType.Player, InputMaster.Entity.FieldKey.Right, rightAction);
        InputManager.Instance.SetKeyEvent(UseButtonType.Player, InputMaster.Entity.FieldKey.Pause, pauseAction, true);
        InputManager.Instance.SetKeyEvent(UseButtonType.Message, InputMaster.Entity.FieldKey.Jump, nextDialogAction, true);
    }

    private void Update()
     {
        transform.rotation = Quaternion.identity;

        if (Time.timeScale == 0) audioSource.Pause();
        else if (!audioSource.isPlaying) audioSource.Play();

        if (PlayerStatus.playerNowHP <= 0)
        {
            if (PlayerStatus.playerAnimStatus != PlayerAnimStatus.Death)
            {
                ChangeAnimStatus(PlayerAnimStatus.Death);
                audioSource.PlayOneShot(sFX[4]);
            }
            else if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= .9f && !isDead)
            {
                isDead = true;
                GameObject.Find("CanvasGroup").GetComponent<SceneTransit>().CallFadeIn(1);
            }
            return;
        }

        CheckGround();
        CheckDamage();
    }

    void CheckGround()
    {
        RaycastHit2D g_Check = Physics2D.Raycast(transform.position, -Vector2.up, groundCheckDistance, 1 << 6);
        Debug.DrawRay(transform.position, -Vector2.up * groundCheckDistance, Color.red, 0, true);
        if (g_Check && PlayerStatus.playerAnimStatus != PlayerAnimStatus.JumpUp && PlayerStatus.isHang == null)
        {
            if (PlayerStatus.playerAnimStatus != PlayerAnimStatus.Run && isMove != 0) ChangeAnimStatus(PlayerAnimStatus.Run);
            else if (PlayerStatus.playerAnimStatus != PlayerAnimStatus.Idle && isMove == 0) ChangeAnimStatus(PlayerAnimStatus.Idle);
            else if (PlayerStatus.playerAnimStatus == PlayerAnimStatus.KnockBack) ChangeAnimStatus(PlayerAnimStatus.Idle);
            transform.Translate(speed * Time.deltaTime * isMove, 0, 0);
            PlayerStatus.isGrounded = true;
            jumpTimer = 0;
            if (Mathf.Abs(rb2.velocity.x) > 0.002f)
            {
                var vec = rb2.velocity;
                vec.y = 0;
                vec.x /= 2;
                rb2.velocity = vec;
                if (Mathf.Abs(rb2.velocity.x) <= .2f)
                {
                    rb2.velocity = new Vector2(0, rb2.velocity.y);
                }
            }
            if (PlayerStatus.playerAnimStatus == PlayerAnimStatus.Idle)
            {
                rb2.velocity = Vector2.zero;
            }
        }
        else
        {
            if (PlayerStatus.isGrounded)
                rb2.AddForce(new Vector2(speed * isMove, 0));
            PlayerStatus.isGrounded = false;

            if (rb2.velocity.y < -0.1f && PlayerStatus.isHang == null)
            {
                if (PlayerStatus.playerAnimStatus != PlayerAnimStatus.Spin && PlayerStatus.playerAnimStatus != PlayerAnimStatus.KnockBack) ChangeAnimStatus(PlayerAnimStatus.JumpDown);
            }
        }
    }

    void CheckDamage()
    {
        var vec = transform.position;
        vec.x -= wallCheckDistance;
        RaycastHit2D[] w_Check = Physics2D.RaycastAll(vec, Vector2.right, wallCheckDistance * 2);
        Debug.DrawRay(vec, Vector2.right * wallCheckDistance * 2, Color.green, 0, true);
        bool isHit = false;
        if (w_Check == null) hDamageObj = null;
        for (int i = 0; i < w_Check.Length; i++)
        {
            hc = w_Check[i].transform.gameObject.GetComponent<HangerCheck>();
            if (hc != null)
            {
                isHit = true;
                if (hc.fieldObjType == InteractiveType.Damage)
                {
                    if (hDamageObj != w_Check[i].transform.gameObject)
                    {
                        ChangeAnimStatus(PlayerAnimStatus.KnockBack);
                        PlayerStatus.playerNowHP -= 1;
                        audioSource.PlayOneShot(sFX[3]);
                        hDamageObj = w_Check[i].transform.gameObject;
                    }
                }
                else hDamageObj = null;
                break;
            }
        }
        if (!isHit)
        {
            hDamageObj = null;
        }
        vec = transform.position;
        RaycastHit2D[] v_Check = Physics2D.RaycastAll(vec, Vector2.down, groundCheckDistance);
        Debug.DrawRay(vec, Vector2.down * groundCheckDistance, Color.blue, 0, true);
        isHit = false;
        if (v_Check == null) vDamageObj = null;
        for (int i = 0; i < v_Check.Length; i++)
        {
            hc = v_Check[i].transform.gameObject.GetComponent<HangerCheck>();
            if (hc != null)
            {
                isHit = true;
                if (hc.fieldObjType == InteractiveType.Damage)
                {
                    if (vDamageObj != v_Check[i].transform.gameObject && hDamageObj != v_Check[i].transform.gameObject)
                    {
                        ChangeAnimStatus(PlayerAnimStatus.KnockBack);
                        PlayerStatus.playerNowHP -= 1;
                        audioSource.PlayOneShot(sFX[3]);

                        vDamageObj = v_Check[i].transform.gameObject;
                    }   
                }
                else vDamageObj = null;
                break;
            }
        }
        if (!isHit)
        {
            vDamageObj = null;
        }
    }

    public void ChangeAnimStatus(PlayerAnimStatus status)
    {
        if (PlayerStatus.playerAnimStatus == status) return;
        if (status != PlayerAnimStatus.KnockBack) PlayerStatus.playerAnimStatus = status;
        Debug.Log("Changing Animation Status: " + PlayerStatus.playerAnimStatus);  
        switch (PlayerStatus.playerAnimStatus)
        {
            case PlayerAnimStatus.Idle:
                animator.SetBool("isJumpUp", false);
                animator.SetBool("isJumpDown", false);
                animator.SetBool("isRun", false);
                animator.SetBool("isSpin", false);
                animator.SetBool("isKnockBack", false);
                rb2.velocity = new Vector2(rb2.velocity.x / 2, 0);
                audioSource.clip = null;
                break;
            case PlayerAnimStatus.Run:
                animator.SetBool("isJumpUp", false);
                animator.SetBool("isJumpDown", false);
                animator.SetBool("isRun", true);
                animator.SetBool("isSpin", false);
                animator.SetBool("isKnockBack", false);
                rb2.velocity = new Vector2(rb2.velocity.x / 2, 0);
                audioSource.clip = sFX[0];
                audioSource.pitch = 1;
                audioSource.loop = true;
                audioSource.Play();
                break;
            case PlayerAnimStatus.Spin:
                animator.SetBool("isJumpUp", false);
                animator.SetBool("isJumpDown", false);
                animator.SetBool("isRun", false);
                animator.SetBool("isSpin", true);
                animator.SetBool("isKnockBack", false);
                audioSource.clip = null;
                break;
            case PlayerAnimStatus.JumpUp:
                animator.SetBool("isJumpUp", true);
                animator.SetBool("isJumpDown", false);
                animator.SetBool("isRun", false);
                animator.SetBool("isSpin", false);
                animator.SetBool("isKnockBack", false);
                audioSource.clip = null;
                break;
            case PlayerAnimStatus.JumpDown:
                animator.SetBool("isJumpUp", false);
                animator.SetBool("isJumpDown", true);
                animator.SetBool("isRun", false);
                animator.SetBool("isSpin", false);
                animator.SetBool("isKnockBack", false);
                audioSource.clip = null;
                break;
            case PlayerAnimStatus.KnockBack:
                if (PlayerStatus.playerAnimStatus != PlayerAnimStatus.KnockBack && PlayerStatus.playerAnimStatus != PlayerAnimStatus.Spin)
                {
                    animator.SetBool("isKnockBack", true);
                    animator.SetBool("isJumpUp", false);
                    animator.SetBool("isJumpDown", false);
                    animator.SetBool("isRun", false);
                    animator.SetBool("isSpin", false);
                    audioSource.clip = null;
                }
                DamageEffect(.5f);
                VibrateGamepad(.5f, 1, .5f);

                break;
            case PlayerAnimStatus.Death:
                animator.SetBool("isDead", true);
                audioSource.clip = null;
                break;
        }
    }

    void KnockBack(float force, float dir, int damage = 1)
    {
        rb2.AddForce(transform.up * force);
        rb2.AddForce(transform.right * force * 3 * dir);
        PlayerStatus.playerNowHP -= damage;
        audioSource.PlayOneShot(sFX[3]);
    }

    IEnumerator VibrateGamepad(float lowFrequency, float highFrequency, float duration)
    {
        if (Gamepad.current != null)
        {
            Gamepad.current.SetMotorSpeeds(lowFrequency, highFrequency);
            yield return new WaitForSeconds(duration);
            Gamepad.current.SetMotorSpeeds(0, 0); 
        }
    }

    IEnumerator DamageEffect(float duration)
    {
        GetComponent<SpriteRenderer>().color = Color.red;
        yield return new WaitForSeconds(duration);
        GetComponent<SpriteRenderer>().color = Color.clear;
    }
}

