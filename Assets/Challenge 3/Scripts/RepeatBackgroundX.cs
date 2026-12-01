using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RepeatBackgroundX : MonoBehaviour
{
    private Vector3 startPos;
    private float repeatWidth;

    private void Start()
    {
        startPos = transform.position; // Establish the default starting position 
        repeatWidth = GetComponent<BoxCollider>().bounds.size.x / 2f;
    }

    private void Update()
    {
        // If background moves left by its repeat width, move it back to start position
        if (repeatWidth <= 0f) return;

        while (transform.position.x < startPos.x - repeatWidth)
        {
            transform.position += Vector3.right * repeatWidth;
        }
    }

 
}


