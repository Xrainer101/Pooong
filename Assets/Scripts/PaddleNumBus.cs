using UnityEngine;

public class PaddleNumBus : MonoBehaviour
{
    public static PaddleNumBus Instance { get; private set; }

    public int paddle1Num;
    public int paddle2Num;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
