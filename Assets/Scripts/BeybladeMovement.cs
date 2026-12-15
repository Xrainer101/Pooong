using UnityEngine;

public class BeybladeMovement : MonoBehaviour
{
    public float spinSpeed = 180f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (transform.position.x <= 0)
        {
            spinSpeed = -spinSpeed;
        }
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0f, 0f, spinSpeed * Time.deltaTime);
    }


}
