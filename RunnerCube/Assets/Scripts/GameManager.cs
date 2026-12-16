using System.Collections;
using System.Net;
using UnityEngine;
using TMPro;
public class GameManager : MonoBehaviour
{
   public GameObject obstacle;
   public Transform spawnpoint;
   int score = 0;
   public TextMeshProUGUI scoreText;
   public GameObject PlayButton;
public GameObject Player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    IEnumerator SpawnObstacles()
    {
        while (true)
        {
            float waitTime = Random.Range(0.5f, 2f);
            yield return new WaitForSeconds(waitTime);
            Instantiate(obstacle, spawnpoint.position, Quaternion.identity);

        }
        
    }
    void ScoreUp()
    {
        score++;
        scoreText.text = score.ToString();
    }
    public void GameStart()
    {
        Player.SetActive(true);
        PlayButton.SetActive(false);

        StartCoroutine("SpawnObstacles");
        InvokeRepeating("ScoreUp", 2f, 1f);
    }
}
