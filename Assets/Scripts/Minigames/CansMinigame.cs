using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CansMinigame : MonoBehaviour, IMinigame
{
    [SerializeField] Throwable[] allBalls;
    [SerializeField] GameObject[] allCans;
    [SerializeField] TextMeshPro scoreText;
    private Dictionary<GameObject, Vector3> cansPositions;
    private Dictionary<GameObject, Quaternion> cansRotations;
    int score = 0;
    private bool gameEnded;
    private bool isMinigameActive;
    private PlayerController player;

    private void Start()
    {
        SetupMinigame();
        player = FindFirstObjectByType<PlayerController>();
        foreach (GameObject can in allCans)
        {
            can.GetComponent<Rigidbody>().Sleep();
        }

        foreach (Throwable ball in allBalls)
        {
            ball.gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (!isMinigameActive || gameEnded) return;

        foreach (Throwable ball in allBalls)
        {
            if (!ball.IsThrowFinished) return;
        }

        EndGame();
    }

    private void EndGame()
    {
        gameEnded = true;
        isMinigameActive = false;
        player.OnMinigameFinishedSFX();
        int tickets = score;
        if (score >= allCans.Length) tickets += 3;
        scoreText.text = "Game Over\n" + score + "Points\n"+ tickets + "Tickets";

        foreach (Throwable ball in allBalls)
        {
            ball.gameObject.SetActive(false);
        }

        if (tickets <= 0) return;

        player.GiveTickets(tickets);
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
        cansPositions = new Dictionary<GameObject, Vector3>();
        cansRotations = new Dictionary<GameObject, Quaternion>();
        foreach (GameObject can in allCans)
        {
            cansPositions[can] = can.transform.position;
            cansRotations[can] = can.transform.rotation;
        }
    }

    public void ResetMinigame()
    {
        score = 0;
        gameEnded = false;
        scoreText.text = "0 Points";

        foreach (GameObject can in allCans)
        {
            can.transform.position = cansPositions[can];
            can.transform.rotation = cansRotations[can];
            Rigidbody rb = can.GetComponent<Rigidbody>();
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.Sleep();
            can.GetComponent<Throwable>().ResetThrow();
        }

        foreach (Throwable ball in allBalls)
        {
            ball.gameObject.SetActive(true);
            ball.ResetThrow();
        }

        isMinigameActive = true;
    }
    #endregion
}
