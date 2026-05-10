using UnityEngine;

public class DoorSimple : MonoBehaviour
{
    public bool isActive = false;

    private SpriteRenderer spriteRenderer;
    private BoxCollider2D boxCollider;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        boxCollider = GetComponent<BoxCollider2D>();

        HideDoor();
    }

    public void ShowDoor()
    {
        isActive = true;

        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = true;
        }

        if (boxCollider != null)
        {
            boxCollider.enabled = true;
        }

        Debug.Log("Door appeared!");
    }

    public void HideDoor()
    {
        isActive = false;

        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = false;
        }

        if (boxCollider != null)
        {
            boxCollider.enabled = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isActive) return;

        if (other.CompareTag("Player"))
        {
            StartCoroutine(PlayerEnterDoor(other.gameObject));
        }
    }

    private System.Collections.IEnumerator PlayerEnterDoor(GameObject player)
    {
        isActive = false;

        // Stop player input
        PlayerMovementTopDownSimple movement = player.GetComponent<PlayerMovementTopDownSimple>();
        if (movement != null)
        {
            movement.enabled = false;
        }

        // Stop physical movement
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.velocity = Vector2.zero;
        }

        // Stop player from triggering/colliding more
        Collider2D playerCollider = player.GetComponent<Collider2D>();
        if (playerCollider != null)
        {
            playerCollider.enabled = false;
        }

        // Move player to the door center
        player.transform.position = transform.position;

        // Wait so it looks like they entered
        yield return new WaitForSeconds(0.3f);

        // Hide all sprites on the player, including child sprites
        SpriteRenderer[] sprites = player.GetComponentsInChildren<SpriteRenderer>();
        foreach (SpriteRenderer sprite in sprites)
        {
            sprite.enabled = false;
        }

        // Completely disable the player after hiding
        player.SetActive(false);

        // Win the game
        if (GameManagerSimple.Instance != null)
        {
            GameManagerSimple.Instance.Win();
        }
    }
}