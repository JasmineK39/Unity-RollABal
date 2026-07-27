using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public void PlayGame()
    {
        // Ganti "MiniGame" dengan nama scene gameplay kamu
        SceneManager.LoadScene("modif3");
    }

    public void OpenSettings()
    {
        Debug.Log("Settings menu opened (akan diisi nanti)");
    }

    public void QuitGame()
    {
        Debug.Log("Quit Game");
        Application.Quit(); // hanya berfungsi di build, bukan di editor
    }
}

