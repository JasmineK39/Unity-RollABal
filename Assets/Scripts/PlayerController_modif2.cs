using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections;
using UnityEngine.UI;

public class PlayerController_Modif2 : MonoBehaviour
{
    private Rigidbody rb;
    private int count;
    private float movementX;
    private float movementY;

    public float speed = 10f;
    public float jumpForce = 7f;
    private bool isGrounded = true; // hanya bisa lompat jika menyentuh tanah

    public TextMeshProUGUI countText;
    public GameObject winTextObject;

    private bool isBoosted = false;
    public int maxHealth = 100;
    private int currentHealth;

    public Slider healthBar; // referensi ke UI Health Bar
    public TimerController TimerController;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        count = 0;

        SetCountText();
        if (winTextObject != null)
            winTextObject.SetActive(false);

        currentHealth = maxHealth;
        healthBar.maxValue = maxHealth;
        healthBar.value = currentHealth;
    }

    void OnMove(InputValue movementValue)
    {
        Vector2 movementVector = movementValue.Get<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    private void Update()
    {
        // --- LOMPATAN ---
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.velocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z); // reset vertikal biar konsisten
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }
    }

    private void FixedUpdate()
    {
        Vector3 movement = new Vector3(movementX, 0.0f, movementY);
        rb.AddForce(movement * speed);
    }

    private void OnTriggerEnter(Collider other)
    {
        // --- PICKUP ITEM ---
        if (other.CompareTag("PickUp"))
        {
            other.gameObject.SetActive(false);
            count++;
            SetCountText();

            
        }

        // --- POWERUP ITEM ---
        else if (other.CompareTag("PowerUp"))
        {
            Debug.Log("PowerUp disentuh oleh player!");
            other.gameObject.SetActive(false);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        // --- DETEKSI TANAH ---
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }

        // --- KENA MUSUH ---
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Destroy(gameObject);

            if (winTextObject != null)
            {
                winTextObject.SetActive(true);
                winTextObject.GetComponent<TextMeshProUGUI>().text = "You Lose!";
            }

            if (TimerController != null)
                TimerController.timerIsRunning = false;
        }
    }

    void SetCountText()
    {
        if (countText != null)
            countText.text = "Count: " + count;

        if (count >= 12)
        {
            if (winTextObject != null)
            {
                winTextObject.SetActive(true);
                winTextObject.GetComponent<TextMeshProUGUI>().text = "You Win!";
            }

            var enemy = GameObject.FindGameObjectWithTag("Enemy");
            if (enemy != null) Destroy(enemy);

            if (TimerController != null)
                TimerController.timerIsRunning = false;
        }
    }

    // --- DIPANGGIL DARI SCRIPT PowerUp ---
    public IEnumerator ActivateSpeedBoost(float boostAmount, float duration)
    {
        if (isBoosted) yield break;

        isBoosted = true;
        float originalSpeed = speed;
        speed += boostAmount;

        Debug.Log($"Speed boost aktif! Speed = {speed}");

        yield return new WaitForSeconds(duration);

        speed = originalSpeed;
        isBoosted = false;

        Debug.Log($"Speed boost selesai. Speed kembali ke {speed}");
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        healthBar.value = currentHealth;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        TimerController timer = FindObjectOfType<TimerController>();
        if (timer != null)
        {
            timer.StopTimer();
            Debug.Log("Timer berhasil dimatikan lewat PlayerController!");
        }
        else
        {
            Debug.LogWarning("TimerController tidak ditemukan!");
        }

        Destroy(gameObject);
        winTextObject.SetActive(true);
        winTextObject.GetComponent<TextMeshProUGUI>().text = "You Lose!";
    }
}
