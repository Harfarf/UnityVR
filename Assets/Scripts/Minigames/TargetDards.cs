using TMPro;
using UnityEngine;

public class TargetDards : MonoBehaviour, IMinigame
{
    [SerializeField] Throwable[] allBalls;
    [SerializeField] TextMeshPro scoreText;
    int score = 0;
    private bool gameEnded;
    private bool isMinigameActive;
    private PlayerController player;

    void Start()
    {
        SetupMinigame();
        player = FindFirstObjectByType<PlayerController>();
        foreach (Throwable ball in allBalls)
        {
            ball.gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (!isMinigameActive || gameEnded || allBalls.Length == 0) return;

        foreach (Throwable ball in allBalls)
        {
            if (ball == null || !ball.IsThrowFinished) return;
        }

        EndGame();
    }

    private void EndGame()
    {
        gameEnded = true;
        isMinigameActive = false;
        player.OnMinigameFinishedSFX();
        scoreText.text = "Game Over\n" + score + "Points";

        foreach (Throwable ball in allBalls)
        {
            ball.gameObject.SetActive(false);
        }

        if (score <= 0) return;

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

        foreach (Throwable ball in allBalls)
        {
            if (ball != null)
            {
                ball.gameObject.SetActive(true);
                ball.ResetThrow();
            }
        }

        isMinigameActive = true;
    }
    #endregion
}
