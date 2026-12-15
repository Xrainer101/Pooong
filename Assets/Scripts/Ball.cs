using System.Collections;
using UnityEngine;

public class Ball : MonoBehaviour
{
    public Rigidbody2D rb;
    [SerializeField] private BoxCollider2D collider;
    public float startingSpeed = 5f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        collider = GetComponent<BoxCollider2D>();
        StartCoroutine(ResetBall());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator ResetBall()
    {
        collider.enabled = false;
        transform.position = Vector3.zero;
        rb.linearVelocity = Vector3.zero;

        yield return new WaitForSeconds(1f);

        // Gets a value from 0-1
        bool isRight = UnityEngine.Random.value >= 0.5f;

        float xVelocity = (isRight) ? 1f : -1f;

        float yVelocity = UnityEngine.Random.Range(-1, 1);

        rb.linearVelocity = new Vector2(xVelocity * startingSpeed, yVelocity * startingSpeed);
        collider.enabled = true;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Paddle"))
        {
            Debug.Log("Paddle hit");
            SoundEffectManager.Instance.Play(0);
            rb.linearVelocityY += collision.rigidbody.linearVelocityY * 0.5f;
        }
        if (collision.gameObject.CompareTag("Wall"))
        {
            SoundEffectManager.Instance.Play(1);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("ScoreZoneLeft"))
        {
            GameManager.Instance.RightHasScored();
            StartCoroutine(ResetBall());
        }

        if (collision.gameObject.CompareTag("ScoreZoneRight"))
        {
            GameManager.Instance.LeftHasScored();
            StartCoroutine(ResetBall());
        }

        if (collision.gameObject.CompareTag("Laser"))
        {
            SoundEffectManager.Instance.Play(6);
            rb.linearVelocityX += -rb.linearVelocityX * 0.1f + collision.attachedRigidbody.linearVelocityX;
            if (collision.gameObject.transform.position.y < transform.position.y)
            {
                Debug.Log("Laser hit below");
                rb.linearVelocityY += 0.5f;
            }
            else if (collision.gameObject.transform.position.y > transform.position.y)
            {
                Debug.Log("Laser hit above");
                rb.linearVelocityY -= 0.5f;
            }
        }
    }
}
