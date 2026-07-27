using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    public Material activatedMat;
    private bool isActive = false;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isActive)
        {
            GetComponent<Renderer>().material = activatedMat;
            isActive = true;
        }
    }
}
