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
    private PlayerController player;

    void Start()
    {
        SetupMinigame();
        player = FindFirstObjectByType<PlayerController>();
        foreach (Throwable dard in allDards)
        {
            dard.gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (!isMinigameActive || gameEnded || allDards.Length == 0) return;

        foreach (Throwable dard in allDards)
        {
            if (dard == null || !dard.IsThrowFinished) return;
        }

        EndGame();
    }

    private void EndGame()
    {
        gameEnded = true;
        isMinigameActive = false;
        player.OnMinigameFinishedSFX();
        scoreText.text = "Game Over\n" + score + "Points";

        foreach (Throwable dard in allDards)
        {
            dard.gameObject.SetActive(false);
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

        foreach (Throwable dard in allDards)
        {
            dard.gameObject.SetActive(true);
            dard.ResetThrow();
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
