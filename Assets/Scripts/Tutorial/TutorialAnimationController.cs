using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TutorialAnimationController : MonoBehaviour
{
    [SerializeField]
    int page;
    [SerializeField]
    Animator playerAnimator;
    [SerializeField]
    Rigidbody2D rb2;
    [SerializeField]
    Animator buttonAnimator1;
    [SerializeField]
    Animator buttonAnimator2;
    [SerializeField]
    GameObject arrowObj;
    [SerializeField]
    GameObject hangerObj;
    [SerializeField]
    TextMeshProUGUI text;

    int lastPage = 0;
    float timer;
    int isFlip = -1;
    float dist;
    float rateXY;
    int nowStep;


    private void Awake()
    {
        if (playerAnimator == null) Debug.LogError("playerAnimator not found");
        if (buttonAnimator1 == null) Debug.LogError("buttonAnimator1 not found");
        if (buttonAnimator2 == null) Debug.LogError("buttonAnimator2 not found");
    }

    // Update is called once per frame
    void Update()
    {

        if (lastPage != page)
        {
            Debug.Log("Switch to page " + page);
            lastPage = page;
            timer = 0;
            switch (page)
            {
                case 0:
                    playerAnimator.GetComponent<SpriteRenderer>().flipX = false;
                    playerAnimator.gameObject.transform.localPosition = new Vector3(-700, -583.5f);
                    playerAnimator.SetBool("isWalk", false);
                    
                    break;
                case 1:
                    playerAnimator.GetComponent<SpriteRenderer>().flipX = false;
                    playerAnimator.gameObject.transform.localPosition = new Vector3(-700, -583.5f);
                    playerAnimator.SetInteger("nowStep", 0);
                    nowStep = 0;
                    
                    break;
                case 2:
                    playerAnimator.GetComponent<SpriteRenderer>().flipX = false;
                    playerAnimator.gameObject.transform.localPosition = new Vector3(-700, -583.6f);
                    playerAnimator.SetInteger("nowStep", 0);
                    nowStep = 0;
                    arrowObj.SetActive(false);
                    dist = (playerAnimator.gameObject.transform.position - hangerObj.transform.position).magnitude;
                    hangerObj.GetComponent<HingeJoint2D>().connectedBody = null;
                    playerAnimator.GetComponent<LineRenderer>().enabled = false;
                    rateXY = Mathf.Abs(hangerObj.transform.position.x - playerAnimator.gameObject.transform.position.x) / Mathf.Abs(hangerObj.transform.position.y - playerAnimator.gameObject.transform.position.y);
                    
                    break;
            }
        }
        switch (page)
        {
            case 0:
                timer += Time.deltaTime;
                text.text = "Lスティック いどう";
                if (playerAnimator.GetBool("isWalk"))
                {
                    if (isFlip == 1)
                    {
                        playerAnimator.GetComponent<SpriteRenderer>().flipX = false;
                        playerAnimator.gameObject.transform.localPosition = new Vector3(-700 + timer * 9 / 2, -583.5f);
                    }
                    else
                    {
                        playerAnimator.GetComponent<SpriteRenderer>().flipX = true;
                        playerAnimator.gameObject.transform.localPosition = new Vector3(-691 - timer * 9 / 2, -583.5f);
                    }
                    if (timer >= 2)
                    {
                        playerAnimator.SetBool("isWalk", false);
                        timer = 0;
                    }
                }
                else
                {
                    if (timer >= 2)
                    {
                        playerAnimator.SetBool("isWalk", true);
                        timer = 0;
                        isFlip = -isFlip;
                    }
                }
                break;
            case 1:
                text.text = "Aボタン ジャンプ";
                switch (playerAnimator.GetInteger("nowStep"))
                {
                    case 0:
                        timer += Time.deltaTime;
                        if (timer >= 1.5f)
                        {
                            rb2.AddForce(transform.up * (250 + 50 * nowStep));
                            playerAnimator.SetInteger("nowStep", 1);
                        }
                        break;
                    case 1:
                        if (rb2.velocity.y < 0) playerAnimator.SetInteger("nowStep", 2);
                        break;
                    case 2:
                        RaycastHit2D g_Check = Physics2D.Raycast(playerAnimator.gameObject.transform.position, -Vector2.up, 1.1f, 1 << 6);
                        Debug.DrawRay(playerAnimator.gameObject.transform.position, -Vector2.up * 1.1f, Color.red, 0, true);
                        if (g_Check)
                        {
                            rb2.velocity = new Vector2(0, 0);
                            playerAnimator.SetInteger("nowStep", 3);
                        }
                        break;
                    case 3:
                        if (playerAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                        {
                            nowStep = 1 - nowStep;
                            playerAnimator.SetInteger("nowStep", 0);
                            timer = 0;
                        }
                        break;
                }
                break;
            case 2:
                text.text = "Rスティック エイム";
                playerAnimator.transform.rotation = Quaternion.identity;
                if (nowStep == 0)
                {
                    switch (playerAnimator.GetInteger("nowStep"))
                    {
                        case 0:
                            timer += Time.deltaTime;
                            if (timer >= 1.5f && timer < 2)
                            {
                                arrowObj.SetActive(true);
                                timer = 3;
                            }
                            if (timer > 4.5f)
                            {
                                playerAnimator.GetComponent<LineRenderer>().SetPositions(new Vector3[] { playerAnimator.transform.position, hangerObj.transform.position });
                                playerAnimator.GetComponent<LineRenderer>().enabled = true;
                                arrowObj.SetActive(false);
                                timer = 0;
                                playerAnimator.SetInteger("nowStep", 1);
                            }
                            break;
                        case 1:
                            playerAnimator.GetComponent<LineRenderer>().SetPositions(new Vector3[]{playerAnimator.transform.position, hangerObj.transform.position});
                            if ((playerAnimator.gameObject.transform.position - hangerObj.transform.position).magnitude > 2)
                            {
                                playerAnimator.gameObject.transform.position += new Vector3(dist * Mathf.Min(rateXY, 1) * Time.deltaTime * .85f, dist * Time.deltaTime * .85f, 0) ;
                            }
                            else
                            {
                                hangerObj.GetComponent<HingeJoint2D>().connectedBody = playerAnimator.gameObject.GetComponent<Rigidbody2D>();
                                timer = 0;
                                playerAnimator.SetInteger("nowStep", 2);
                            }
                            break;
                        case 2:
                            
                            if (timer < .35f)
                            {
                                timer += Time.deltaTime;
                                playerAnimator.GetComponent<LineRenderer>().SetPositions(new Vector3[] { playerAnimator.transform.position, hangerObj.transform.position });
                            }
                            else 
                            {
                                hangerObj.GetComponent<HingeJoint2D>().connectedBody = null;
                                playerAnimator.GetComponent<LineRenderer>().enabled = false;
                                RaycastHit2D g_Check = Physics2D.Raycast(playerAnimator.gameObject.transform.position, -Vector2.up, 1.1f, 1 << 6);
                                Debug.DrawRay(playerAnimator.gameObject.transform.position, -Vector2.up * 1.1f, Color.red, 0, true);
                                if (g_Check)
                                {
                                    playerAnimator.SetInteger("nowStep", 0);
                                }
                                else if (playerAnimator.transform.localPosition.x >= -686)
                                {
                                    playerAnimator.transform.localPosition = new Vector3(-705, -580, 0);
                                }
                            }

                            break;
                    }
                }
                break;
        }
    }
}
