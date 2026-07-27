using UnityEngine;

public class AccessOtherObject : MonoBehaviour
{
    public DoorController door; // referensi ke pintu

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Tombol disentuh Player — pintu terbuka!");
            door.OpenDoor();
        }
    }
}

