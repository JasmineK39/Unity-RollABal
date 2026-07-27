using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections;
using UnityEngine.UI;
using System;

public class AC_PlayerController : MonoBehaviour
{
    private Rigidbody rb;
    private int count;
    private float movementX;
    private float movementY;

    public GameObject Setting;

    public float playerSpeed; // ✅ ubah jadi public biar bisa diakses dari luar

    public float jumpForce = 7f;
    private int jumpCount = 0;
    public int maxJumps = 2;

    public TextMeshProUGUI countText;
    public GameObject winTextObject;

    private bool isGrounded;
    private bool isBoosted = false;
    public int maxHealth = 100;
    private int currentHealth;

    public Slider healthBar;
    public TimerController TimerController;
    public GameObject pickupEffect;
    public Transform spawnPoint;
    private bool isDead = false;

    private GameObject currentSkin;

    private Vector3 lastCheckpointPosition;

    // ❌ HAPUS baris ini:
    // public string speed { get; internal set; }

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

        if (SkinManager.Instance != null)
        {
            GameObject skinPrefab = SkinManager.Instance.GetSelectedSkin();
            if (skinPrefab != null)
            {
                ApplySkin(skinPrefab);
            }
            else
            {
                Debug.LogError("⚠️ Skin prefab belum diset di SkinManager!");
            }
        }
        else
        {
            Debug.LogError("⚠️ SkinManager.Instance masih null! Pastikan SkinManager ada di scene.");
        }

        lastCheckpointPosition = transform.position;
        rb = GetComponent<Rigidbody>();
    }

    private void ApplySkin(GameObject skinPrefab)
    {
        throw new NotImplementedException();
    }

    void OnMove(InputValue movementValue)
    {
        Vector2 movementVector = movementValue.Get<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    private void Update()
    {
        if (Input.GetButtonDown("Jump") && jumpCount < maxJumps)
        {
            rb.velocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            jumpCount++;

            AudioManager.Instance.PlayJump();
        }
    }

    private void FixedUpdate()
    {
        Vector3 movement = new Vector3(movementX, 0.0f, movementY);

        // ✅ Ambil kecepatan dari AC_SettingController
        playerSpeed = Setting.GetComponent<AC_SettingController>().playerSpeed;

        rb.AddForce(movement * playerSpeed);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("PickUp"))
        {
            other.gameObject.SetActive(false);
            count++;
            SetCountText();

            AudioManager.Instance.PlayPickup();

            if (pickupEffect != null)
                Instantiate(pickupEffect, other.transform.position, Quaternion.identity);
        }
        else if (other.CompareTag("PowerUp"))
        {
            Debug.Log("PowerUp disentuh oleh player!");
            other.gameObject.SetActive(false);
            AudioManager.Instance.PlayPowerUp();
        }

        if (other.CompareTag("Checkpoint"))
        {
            lastCheckpointPosition = other.transform.position;
            Debug.Log("Checkpoint tersimpan di: " + lastCheckpointPosition);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            jumpCount = 0;
        }

        if (collision.gameObject.CompareTag("Enemy"))
        {
            AudioManager.Instance.PlayHit();

            HealthSystem health = GetComponent<HealthSystem>();
            if (health != null)
            {
                health.TakeDamage(1);
            }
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
                AudioManager.Instance.PlayWin();
            }

            var enemy = GameObject.FindGameObjectWithTag("Enemy");
            if (enemy != null) Destroy(enemy);

            if (TimerController != null)
                TimerController.timerIsRunning = false;
        }
    }

    public IEnumerator ActivateSpeedBoost(float boostAmount, float duration)
    {
        if (isBoosted) yield break;

        isBoosted = true;
        float originalSpeed = playerSpeed;
        playerSpeed += boostAmount;

        Debug.Log($"Speed boost aktif! Speed = {playerSpeed}");

        yield return new WaitForSeconds(duration);

        playerSpeed = originalSpeed;
        isBoosted = false;

        Debug.Log($"Speed boost selesai. Speed kembali ke {playerSpeed}");
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        healthBar.value = currentHealth;

        AudioManager.Instance.PlayHit();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Die()
    {
        if (isDead) return;
        isDead = true;

        this.enabled = false;
        if (rb != null)
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        TimerController timer = FindObjectOfType<TimerController>();
        if (timer != null)
        {
            timer.StopTimer();
            Debug.Log("Timer dimatikan lewat PlayerController!");
        }

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayLose();

        if (BacksoundManager.Instance != null)
            BacksoundManager.Instance.StopMusic();

        if (winTextObject != null)
        {
            winTextObject.SetActive(true);
            winTextObject.GetComponent<TextMeshProUGUI>().text = "You Lose!";
        }

        StartCoroutine(DelayedDestroy());
    }

    private IEnumerator DelayedDestroy()
    {
        yield return new WaitForSeconds(3f);
        Destroy(gameObject);
    }

    public void ApplySkin()
    {
        if (SkinManager.Instance == null)
        {
            Debug.LogError("❌ SkinManager belum aktif!");
            return;
        }

        GameObject skinPrefab = SkinManager.Instance.GetSelectedSkin();
        if (skinPrefab == null)
        {
            Debug.LogWarning("⚠️ Skin belum diatur di SkinManager!");
            return;
        }

        if (currentSkin != null)
        {
            Destroy(currentSkin);
        }

        currentSkin = Instantiate(skinPrefab, transform);
        currentSkin.transform.localPosition = Vector3.zero;
    }

    public void Respawn()
    {
        transform.position = lastCheckpointPosition;

        if (rb != null)
            rb.velocity = Vector3.zero;
    }
}
