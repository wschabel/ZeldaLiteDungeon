using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManagerSimple : MonoBehaviour
{
    public static GameManagerSimple Instance;

    public TMP_Text messageText;
    public DoorSimple door;

    [Header("Intro Message")]
    public string introMessage = "Defeat all enemies!";
    public float introDuration = 3f;

    private bool gameOver = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        ShowIntroMessage();
    }

    void Update()
    {
        if (gameOver && Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    void ShowIntroMessage()
    {
        if (messageText != null)
        {
            messageText.text = introMessage;
            Invoke("ClearMessage", introDuration);
        }
    }

    void ClearMessage()
    {
        if (!gameOver && messageText != null)
        {
            messageText.text = "";
        }
    }

    public void Win()
    {
        gameOver = true;

        if (messageText != null)
        {
            messageText.text = "You Win! Press R to Restart";
        }
    }

    public void Lose()
    {
        gameOver = true;

        if (messageText != null)
        {
            messageText.text = "Game Over! Press R to Restart";
        }
    }

    public void CheckWinCondition()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        if (enemies.Length == 0)
        {
            if (door != null)
            {
                door.ShowDoor();

                if (messageText != null && !gameOver)
                {
                    messageText.text = "The exit appeared!";
                }
            }
            else
            {
                Win();
            }
        }
    }
}