using UnityEngine;
using TMPro;

public class GameTimer : MonoBehaviour
{
    public float timeLeft = 120f;

    public TMP_Text timerText;
    public TMP_Text messageText;

    private bool isRunning = false;

    void Start()
    {
        timerText.gameObject.SetActive(false);
        messageText.gameObject.SetActive(false);
    }

    void Update()
    {
        if (!isRunning) return;

        timeLeft -= Time.deltaTime;

        int seconds = Mathf.CeilToInt(timeLeft);
        timerText.text = "Escape Safely In: " + seconds + "s";

        if (timeLeft < 30f)
            timerText.color = Color.red;

        if (timeLeft <= 0f)
        {
            isRunning = false;
            GameManager.instance.Lose("Time’s up!");
        }
    }

    public void StartTimer()
    {
        isRunning = true;
        timerText.gameObject.SetActive(true);
    }

    public void StopTimer()
    {
        isRunning = false;
    }

    public void ShowMessage(string msg)
    {
        // 🔥 HIDE TIMER when game ends
        timerText.gameObject.SetActive(false);

        // Show final message
        messageText.gameObject.SetActive(true);
        messageText.text = msg;
    }
}