using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject obstaclePrefab;
    private Vector3 spawnPos = new Vector3(25, 0, 0);
    private float startDelay = 2f;
    private float repeatRate = 2f;
    private PlayerController playerControllerScript;

    void Start()
    {
        GameObject player = GameObject.Find("Player");
        playerControllerScript = player != null ? player.GetComponent<PlayerController>() : null;
        if (obstaclePrefab != null)
        {
            BoxCollider obstacleCollider = obstaclePrefab.GetComponent<BoxCollider>();
            if (obstacleCollider != null)
            {
                float localBottom = obstacleCollider.center.y - obstacleCollider.size.y * 0.5f;
                spawnPos.y = -localBottom * Mathf.Abs(obstaclePrefab.transform.localScale.y);
            }
        }
        InvokeRepeating(nameof(SpawnObstacle), startDelay, repeatRate);
    }

    void SpawnObstacle()
    {
        if (playerControllerScript != null && !playerControllerScript.gameOver && obstaclePrefab != null)
        {
            Instantiate(obstaclePrefab, spawnPos, obstaclePrefab.transform.rotation);
        }
        else if (playerControllerScript != null && playerControllerScript.gameOver)
        {
            CancelInvoke(nameof(SpawnObstacle));
        }
    }

    private void OnDisable()
    {
        CancelInvoke(nameof(SpawnObstacle));
    }
}
