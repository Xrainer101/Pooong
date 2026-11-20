using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int leftScore = 0;
    public int rightScore = 0;

    public TMP_Text leftScoreText;
    public TMP_Text rightScoreText;

    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        } else
        {
            Destroy(gameObject);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        leftScore = 0;
        rightScore = 0;
        leftScoreText.text = leftScore.ToString();
        rightScoreText.text = rightScore.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void leftHasScored()
    {
        leftScore++;
        leftScoreText.text = leftScore.ToString();
    }

    public void rightHasScored()
    {
        rightScore++;
        rightScoreText.text = rightScore.ToString();
    }
}
