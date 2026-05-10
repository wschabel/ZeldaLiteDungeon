using UnityEngine;

public class PlayerSwordSimple : MonoBehaviour
{
    public GameObject swordHitbox;
    public float attackDuration = 0.2f;
    public float swordDistance = 2.0f;
    public float swordStartDistance = .6f;

    private bool isAttacking = false;
    private Vector2 lastMoveDirection = Vector2.down;

    void Start()
    {
        if (swordHitbox != null)
        {
            swordHitbox.SetActive(false);
        }
    }

    void Update()
    {
        TrackMovementDirection();

        if ((Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.J)) && !isAttacking)
        {
            StartCoroutine(Attack());
        }
    }

    void TrackMovementDirection()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");

        if (x == 0 && y == 0) return;

        // Lock direction to the stronger axis
        if (Mathf.Abs(x) > Mathf.Abs(y))
        {
            if (x > 0)
            {
                lastMoveDirection = Vector2.right;
            }
            else
            {
                lastMoveDirection = Vector2.left;
            }
        }
        else
        {
            if (y > 0)
            {
                lastMoveDirection = Vector2.up;
            }
            else
            {
                lastMoveDirection = Vector2.down;
            }
        }
    }

    private System.Collections.IEnumerator Attack()
    {
        isAttacking = true;

        // Rotate sword based on direction
        if (lastMoveDirection == Vector2.right)
        {
            swordHitbox.transform.localRotation = Quaternion.Euler(0, 0, 0);
        }
        else if (lastMoveDirection == Vector2.left)
        {
            swordHitbox.transform.localRotation = Quaternion.Euler(0, 0, 180);
        }
        else if (lastMoveDirection == Vector2.up)
        {
            swordHitbox.transform.localRotation = Quaternion.Euler(0, 0, 90);
        }
        else if (lastMoveDirection == Vector2.down)
        {
            swordHitbox.transform.localRotation = Quaternion.Euler(0, 0, -90);
        }

        Vector2 startPos = lastMoveDirection * swordStartDistance;
        Vector2 endPos = lastMoveDirection * swordDistance;

        swordHitbox.transform.localPosition = startPos;
        swordHitbox.SetActive(true);

        float timer = 0f;

        while (timer < attackDuration)
        {
            timer += Time.deltaTime;

            float percent = timer / attackDuration;

            swordHitbox.transform.localPosition = Vector2.Lerp(startPos, endPos, percent);

            yield return null;
        }

        swordHitbox.transform.localPosition = endPos;

        swordHitbox.SetActive(false);

        isAttacking = false;
    }
}