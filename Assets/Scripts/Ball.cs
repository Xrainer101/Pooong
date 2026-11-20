using System.Collections;
using UnityEngine;

public class Ball : MonoBehaviour
{
    public Rigidbody2D rb;
    public float startingSpeed = 5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(resetBall());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator resetBall()
    {
        yield return new WaitForSeconds(1f);

        transform.position = Vector3.zero;

        // Gets a value from 0-1
        bool isRight = UnityEngine.Random.value >= 0.5f;

        float xVelocity = (isRight) ? 1f : -1f;

        float yVelocity = UnityEngine.Random.Range(-1, 1);

        rb.linearVelocity = new Vector2(xVelocity * startingSpeed, yVelocity * startingSpeed);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Paddle"))
        {
            rb.linearVelocityY += collision.rigidbody.linearVelocityY * 0.5f;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("ScoreZoneLeft"))
        {
            GameManager.Instance.rightHasScored();
            StartCoroutine(resetBall());
        }

        if (collision.gameObject.CompareTag("ScoreZoneRight"))
        {
            GameManager.Instance.leftHasScored();
            StartCoroutine(resetBall());
        }
    }
}
