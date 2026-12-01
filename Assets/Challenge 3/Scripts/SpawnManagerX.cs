using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManagerX : MonoBehaviour
{
    public GameObject[] objectPrefabs;
    private float spawnDelay = 2;
    private float spawnInterval = 1.5f;

    private PlayerControllerX playerControllerScript;

    // Start is called before the first frame update
    void Start()
    {
        GameObject player = GameObject.Find("Player");
        playerControllerScript = player != null ? player.GetComponent<PlayerControllerX>() : null;
        InvokeRepeating(nameof(SpawnObjects), spawnDelay, spawnInterval);
    }

    // Spawn obstacles
    void SpawnObjects ()
    {
        // Set random spawn location and random object index
        Vector3 spawnLocation = new Vector3(30, Random.Range(5, 15), 0);
        if (objectPrefabs == null || objectPrefabs.Length == 0) return;
        int index = Random.Range(0, objectPrefabs.Length);

        // If game is still active, spawn new object
        if (playerControllerScript != null && !playerControllerScript.gameOver)
        {
            Instantiate(objectPrefabs[index], spawnLocation, objectPrefabs[index].transform.rotation);
        }
        else if (playerControllerScript != null && playerControllerScript.gameOver)
        {
            CancelInvoke(nameof(SpawnObjects));
        }

    }

    private void OnDisable()
    {
        CancelInvoke(nameof(SpawnObjects));
    }
}
