using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public enum PaddleType {
        Default,
        Laser,
        Beyblade
    };
    public PaddleType type;

    public Rigidbody2D rb;
    public float moveSpeed = 7.5f;
    
    public float fireRate = 0.05f;
    public float fireTime;

    float verticalMovement;

    float laserOffset = 1f;
    float barrelOffset = 0.45f;
    public GameObject laserPrefab;
    public Transform topLaserSpawn;
    public Transform bottomLaserSpawn;
    public Transform topLaserBarrel;
    public Transform bottomLaserBarrel;

    bool chargingLaser;
    public GameObject hyperBeamPrefab;
    GameObject currentBeam;
    Hyperbeam currentBeamScript;
    [SerializeField] private float chargeTime = 2f;

    public GameObject bladePivot;
    private BeybladeMovement pivotScript;
    private int direction;
    private float startingX;
    private bool beyBlading;

    Transform upperBound;
    Transform lowerBound;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startingX = transform.position.x;
        direction = transform.position.x <= 0 ? 1 : -1;
        switch (type) {
            case PaddleType.Laser:
                fireTime = fireRate;
                if (transform.position.x > 0)
                {
                    laserOffset *= -1;
                    barrelOffset *= -1;
                }

                topLaserSpawn.localPosition = new Vector2(laserOffset, topLaserSpawn.position.y);
                topLaserBarrel.localPosition = new Vector2(barrelOffset, topLaserBarrel.position.y);
                bottomLaserSpawn.localPosition = new Vector2(laserOffset, bottomLaserSpawn.position.y);
                bottomLaserBarrel.localPosition = new Vector2(barrelOffset, bottomLaserBarrel.position.y);

                break;

            case PaddleType.Beyblade:
                pivotScript = bladePivot.GetComponent<BeybladeMovement>();
                beyBlading = false;
                break;
        }
    }

    public void SetBounds(Transform upBound, Transform lowBound)
    {
        upperBound = upBound;
        lowerBound = lowBound;
    }

    // Update is called once per frame
    void Update()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocityX, verticalMovement * moveSpeed);

        Vector2 pos = transform.position;
        pos.y = Mathf.Clamp(pos.y, lowerBound.position.y + 0.5f, upperBound.position.y - 0.5f);
        transform.position = pos;

        switch(type)
        {
            case PaddleType.Laser:
                if (fireTime > 0)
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
                break;
            case PaddleType.Beyblade:

                break;
        }
    }

    public void Move(InputAction.CallbackContext context)
    {
        verticalMovement = context.ReadValue<float>();
    }

    public void Special(InputAction.CallbackContext context)
    {
        switch (type) {
            case PaddleType.Laser:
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
                            StartCoroutine(Backblast());
                            currentBeamScript.Fire();
                        }
                        moveSpeed *= 2f;
                    }
                    chargingLaser = false;
                    chargeTime = 2f;
                }
                break;
            case PaddleType.Beyblade:
                if (!beyBlading)
                {
                    StartCoroutine(Beyblade());
                }
                break;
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

    IEnumerator Backblast()
    {
        Debug.Log("Backblast");
        moveSpeed *= 0.5f;
        rb.linearVelocityX = -0.25f * direction;
        yield return new WaitForSeconds(0.25f);
        rb.linearVelocityX = 0f;
        yield return new WaitForSeconds(0.25f);
        rb.linearVelocityX = 0.25f * direction;
        yield return new WaitForSeconds(0.25f);
        rb.linearVelocityX = 0f;
        transform.position = new Vector2(startingX, transform.position.y);
        moveSpeed *= 2f;
    }

    IEnumerator Beyblade()
    {
        beyBlading = true;
        pivotScript.spinSpeed *= 5f;
        moveSpeed *= 0.5f;
        rb.linearVelocityX = -0.5f * direction;
        SoundEffectManager.Instance.Play(8);
        yield return new WaitForSeconds(1f);
        SoundEffectManager.Instance.Play(9);
        rb.linearVelocityX = 20f * direction;
        if (direction == 1)
        {
            yield return new WaitUntil(() => transform.position.x >= -startingX - 1);
            rb.linearVelocityX = 10f * -direction;
            yield return new WaitUntil(() => transform.position.x <= startingX);
        }
        else
        {
            yield return new WaitUntil(() => transform.position.x <= -startingX + 1);
            rb.linearVelocityX = 10f * -direction;
            yield return new WaitUntil(() => transform.position.x >= startingX);
        }
        rb.linearVelocityX = 0f;
        transform.position = new Vector2(startingX, transform.position.y);
        moveSpeed *= 2f;
        pivotScript.spinSpeed /= 5f;
        beyBlading = false;
        
        
        /*
        // The attack
        float targetX = startingX - (startingX * 0.9f * 2);
        float distance = targetX - startingX;
        Vector2 dir = new Vector3(direction, rb.linearVelocityY * Time.fixedDeltaTime);
        rb.linearVelocityX = 15f * -direction;

        float distanceTraveled = 0f;
        while (distanceTraveled < distance)
        {
            Vector2 moveStep = dir * 15f * Time.fixedDeltaTime;
            distanceTraveled += moveStep.magnitude;
        }

        Debug.Log("Retreating");
        // The retreat
        targetX = startingX;
        distance = transform.position.x - startingX;
        dir = new Vector3(-direction, rb.linearVelocityY * Time.fixedDeltaTime);
        rb.linearVelocityX = -10f * -direction;

        distanceTraveled = 0f;
        while (distanceTraveled < distance)
        {
            Vector2 moveStep = dir * 10f * Time.fixedDeltaTime;
            distanceTraveled += moveStep.magnitude;
        }

        // Snap to start
        rb.position = new Vector2(targetX, transform.position.y);

        moveSpeed *= 2f;
        beyBlading = false;
        */
    }
}
