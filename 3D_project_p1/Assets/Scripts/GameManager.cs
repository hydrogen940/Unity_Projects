using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public AudioSource alarmSound;
    public GameTimer gameTimer;

    bool gameOver = false;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        // 🔥 IMPORTANT FIX (prevents stuck movement)
        Time.timeScale = 1f;

        gameOver = false;

        // stop timer at start
        if (gameTimer != null)
            gameTimer.StopTimer();

        // start after 5 sec
        Invoke(nameof(StartEmergency), 5f);
    }

    void Update()
    {
        // Press R to restart
        if (gameOver && Input.GetKeyDown(KeyCode.R))
        {
            RestartGame();
        }
    }

    void StartEmergency()
    {
        if (alarmSound != null)
            alarmSound.Play();

        if (gameTimer != null)
            gameTimer.StartTimer();
    }

    public void Lose(string reason)
    {
        if (gameOver) return;

        gameOver = true;

        if (gameTimer != null)
        {
            gameTimer.ShowMessage(
                "<align=center><size=70><b>GAME OVER</b></size>\n\n<size=30>Press R to Restart</size>"
            );
            gameTimer.StopTimer();
        }

        Time.timeScale = 0f; // freeze game
    }

    public void Win()
    {
        if (gameOver) return;

        gameOver = true;

        if (gameTimer != null)
        {
            gameTimer.ShowMessage(
                "<align=center><size=70><b>YOU WON</b></size>\n\n<size=30>Press R to Restart</size>"
            );
            gameTimer.StopTimer();
        }

        Time.timeScale = 0f; // freeze game
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }
}