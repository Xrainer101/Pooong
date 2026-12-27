using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int leftScore = 0;
    public int rightScore = 0;
    public int winScore = 5;

    public GameObject winPanel;

    public TMP_Text leftScoreText;
    public TMP_Text rightScoreText;
    public TMP_Text winText;

    public GameObject pauseMenu;

    private bool paused;

    public GameObject[] paddlePrefabs;
    public Transform upperBound;
    public Transform lowerBound;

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
        winPanel.SetActive(false);
        PlacePaddles();
        Time.timeScale = 1f;
        leftScore = 0;
        rightScore = 0;
        leftScoreText.text = leftScore.ToString();
        rightScoreText.text = rightScore.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void LeftHasScored()
    {
        SoundEffectManager.Instance.Play(2);
        leftScore++;
        leftScoreText.text = leftScore.ToString();
        if(leftScore >= winScore && leftScore > rightScore + 1)
        {
            Win();
        }
    }

    public void RightHasScored()
    {
        SoundEffectManager.Instance.Play(2);
        rightScore++;
        rightScoreText.text = rightScore.ToString();
        if (rightScore >= winScore && rightScore > leftScore + 1)
        {
            Win();
        }
    }

    private void Win()
    {
        if(leftScore > rightScore)
        {
            winText.text = "Left side wins!";
        } else
        {
            winText.text = "Right side wins!";
        }

        winPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Pause(InputAction.CallbackContext context)
    {
        if (context.started && !paused)
        {
            pauseMenu.SetActive(true);
            paused = true;
            Time.timeScale = 0f;
        }
        else if (context.started && paused)
        {
            Resume();
        }
    }

    public void Resume()
    {
        pauseMenu.SetActive(false);
        paused = false;
        Time.timeScale = 1f;
    }

    public void Restart()
    {
        winPanel.SetActive(false);
        Time.timeScale = 1f;
        SceneManager.LoadScene("PongScene");
    }

    public void Quit()
    {
        paused = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene("MenuScene");
    }

    public void PlacePaddles()
    {
        GameObject paddle1 = Instantiate(paddlePrefabs[PaddleNumBus.Instance.paddle1Num], new Vector3(-7.5f, 0, 0), Quaternion.identity);
        paddle1.GetComponent<PlayerMovement>().SetBounds(upperBound, lowerBound);

        GameObject paddle2 = Instantiate(paddlePrefabs[PaddleNumBus.Instance.paddle2Num], new Vector3(7.5f, 0, 0), Quaternion.identity);
        paddle2.GetComponent<PlayerMovement>().SetBounds(upperBound, lowerBound);
        paddle2.GetComponent<PlayerInput>().SwitchCurrentActionMap("Player2Controls");
    }
}
