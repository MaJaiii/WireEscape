using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColliderFix : MonoBehaviour
{
    // Start is called before the first frame update

    BoxCollider2D bc2;
    
    void Start()
    {
        bc2 = GetComponent<BoxCollider2D>();
    }

    // Update is called once per frame
    void Update()
    {
        bc2.size = GetComponent<SpriteRenderer>().size;
        bc2.offset = Vector2.zero;
    }
}
