using System;
using UnityEngine;

public class PeddleContrlloer : MonoBehaviour
{
    public float moveSpeed;
    Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    private void FixedUpdate()
    {
        TouchMove();
    }
    void TouchMove()
    {
        if (Input.GetMouseButton(0))
        {
            Vector2 touchPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            if (touchPos.x < 0)
            {
                //mve left
                rb.linearVelocity = Vector2.left * moveSpeed;


            }
            else
            {
                //move right
                rb.linearVelocity = Vector2.right * moveSpeed;

            }

        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }
    }
}
