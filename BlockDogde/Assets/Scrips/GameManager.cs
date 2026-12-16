
using System;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject block;
    public float maxX;
    public Transform spawnPoint;
    public float spawnRate;

    bool gameStarted = false;

public GameObject tapText;
public TextMeshProUGUI scoreText;
int score = 0;

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && !gameStarted)
        {
            StarSpawn();
            gameStarted = true;
            tapText.SetActive(false);
        }
    }

    private void StarSpawn()
    {
        gameStarted = true;
        InvokeRepeating("SpawnBlock", 0.5f, spawnRate);
    }

    private void SpawnBlock()
    {
        Vector3 spawnPos = spawnPoint.position;
        spawnPos.x = UnityEngine.Random.Range(-maxX, maxX);

        Instantiate(block, spawnPos, Quaternion.identity);
        score++;
        scoreText.text = score.ToString();
    }
}
