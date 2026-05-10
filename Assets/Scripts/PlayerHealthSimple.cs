using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class PlayerHealthSimple : MonoBehaviour
{
    public int maxHealth = 3;
    public int currentHealth;

    public TMP_Text healthText;
    public TMP_Text messageText;

    private bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthUI();

        if (messageText != null)
        {
            messageText.text = "";
        }
    }

    void Update()
    {
        if (isDead && Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        UpdateHealthUI();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        isDead = true;
        currentHealth = 0;
        UpdateHealthUI();

        if (GameManagerSimple.Instance != null)
        {
            GameManagerSimple.Instance.Lose();
        }
        else if (messageText != null)
        {
            messageText.text = "Game Over! Press R to Restart";
        }

        GetComponent<PlayerMovementTopDownSimple>().enabled = false;
    }

    void UpdateHealthUI()
    {
        if (healthText != null)
        {
            healthText.text = "HP: " + currentHealth;
        }
    }
}