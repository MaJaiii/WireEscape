using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using static InputManager;

public class Pointer : MonoBehaviour
{

    public GameObject arrowObj;
    public LineRenderer lineRenderer;
    [SerializeField]
    Vector2[] positions;

    [SerializeField]
    AudioSource playerAudioSource;
    [SerializeField]
    AudioClip shootSFX;

    Vector2 tempVelocity;
    Vector3 lastPos;

    int layerMask;
    float timer;

    bool isWireShoot = false;

    private void Start()
    {
        playerAudioSource = GetComponent<AudioSource>();
        positions = new Vector2[] { };
        layerMask = 1 << 7;
        layerMask = ~layerMask;
        WireInfo.wireStatus = WireStatus.None;
        lineRenderer.enabled = false;
        Action<KeyState> shootAction = (KeyState state) =>
        {
            if (state == KeyState.wasPressedThisFrame && Time.timeScale != 0)
            {
                //if the wire is not activated
                if (WireInfo.wireStatus == WireStatus.None && InputManager.aimAngle != Mathf.Infinity)
                {
                    isWireShoot = true;
                    RaycastHit2D[] hit = Physics2D.RaycastAll(this.transform.position, arrowObj.transform.up, WireInfo.wireMaxLength, layerMask);
                    playerAudioSource.pitch = 4;
                    playerAudioSource.PlayOneShot(shootSFX);
                    playerAudioSource.pitch = 1;
                    bool isFound = CheckTargetInSector(arrowObj.transform, 60);
                    if (!isFound) 
                    {
                        positions = new Vector2[] 
                        {
                            transform.position, 
                            new Vector2(transform.position.x + Mathf.Cos(aimAngle * Mathf.Deg2Rad) * WireInfo.wireMaxLength, 
                                        transform.position.y + Mathf.Sin(aimAngle * Mathf.Deg2Rad) * WireInfo.wireMaxLength) 
                        };
                        lineRenderer.enabled = true;
                    }

                    WireInfo.wireStatus = WireStatus.OnGo;
                    WireInfo.wireNowAngle = InputManager.aimAngle;

                    
                }
                if (positions.Length > 0) lineRenderer.SetPositions(dimensionUp(positions));

            }
            if (state == KeyState.wasReleasedThisFrame)
            {

                WireInfo.wireStatus = WireStatus.None;
                positions = new Vector2[] {gameObject.transform.position};
                lineRenderer.enabled = false;
                if (PlayerStatus.isHang != null)
                {
                    FurikoLine frk = PlayerStatus.isHang.gameObject.GetComponent<FurikoLine>();
                    if (frk != null)
                    {
                        if (frk.isPull)
                        {
                            Rigidbody2D rb2 = GetComponent<Rigidbody2D>();
                            if (rb2 != null)
                            {
                                //rb2.AddForce((PlayerStatus.isHang.position - this.transform.position) * 90);
                                rb2.velocity = tempVelocity;
                            }
                        }
                        frk.endPos = null;
                    }
                    PlayerStatus.isHang = null;
                    //GetComponent<PlayerController>().ChangeAnimStatus(PlayerAnimStatus.JumpUp);
                    isWireShoot = false;
                }
            }
        };
        InputManager.Instance.SetKeyEvent(UseButtonType.Player, InputMaster.Entity.FieldKey.WireShoot, shootAction, true);
    }

