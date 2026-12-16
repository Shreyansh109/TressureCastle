using UnityEngine;

public class UiManager : MonoBehaviour
{
    [Header("Death Canvas")]
    [SerializeField] GameObject PauseCanvas;
    [SerializeField] GameObject ControlCanvas;
    [SerializeField] GameObject HealthCanvas;
    [SerializeField] GameObject CoinCanvas;
    [SerializeField] GameObject PauseMenuPanel;
    [SerializeField] GameObject PauseButton;


    public void DeathGame()
    {
        PauseCanvas.SetActive(false);
        ControlCanvas.SetActive(false);
        HealthCanvas.SetActive(false);
        CoinCanvas.SetActive(false);
        Time.timeScale = 0f;
    }

    public void Resume()
    {
        PauseCanvas.SetActive(true);
        ControlCanvas.SetActive(true);
        HealthCanvas.SetActive(true);
        CoinCanvas.SetActive(true);
        PauseButton.SetActive(true);
        for(int i = 0; i < 5; i++)
        {
            Time.timeScale = 1f;
        }
        PauseMenuPanel.SetActive(false);
    }

    public void StartButton()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex+1);
    }
    public void Quit()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }

    public void Restart()
    {
        for(int i = 0; i < 5; i++)
        {
            Time.timeScale = 1f;
        }
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }

    public void Pause()
    {
        PauseButton.SetActive(false);
        ControlCanvas.SetActive(false);
        HealthCanvas.SetActive(false);
        CoinCanvas.SetActive(false);
        Time.timeScale = 0f;
        PauseMenuPanel.SetActive(true);
    }

    public void ToggleMute()
    {
        GameAudioSettings.SetMuted(!GameAudioSettings.IsMuted);
    }

}
