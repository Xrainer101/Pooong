using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public Rigidbody2D rb;
    public float moveSpeed = 5f;

    float verticalMovement;

    float laserOffset = 0.75f;
    public GameObject laserPrefab;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocityX, verticalMovement * moveSpeed);
    }

    public void Move(InputAction.CallbackContext context)
    {
        verticalMovement = context.ReadValue<float>();
    }

    public void Special(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if(transform.position.x <= 0)
            {
                laserOffset = 0.75f;
            } else
            {
                laserOffset = -0.75f;
            }

            Instantiate(laserPrefab, new Vector2(transform.position.x + laserOffset, transform.position.y), Quaternion.identity);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Laser"))
        {
            StartCoroutine(Slowdown());
        }
    }

    IEnumerator Slowdown()
    {
        moveSpeed *= 0.5f;

        yield return new WaitForSeconds(0.35f);

        moveSpeed *= 2f;
    }
}
