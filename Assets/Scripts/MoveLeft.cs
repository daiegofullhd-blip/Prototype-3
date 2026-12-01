using UnityEngine;

public class MoveLeft : MonoBehaviour
{
    [SerializeField] private float speed = 30f;
    private PlayerController playerControllerScript;
    [SerializeField] private float leftBound = -15f;

    void Start()
    {
        GameObject player = GameObject.Find("Player");
        playerControllerScript = player != null ? player.GetComponent<PlayerController>() : null;
    }

    void Update()
    {
        if (playerControllerScript != null && !playerControllerScript.gameOver)
        {
            transform.Translate(Vector3.left * Time.deltaTime * speed, Space.World);
        }

        if (transform.position.x < leftBound && gameObject.CompareTag("Obstacle"))
        {
            Destroy(gameObject);
        }
    }
}
