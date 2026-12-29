using TMPro;
using UnityEngine;

public class BalloonsMinigame : MonoBehaviour, IMinigame
{
    [SerializeField] Throwable[] allDards;
    [SerializeField] Throwable[] allBalloons;
    [SerializeField] TextMeshPro scoreText;
    int score = 0;
    private bool gameEnded;
    private bool isMinigameActive;

    void Start()
    {
        SetupMinigame();
        foreach (Throwable ball in allDards)
        {
            ball.gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (!isMinigameActive || gameEnded || allDards.Length == 0) return;

        foreach (Throwable ball in allDards)
        {
            if (ball == null || !ball.IsThrowFinished) return;
        }

        EndGame();
    }

    private void EndGame()
    {
        gameEnded = true;
        isMinigameActive = false;
        scoreText.text = "Game Over\n" + score + "Points";

        foreach (Throwable ball in allDards)
        {
            ball.gameObject.SetActive(false);
        }

        if (score <= 0) return;

        PlayerController player = FindFirstObjectByType<PlayerController>();
        if (player == null) return;
        player.GiveTickets(score);
    }

    public void AddScore(int points)
    {
        if (!isMinigameActive || gameEnded) return;
        score += points;
        scoreText.text = score + "Points";
    }

    #region IMinigame
    public void SetupMinigame()
    {
        score = 0;
        gameEnded = false;
        scoreText.text = "";
    }
    public void ResetMinigame()
    {
        SetupMinigame();
        scoreText.text = "0 Points";

        foreach (Throwable ball in allDards)
        {
            if (ball != null)
            {
                ball.gameObject.SetActive(true);
                ball.ResetThrow();
            }
        }
        foreach (Throwable balloon in allBalloons)
        {
            if (balloon == null) continue;
            balloon.gameObject.SetActive(true);
            balloon.ResetThrow();
        }

        isMinigameActive = true;
    }
    #endregion
}
