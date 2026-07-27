using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class TimerController : MonoBehaviour
{
    public float timeRemaining = 60f;   // durasi timer (detik)
    public bool timerIsRunning = true;  // status jalan/tidak
    public TextMeshProUGUI timerText;   // referensi UI

    void Start()
    {
        // Pastikan timer dimulai
        timerIsRunning = true;
        DisplayTime(timeRemaining);
    }

    void Update()
    {
        if (timerIsRunning)
        {
            if (timeRemaining > 0)
            {
                timeRemaining -= Time.deltaTime;
                DisplayTime(timeRemaining);
            }
            else
            {
                timeRemaining = 0;
                timerIsRunning = false;

                // tampilkan Game Over
                timerText.text = "⏰ Time’s Up!";
                Invoke("RestartGame", 3f); // restart otomatis
            }
        }
    }

    void DisplayTime(float timeToDisplay)
    {
        timeToDisplay += 1;
        float minutes = Mathf.FloorToInt(timeToDisplay / 60);
        float seconds = Mathf.FloorToInt(timeToDisplay % 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // ✅ Tambahan untuk PlayerController agar bisa matiin timer
    public void StopTimer()
    {
        timerIsRunning = false;
    }
}

