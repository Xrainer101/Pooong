using UnityEngine;

public class Hyperbeam : MonoBehaviour
{
    bool firing = false;
    private int laserDirection;

    [SerializeField] private SpriteRenderer sprite;
    [SerializeField] private Transform tf;
    [SerializeField] private Rigidbody2D rb;

    [SerializeField] private float beamLifeTime = 0.5f;
    
    private float rainbowCycle = 1f;
    private float hue = 0f;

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
    }

    // Update is called once per frame
    void Update()
    {
        hue += Time.deltaTime / rainbowCycle;
        hue = hue % 1f;

        Color color = Color.HSVToRGB(hue, 1f, 1f);
        sprite.color = color;
        
        if (firing)
        {
            beamLifeTime -= Time.deltaTime;
            tf.localScale = new Vector2(tf.localScale.x + (50f * Time.deltaTime), tf.localScale.y + (5f * Time.deltaTime));
        }
        if(beamLifeTime <= 0)
        {
            Destroy(gameObject);
        }
    }

    public void Fire()
    {
        SoundEffectManager.Instance.Play(5);
        firing = true;
        rb.linearVelocityX = laserDirection * 25f;
    }
}
