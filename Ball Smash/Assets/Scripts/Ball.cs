using UnityEngine;

public class Ball : MonoBehaviour
{
    public float moveSpeed;
    Rigidbody2D rb;

    public void Awake()
    {
        
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnMouseDown()
    {
        GameObject.Find("GameManager").GetComponent<GameManager>().ScoreUp();
        Destroy(gameObject); 
    }
}
