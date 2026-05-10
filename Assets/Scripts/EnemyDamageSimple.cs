using UnityEngine;

public class EnemyDamageSimple : MonoBehaviour
{
    public int damageAmount = 1;
    public float damageCooldown = 1f;

    private float nextDamageTime = 0f;

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && Time.time >= nextDamageTime)
        {
            PlayerHealthSimple playerHealth = collision.gameObject.GetComponent<PlayerHealthSimple>();

            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damageAmount);
                nextDamageTime = Time.time + damageCooldown;
            }
        }
    }
}