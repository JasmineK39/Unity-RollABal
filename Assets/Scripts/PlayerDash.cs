using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody))]
public class PlayerDash : MonoBehaviour
{
    [Header("Dash Settings")]
    public float dashForce = 12f;
    public float dashDuration = 0.12f;
    public float dashCooldown = 1f;
    public KeyCode dashKey = KeyCode.LeftShift;

    private Rigidbody rb;
    private bool canDash = true;
    private bool isDashing = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Cegah dash saat sedang dash
        if (isDashing) return;

        // Jalankan dash
        if (Input.GetKeyDown(dashKey) && canDash)
            StartCoroutine(DoDash());
    }

    IEnumerator DoDash()
    {
        canDash = false;
        isDashing = true;

        // Ambil arah forward player
        Vector3 dir = transform.forward;
        dir.y = 0; // jaga agar dash tetap di lantai
        if (dir.sqrMagnitude < 0.01f)
            dir = Vector3.forward;

        // Tambahkan gaya dash
        rb.AddForce(dir.normalized * dashForce, ForceMode.VelocityChange);

        // Tunggu durasi dash
        yield return new WaitForSeconds(dashDuration);

        isDashing = false;

        // Tunggu cooldown sebelum boleh dash lagi
        yield return new WaitForSeconds(dashCooldown - dashDuration);
        canDash = true;
    }
}
