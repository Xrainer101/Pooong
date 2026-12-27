using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenuController : MonoBehaviour
{
    public void OnStartClick()
    {
        PaddleNumBus.Instance.paddle1Num = PaddleManager.Instance.paddleNum1;
        PaddleNumBus.Instance.paddle2Num = PaddleManager.Instance.paddleNum2;
        SceneManager.LoadScene("PongScene");
    }

    public void OnExitClick()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
        Application.Quit();
    }
}
