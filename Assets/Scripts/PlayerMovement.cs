using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PlayerMovement : MonoBehaviour
{
    public Rigidbody2D rb;
    public float moveSpeed = 5f;
    
    public float fireRate = 0.25f;
    public float fireTime;

    float verticalMovement;

    float laserOffset = 0.75f;
    public GameObject laserPrefab;

    public Transform upperBound;
    public Transform lowerBound;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        fireTime = fireRate;
    }

    // Update is called once per frame
    void Update()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocityX, verticalMovement * moveSpeed);

        Vector2 pos = transform.position;
        pos.y = Mathf.Clamp(pos.y, lowerBound.position.y + 0.5f, upperBound.position.y - 0.5f);
        transform.position = pos;


        if(fireTime > 0)
        {
            fireTime -= Time.deltaTime;
        }
    }

    public void Move(InputAction.CallbackContext context)
    {
        verticalMovement = context.ReadValue<float>();
    }

    public void Special(InputAction.CallbackContext context)
    {
        if (context.performed && fireTime <= 0)
        {
            fireTime = 0.5f;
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
