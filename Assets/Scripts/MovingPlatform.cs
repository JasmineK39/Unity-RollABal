using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public float speed = 3f;
    private Transform target;

    void Start()
    {
        if (pointA == null || pointB == null)
        {
            Debug.LogError("Assign pointA and pointB.");
            enabled = false;
            return;
        }
        target = pointB;
        transform.position = pointA.position;
    }

    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, target.position, speed * Time.deltaTime);
        if (Vector3.Distance(transform.position, target.position) < 0.01f)
            target = target == pointA ? pointB : pointA;
    }
}
