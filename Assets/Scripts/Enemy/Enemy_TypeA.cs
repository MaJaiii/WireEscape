using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_TypeA : MonoBehaviour
{

    [SerializeField]
    bool isTraceOff;

    Transform traceObj;
    Vector3 lastPos;

    int isMove = -5;

    SpriteRenderer spriteRenderer;

    // Start is called before the first frame update
    void Start()
    {
        traceObj = null;
        lastPos = transform.position;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if (traceObj == null)
        {
            CheckNearbyFieldObj(2);
            transform.Translate(isMove * Time.deltaTime, 0, 0);
            if (isMove < 0) spriteRenderer.flipX = true;
            else spriteRenderer.flipX = false;
            CheckTraceTarget(5);
        }
        else
        {
            if (isTraceOff) CheckTraceOff(6);
            if (traceObj == null) return;
            if (traceObj.position.x < transform.position.x) spriteRenderer.flipX = true;
            else spriteRenderer.flipX= false;
            transform.Translate(Time.deltaTime * 3 * Mathf.Sign(traceObj.position.x - transform.position.x), 0, 0);
            if (Mathf.Abs(transform.position.y - traceObj.position.y) > 0.1f)
            {
                transform.Translate(0, Time.deltaTime * 3 * Mathf.Sign(traceObj.position.y - transform.position.y), 0);
            }
        }
    }

    void CheckNearbyFieldObj(float distance)
    {
        RaycastHit2D[] hits = Physics2D.RaycastAll(transform.position, transform.right * isMove, distance);
        foreach (RaycastHit2D hit in hits)
        {
            if (hit.distance == 0) continue;
            if (hit.transform.GetComponent<HangerCheck>() != null)
            {
                isMove *= -1;
                return;
            }
        }
    }

    void CheckTraceTarget(float radius)
    {
        for (int i = 0; i < 365; i++)
        {
            RaycastHit2D[] hits = Physics2D.RaycastAll(transform.position, Quaternion.Euler(0, 0, i) * transform.up, radius);
            Array.Sort(hits, (x, y) => x.distance.CompareTo(y.distance));
            foreach (RaycastHit2D hit in hits)
            {
                if (hit.distance == 0) continue;
                if (hit.transform.GetComponent<HangerCheck>() != null) break;
                if (hit.transform.CompareTag("Player"))
                {
                    traceObj = hit.transform;
                    return; 
                }
            }
        }
    }

    void CheckTraceOff(float radius)
    {
        if ((traceObj.position - transform.position).magnitude > radius)
        {
            traceObj = null ;
            return;
        }
        float angle = (traceObj.position - transform.position).x/ (traceObj.position - transform.position).y * Mathf.Rad2Deg;
        GameObject temp = Instantiate(new GameObject("tempEnemyTypeA"), transform.position, Quaternion.Euler(new Vector3(0,0,angle)));
        RaycastHit2D[] hits = Physics2D.RaycastAll(temp.transform.position, temp.transform.up, radius);
        Destroy(temp);
        Array.Sort(hits, (x, y) => x.distance.CompareTo(y.distance));
        foreach(RaycastHit2D hit in hits)
        {
            if (hit.distance == 0) continue;
            if (hit.transform.CompareTag("Player")) return;
            if (hit.transform.GetComponent<HangerCheck>() !=null)
            {
                traceObj = null;
                return;
            }
        }
    }
}
