using UnityEngine;

public class CameraManualMovement : MonoBehaviour
{
    public float moveSpeed = 10f;    // Kecepatan gerak kamera
    public float mouseSensitivity = 100f; // Sensitivitas rotasi mouse

    float rotationX = 0f;
    float rotationY = 0f;


    void Update()
    {
        
        // Gerak kamera dengan tombol WASD / panah
        float moveX = Input.GetAxis("Horizontal") * moveSpeed * Time.deltaTime;
        float moveZ = Input.GetAxis("Vertical") * moveSpeed * Time.deltaTime;
        transform.Translate(new Vector3(moveX, 0, moveZ));

        // Rotasi kamera dengan mouse (klik kanan untuk aktif)
        if (Input.GetMouseButton(1))
        {
            rotationX += Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
            rotationY -= Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;
            rotationY = Mathf.Clamp(rotationY, -80f, 80f); // Batas rotasi vertikal

            transform.rotation = Quaternion.Euler(rotationY, rotationX, 0f);
        }
    }


}
