using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PlayerMovement : MonoBehaviour
{
    public Rigidbody2D rb;
    public float moveSpeed = 5f;
    
    public float fireRate = 0.05f;
    public float fireTime;

    float verticalMovement;

    float laserOffset = 2.5f;
    public GameObject laserPrefab;
    public Transform topLaserSpawn;
    public Transform bottomLaserSpawn;

    bool chargingLaser;
    public GameObject hyperBeamPrefab;
    GameObject currentBeam;
    Hyperbeam currentBeamScript;
    [SerializeField] private float chargeTime = 2f;

    public Transform upperBound;
    public Transform lowerBound;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        fireTime = fireRate;
        if (transform.position.x <= 0)
        {
            topLaserSpawn.localPosition = new Vector2(laserOffset, topLaserSpawn.position.y);
            bottomLaserSpawn.localPosition = new Vector2(laserOffset, bottomLaserSpawn.position.y);
        }
        else
        {
            topLaserSpawn.localPosition = new Vector2(-laserOffset, topLaserSpawn.position.y);
            bottomLaserSpawn.localPosition = new Vector2(-laserOffset, bottomLaserSpawn.position.y);
        }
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

        if (chargingLaser)
        {
            currentBeam.transform.position = new Vector2(currentBeam.transform.position.x, transform.position.y);
            chargeTime -= Time.deltaTime;
            if (chargeTime <= 0)
            {
                currentBeam.transform.localScale = new Vector2(0.75f, 0.75f);
            }

        }
    }

    public void Move(InputAction.CallbackContext context)
    {
        verticalMovement = context.ReadValue<float>();
    }

    public void Special(InputAction.CallbackContext context)
    {
        if (context.started && fireTime <= 0)
        {
            fireTime = 0.5f;

            Instantiate(laserPrefab, topLaserSpawn.position, Quaternion.identity);
            Instantiate(laserPrefab, bottomLaserSpawn.position, Quaternion.identity);
            SoundEffectManager.Instance.Play(3);
        }

        if (context.performed)
        {
            if (!chargingLaser)
            {
                chargingLaser = true;
                moveSpeed *= 0.5f;
                currentBeam = Instantiate(hyperBeamPrefab, new Vector2(topLaserSpawn.position.x, transform.position.y), Quaternion.identity);
                currentBeamScript = currentBeam.GetComponent<Hyperbeam>();
                SoundEffectManager.Instance.Play(4);
            }
        }

        if (context.canceled)
        {
            if (chargingLaser)
            {
                if (chargeTime > 0)
                {
                    Debug.Log("Cancel charge");
                    Destroy(currentBeam);
                } else
                {
                    Debug.Log("Firing");
                    currentBeamScript.Fire();
                }
                moveSpeed *= 2f;
            }
            chargingLaser = false;
            chargeTime = 2f;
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
