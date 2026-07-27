using UnityEngine;
using System.Collections;

public class PowerUp : MonoBehaviour
{
    public float boostAmount = 50f;     // Tambahan speed
    public float duration = 5f;         // Lama efek (detik)

    private void OnTriggerEnter(Collider other)
    {
        // Hanya bereaksi kalau yang menyentuh adalah Player
        if (other.CompareTag("Player"))
        {
            // Ambil komponen PlayerController dari Player
            var controller = other.GetComponent<AC_PlayerController>();

            if (controller != null)
            {
                // Jalankan efek PowerUp
                controller.StartCoroutine(SpeedBoost(controller));
            }

            // Hilangkan PowerUp
            gameObject.SetActive(false);
        }
    }

    private IEnumerator SpeedBoost(AC_PlayerController controller)
    {
        // Simpan speed awal
        float originalSpeed = controller.playerSpeed;

        // Tingkatkan speed
        controller.playerSpeed += boostAmount;

        Debug.Log("PowerUp aktif! Speed meningkat jadi " + controller.playerSpeed);

        // Tunggu beberapa detik
        yield return new WaitForSeconds(duration);

        // Kembalikan kecepatan semula
        controller.playerSpeed = originalSpeed;

        Debug.Log("PowerUp selesai. Speed kembali ke " + controller.playerSpeed);
    }
}

