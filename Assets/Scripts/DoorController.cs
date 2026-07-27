using UnityEngine;

public class DoorController : MonoBehaviour
{
    public bool isOpen = false;
    public Vector3 openPosition;
    public Vector3 closedPosition;
    public float speed = 2f;

    private void Start()
    {
        closedPosition = transform.position;
        openPosition = transform.position + new Vector3(0, 2f, 0); // pintu naik ke atas
    }

    public void OpenDoor()
    {
        isOpen = true;
    }

    void Update()
    {
        if (isOpen)
        {
            transform.position = Vector3.Lerp(transform.position, openPosition, Time.deltaTime * speed);
        }
        else
        {
            transform.position = Vector3.Lerp(transform.position, closedPosition, Time.deltaTime * speed);
        }
    }
}

