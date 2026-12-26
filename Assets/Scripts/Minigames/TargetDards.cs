using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TargetDards : MonoBehaviour, IMinigame
{
    [SerializeField] Throwable[] allBalls;
    [SerializeField] TextMeshPro scoreText;
    int score = 0;


    void Start()
    {
        SetupMinigame();
    }
    public void AddScore(int points)
    {
        score += points;
        scoreText.text = score + "Points";
    }

    #region IMinigame
    public void SetupMinigame()
    {
        score = 0;
        scoreText.text = "0 Points";
    }
    public void ResetMinigame()
    {
        score = 0;
        scoreText.text = "0 Points";

        foreach (Throwable ball in allBalls)
        {
            ball.transform.position = ball.GetInitialTransform().position;
            ball.transform.rotation = ball.GetInitialTransform().rotation;
            ball.ResetCollision();
        }
    }
    #endregion
}