    bool CheckTargetOnRay(Transform origin, Vector3 direction)
    {
        RaycastHit2D[] hit = Physics2D.RaycastAll(origin.transform.position, direction, WireInfo.wireMaxLength, layerMask);
        for (int i = 0; i < hit.Length; i++)
        {
            if (hit[i].distance > 0)
            {
                if (isWireShoot)
                {
                    HangerCheck hg = hit[i].collider.gameObject.GetComponent<HangerCheck>();
                    if (hg != null)
                    {
                        switch (hg.fieldObjType)
                        {
                            case InteractiveType.Hangable:
                                WireInfo.wireNowLength = hit[i].distance;
                                hit[i].collider.gameObject.GetComponent<FurikoLine>().Hang(this.gameObject);
                                break;
                            case InteractiveType.Reflection:
                                RaycastHit2D hit2 = Physics2D.Raycast(hit[i].point, AngleToVector2(180 - aimAngle), WireInfo.wireMaxLength - hit[i].distance);
                                Vector2 finalPos;
                                if (hit2) finalPos = hit2.point;
                                else finalPos = (Vector2)hit[i].point + AngleToVector2(180 - aimAngle) * (WireInfo.wireMaxLength - hit[i].distance);
                                positions = new Vector2[] { transform.position, hit[i].point, finalPos };
                                lineRenderer.enabled = true;
                                break;
                            case InteractiveType.Enemy:
                                lineRenderer.enabled = true;
                                break;
                            default:
                                positions = new Vector2[] { transform.position, hit[i].point };
                                lineRenderer.enabled = true;
                                break;
                        }
                        VibrateGamepad(1, .5f, .5f);
                        return true;
                    }
                }
                else
                {
                    TargetMarking tm = hit[i].transform.GetComponent<TargetMarking>();
                    if (tm != null)
                    {
                        PlayerStatus.isTarget = hit[i].transform;
                        return true;
                    }
                }
            }
        }
        return false;
    }

    bool CheckTargetInSector(Transform origin, float angleOfSector)
    {
        float startAng = aimAngle;
        for (int j = 0; j < angleOfSector / 2; j++)
        {
            if (CheckTargetOnRay(origin, Quaternion.Euler(new Vector3(0, 0, startAng + j - 90)) * transform.up))
            {
                return true;
            }
            else
            {
                if (CheckTargetOnRay(origin, Quaternion.Euler(new Vector3(0, 0, startAng - j - 90)) * transform.up))
                {
                    return true;
                }
            }
        }
        return false;
    }

    // Update is called once per frame
    void Update()
    {
        tempVelocity = (transform.position - lastPos) / Time.deltaTime;
        if (lastPos != this.transform.position)
        { 
            lastPos = this.transform.position;
        }
        
        //Disactivate arrow if Right stick is not input or the wire is still shooting 
        if (InputManager.aimAngle == Mathf.Infinity || WireInfo.wireStatus == WireStatus.OnGo && Time.timeScale != 0)
        {
            arrowObj.SetActive(false);
            PlayerStatus.isTarget = null;
        }
        else
        {
            arrowObj.SetActive(true);
            arrowObj.transform.rotation = Quaternion.Euler(0,0,InputManager.aimAngle - 90);
            if(!isWireShoot) CheckTargetInSector(arrowObj.transform, 60);
            lineRenderer.SetPosition(0, this.transform.position);
        }
        if (lineRenderer.enabled && timer <= PlayerStatus.playerWireShootTimeLimit) 
        {
            timer += Time.deltaTime;
            if (lineRenderer.GetPosition(0) != transform.position)
            {
                Vector3 diff = transform.position - lineRenderer.GetPosition(0);
                for (int i = 0; i < lineRenderer.positionCount; i++)
                {
                    lineRenderer.SetPosition(i, lineRenderer.GetPosition(i) + diff);
                }
            }
            if (timer >= PlayerStatus.playerWireShootTimeLimit)
            {
                lineRenderer.enabled = false;
                timer = 0;
            }
        }

        
	}

    Vector2 AngleToVector2(float angle)
    {
        float radians = angle * Mathf.Deg2Rad;

        return new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));
    }

    Vector3[] dimensionUp(Vector2[] vector2)
    {
        Vector3[] vector3 = new Vector3[vector2.Length];
        for (int i = 0; i < vector2.Length; i++)
        {
            vector3[i] = new Vector3(vector2[i].x, vector2[i].y, 0);
        }
        return vector3;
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
}
