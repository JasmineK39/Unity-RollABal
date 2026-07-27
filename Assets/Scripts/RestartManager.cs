using UnityEngine;
using UnityEngine.SceneManagement;

public class RestartManager : MonoBehaviour
{
    void Update()
    {
        // Tekan tombol R untuk restart
        if (Input.GetKeyDown(KeyCode.R))
        {
            RestartGame();
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f; // pastikan game tidak dalam keadaan pause
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
