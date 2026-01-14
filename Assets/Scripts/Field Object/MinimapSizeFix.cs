using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MinimapSizeFix : MonoBehaviour
{
    [SerializeField]
    HangerCheck hg;

    SpriteRenderer spriteRenderer;
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        spriteRenderer.size = hg.GetComponent<SpriteRenderer>().size;
    }
}
