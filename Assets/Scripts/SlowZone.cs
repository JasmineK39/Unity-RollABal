using UnityEngine;

public class SlowZone : MonoBehaviour
{
    public float slowMultiplier = 0.1f;
    private float originalSpeed;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (AC_SettingController.Instance != null)
            {
                originalSpeed = AC_SettingController.Instance.playerSpeed;
                AC_SettingController.Instance.playerSpeed *= slowMultiplier;
                Debug.Log("Masuk zona lambat! Kecepatan jadi " + AC_SettingController.Instance.playerSpeed);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (AC_SettingController.Instance != null)
            {
                AC_SettingController.Instance.playerSpeed = originalSpeed;
                Debug.Log("Keluar zona lambat. Kecepatan kembali " + AC_SettingController.Instance.playerSpeed);
            }
        }
    }
}
