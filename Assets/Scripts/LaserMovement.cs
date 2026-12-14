using UnityEngine;

public class LaserMovement : MonoBehaviour
{
    public float laserSpeed = 1f;

    public int laserDirection = 1;

    public Rigidbody2D rb;

    public GameObject laserHitParticles;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (transform.position.x <= 0)
        {
            laserDirection = 1;
        }
        else
        {
            laserDirection = -1;
        }

        rb.linearVelocityX = laserDirection * laserSpeed;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        SoundEffectManager.Instance.Play(7);
        Instantiate(laserHitParticles, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        SoundEffectManager.Instance.Play(7);
        Instantiate(laserHitParticles, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
