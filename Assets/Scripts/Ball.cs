using UnityEngine;

public class Ball : MonoBehaviour
{
    public Rigidbody2D rb;
    public float startingSpeed = 5f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Gets a value from 0-1
        bool isRight = UnityEngine.Random.value >= 0.5f;

        float xVelocity = (isRight) ? 1f : -1f;

        float yVelocity = UnityEngine.Random.Range(-1, 1);

        rb.linearVelocity = new Vector2 (xVelocity * startingSpeed, yVelocity * startingSpeed);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Paddle") && collision.rigidbody != null)
        {
            rb.linearVelocityY += collision.rigidbody.linearVelocityY * 0.5f;
        }
    }
}
