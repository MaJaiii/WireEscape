using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class FurikoLine : MonoBehaviour
{

    [SerializeField]
    LineRenderer lineRenderer;
    [SerializeField]
    public Transform startPos;
    [SerializeField]
    public Transform endPos;

    [SerializeField]
    float height;

    public bool isPull;
    //Ratio of displacement of x-coor and y-coor
    float rateXY;

    int dir_X;
    int dir_Y;
    float lengthLastFrame;
    private void Awake()
    {
        startPos = this.transform;
        isPull = false;
        lineRenderer.enabled = false;


        lengthLastFrame = Mathf.Infinity;
    }

    // Update is called once per frame
    void Update()
    {

        if (height <= 0)
        {
            height = CheckGroundInSector(this.transform, 180);
        }
        if (PlayerStatus.isHang == this.transform)
        {
            if (PlayerStatus.playerAnimStatus != PlayerAnimStatus.Spin)
            {
                endPos.GetComponent<PlayerController>().ChangeAnimStatus(PlayerAnimStatus.Spin);
            }
            if (isPull)
            {
                if (dir_X > 0) 
                    endPos.position += new Vector3
                    ((endPos.position - startPos.position).magnitude * Mathf.Min(rateXY, 2.5f) * Time.deltaTime * 1.5f, 0, 0);
                else
                    endPos.position -= new Vector3
                    ((endPos.position - startPos.position).magnitude * Mathf.Min(rateXY, 2.5f) * Time.deltaTime * 1.5f, 0, 0);
                if (dir_Y > 0)
                    endPos.position += new Vector3
                    (0, (endPos.position - startPos.position).magnitude * Time.deltaTime, 0);
                else
                    endPos.position -= new Vector3
                    (0, (endPos.position - startPos.position).magnitude * Time.deltaTime, 0);
                var distance = (endPos.position - startPos.position).magnitude;
                
                if (distance <= height / 2 || lengthLastFrame <= distance) 
                { 
                    isPull = false; 
                }
                else
                {
                    lengthLastFrame = distance;
                }
            }
            else
            {
                endPos.gameObject.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;

            }
            var positions = new Vector3[] { startPos.position, endPos.position };
            lineRenderer?.SetPositions(positions);
            lineRenderer.enabled = true;
            
        }
        else
        {
            endPos = null;
            gameObject.GetComponent<HingeJoint2D>().connectedBody = null;
            lineRenderer.enabled = false;
            lengthLastFrame = Mathf.Infinity;
        }
    }

    public void Hang(GameObject furiko)
    {
        endPos = furiko.transform;
        
        gameObject.GetComponent<HingeJoint2D>().connectedBody = endPos.gameObject.GetComponent<Rigidbody2D>();
        PlayerStatus.isHang = this.transform;
        if ((endPos.position - startPos.position).magnitude > Mathf.Min(height / 2, WireInfo.wireMaxLength / 2))
        {
            isPull = true;
            if (endPos.position.x > startPos.position.x) dir_X = -1; else dir_X = 1;
            if (endPos.position.y > startPos.position.y) dir_Y = -1; else dir_Y = 1;
        }
        rateXY = Mathf.Abs(endPos.position.x - startPos.position.x) / Mathf.Abs(endPos.position.y - startPos.position.y);
        Debug.Log(this.gameObject.name);
    }

    float CheckGroundInSector(Transform origin, int angleOfSector)
    {
        Vector3 startPos = origin.position;
        float startAng = 180;
        float shortestDist = Mathf.Infinity;
        for (int j = -angleOfSector / 2; j < angleOfSector / 2; j++)
        {
            RaycastHit2D[] hits = Physics2D.RaycastAll(startPos, Quaternion.Euler(0, 0, startAng + j) * transform.up, 0);
            foreach (RaycastHit2D hit in hits)
            {
                if (hit.distance < shortestDist && hit.transform.gameObject.GetComponent<HangerCheck>() != null && hit.distance > 0) 
                    shortestDist = hit.distance;
            }
        }
        if (shortestDist == Mathf.Infinity) shortestDist = WireInfo.wireMaxLength;
        return shortestDist / 2;
    }


}
