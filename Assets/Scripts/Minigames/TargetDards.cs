using TMPro;
using UnityEngine;

public class TargetDards : MonoBehaviour, IMinigame
{
    [SerializeField] Throwable[] allBalls;
    [SerializeField] TextMeshPro scoreText;
    int score = 0;
    private bool gameEnded;

    void Start()
    {
        SetupMinigame();
    }

    private void Update()
    {
        if (gameEnded || allBalls.Length == 0) return;

        foreach (Throwable ball in allBalls)
        {
            if (ball == null || !ball.IsThrowFinished) return;
        }

        EndGame();
    }

    private void EndGame()
    {
        gameEnded = true;
        if (score <= 0) return;

        PlayerController player = FindFirstObjectByType<PlayerController>();
        if (player == null) return;
        player.GiveTickets(score);
    }

    public void AddScore(int points)
    {
        if (gameEnded) return;
        score += points;
        scoreText.text = score + "Points";
    }

    #region IMinigame
    public void SetupMinigame()
    {
        score = 0;
        gameEnded = false;
        scoreText.text = "0 Points";
    }
    public void ResetMinigame()
    {
        SetupMinigame();

        foreach (Throwable ball in allBalls)
        {
            if (ball != null) ball.ResetThrow();
        }
    }
    #endregion
}
