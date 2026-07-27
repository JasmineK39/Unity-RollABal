using UnityEngine;

public class DeathZoneChecker : MonoBehaviour
{
    public float deathY = -1f;  // kalau Y lebih kecil dari ini, dianggap jatuh

    void Update()
    {
        // cari PlayerController di scene
        AC_PlayerController player = FindObjectOfType<AC_PlayerController>();

        // pastikan player masih ada
        if (player != null && player.transform.position.y < deathY)
        {
            // panggil fungsi mati di player
            player.Die();
        }
    }
}
