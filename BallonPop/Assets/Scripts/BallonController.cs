
using UnityEngine;
using TMPro;

public class BallonController : MonoBehaviour
{
    public float upSpeed = 2f;
    public TMP_Text scoreText;

    int score = 0;
    AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
        else
        {
            Debug.LogError("Score Text is not assigned!");
        }
    }

    void Update()
    {
        transform.Translate(Vector2.up * upSpeed * Time.deltaTime);

        // Check if balloon has been missed
        if (transform.position.y > 7f)
        {
            score = 0;
            scoreText.text = "Score: " + score;

            ResetPosition();
        }
    }

    private void OnMouseDown()
    {
        Debug.Log("Balloon clicked!");

        score++;

        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }

        if (audioSource != null)
        {
            audioSource.Play();
        }

        ResetPosition();
    }

    private void ResetPosition()
    {
        float randomX = Random.Range(-2.5f, 2.5f);

        transform.position = new Vector2(randomX, -7f);
    }
}
