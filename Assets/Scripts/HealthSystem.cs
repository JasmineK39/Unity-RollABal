using UnityEngine;
using UnityEngine.UI;

public class HealthSystem : MonoBehaviour
{
    public int maxHearts = 3;
    public int currentHearts;

    public Image[] hearts;
    public Sprite heartFull;
    public Sprite heartEmpty;

    private AC_PlayerController playerController;

    void Start()
    {
        currentHearts = maxHearts;
        playerController = GetComponent<AC_PlayerController>();
        UpdateHeartsUI();
    }

    public void TakeDamage(int amount)
    {
        currentHearts -= amount;
        if (currentHearts < 0) currentHearts = 0;

        Debug.Log("💔 Kena damage! Sisa nyawa: " + currentHearts);

        UpdateHeartsUI();

        if (currentHearts > 0)
        {
            // Player masih punya nyawa → respawn di checkpoint
            playerController.Respawn();
        }
        else
        {
            // Nyawa habis → panggil fungsi Game Over
            Debug.Log("☠️ Nyawa habis! Game Over.");
            playerController.Die();
        }
    }

    void UpdateHeartsUI()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            if (i < currentHearts)
                hearts[i].sprite = heartFull;
            else
                hearts[i].sprite = heartEmpty;
        }
    }
}
