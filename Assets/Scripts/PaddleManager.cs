using TMPro;
using UnityEngine;

public class PaddleManager : MonoBehaviour
{
    public static PaddleManager Instance { get; private set; }

    public GameObject[] player1Paddles;
    public int paddleNum1 = 0;
    public TMP_Text paddle1Text;

    public GameObject[] player2Paddles;
    public int paddleNum2 = 0;
    public TMP_Text paddle2Text;

    public string[] paddleNames;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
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

    public void ChangeCharacter(int changeNum)
    {
        if (changeNum == 1 || changeNum == 3)
        {
            changeNum -= 2;

            player1Paddles[paddleNum1].SetActive(false);

            paddleNum1 += changeNum;

            paddleNum1 = ArrayWrap(paddleNum1, player1Paddles.Length);

            paddle1Text.text = paddleNames[paddleNum1];
            player1Paddles[paddleNum1].SetActive(true);
        }
        else if (changeNum == 2 || changeNum == 4)
        {
            changeNum -= 3;

            player2Paddles[paddleNum2].SetActive(false);

            paddleNum2 += changeNum;

            paddleNum2 = ArrayWrap(paddleNum2, player2Paddles.Length);

            paddle2Text.text = paddleNames[paddleNum2];
            player2Paddles[paddleNum2].SetActive(true);
        }
    }

    int ArrayWrap(int index, int length)
    {
        return ((index % length) + length) % length;
    }
}
