using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public TextMeshProUGUI resultText;
    public string winMessage = "You Won";
    public string loseMessage = "You Lose";

    private bool isGameOver = false;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void Start()
    {
        if (resultText == null)
        {
            Debug.LogError("GameManager: result text is not assigned");
            return;
        }

        resultText.gameObject.SetActive(false);
    }

    public void PlayerWon()
    {
        EndGame(winMessage);
    }

    public void PlayerLost()
    {
        EndGame(loseMessage);
    }

    public bool IsGameOver()
    {
        return isGameOver;
    }

    void EndGame(string message)
    {
        if (isGameOver) return;

        isGameOver = true;
        Debug.Log(message);

        if (resultText != null)
        {
            resultText.text = message;
            resultText.gameObject.SetActive(true);
        }
    }
}
