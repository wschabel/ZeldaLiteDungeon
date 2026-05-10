using UnityEngine;

public class SwordHitboxSimple : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            Destroy(other.gameObject);

            if (GameManagerSimple.Instance != null)
            {
                GameManagerSimple.Instance.Invoke("CheckWinCondition", 0.1f);
            }
        }
    }
}