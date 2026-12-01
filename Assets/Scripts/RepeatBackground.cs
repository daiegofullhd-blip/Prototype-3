using UnityEngine;

public class RepeatBackground : MonoBehaviour
{
    private Vector3 startPos;
    private float repeatWidth;

    void Start()
    {
        startPos = transform.position;
        repeatWidth = GetComponent<BoxCollider>().bounds.size.x / 2f;
    }

    void Update()
    {
        if (repeatWidth <= 0f) return;

        while (transform.position.x < startPos.x - repeatWidth)
        {
            transform.position += Vector3.right * repeatWidth;
        }
    }
}
