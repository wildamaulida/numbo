using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class renameObjects : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).name = "pos (" + (i + 1) + ")";
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
