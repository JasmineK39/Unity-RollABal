using UnityEngine;

public class BounceOnHit : MonoBehaviour
{
    public int damage = 5;
    public float bounceForce = 7f;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Rigidbody prb = collision.gameObject.GetComponent<Rigidbody>();
            if (prb != null)
            {
                // arah dari hazard ke player, lalu tambahkan vertical sedikit
                Vector3 pushDir = (collision.transform.position - transform.position).normalized;
                pushDir.y = 0.5f;
                prb.AddForce(pushDir.normalized * bounceForce, ForceMode.VelocityChange);
            }

            // contoh panggil TakeDamage
            var player = collision.gameObject.GetComponent<AC_PlayerController>();
            if (player != null) player.TakeDamage(damage);
        }
    }
}
