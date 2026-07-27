using UnityEngine;

public class FireDamage : MonoBehaviour
{
    public int damage = 25; // besar damage api

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            AC_PlayerController player = other.GetComponent<AC_PlayerController>();
            if (player != null)
            {
                player.TakeDamage(damage);
            }
        }
    }
}
