using UnityEngine;

public class EnemyPatrolSimple : MonoBehaviour
{
    public float moveSpeed = 2f;
    public Transform pointA;
    public Transform pointB;

    private Rigidbody2D rb;
    private Transform targetPoint;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        targetPoint = pointB;
    }

    void FixedUpdate()
    {
        if (pointA == null || pointB == null)
        {
            rb.velocity = Vector2.zero;
            return;
        }

        Vector2 direction = (targetPoint.position - transform.position).normalized;
        rb.velocity = direction * moveSpeed;

        float distance = Vector2.Distance(transform.position, targetPoint.position);

        if (distance < 0.1f)
        {
            if (targetPoint == pointA)
            {
                targetPoint = pointB;
            }
            else
            {
                targetPoint = pointA;
            }
        }
    }
}