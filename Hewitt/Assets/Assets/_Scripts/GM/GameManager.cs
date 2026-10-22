using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("GM Settings")]
    public static GameManager Instance;
    public GameObject loseScreen;
    
    private void Awake()
    {
        Instance = this;
    }

    public void GameOver()
    {
        loseScreen.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Time.timeScale = 0f;
    }

    public void Restart()
    {
        Time.timeScale =1f;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
#if Unity_EDITOR
        unityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
