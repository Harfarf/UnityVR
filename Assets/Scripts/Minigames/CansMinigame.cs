using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class CansMinigame : MonoBehaviour, IMinigame
{
    [SerializeField] Throwable[] allBalls;
    [SerializeField] GameObject[] allCans;
    [SerializeField] TextMeshPro scoreText;
    private Dictionary<GameObject, Transform> cansPositions;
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
        scoreText.text = "0 Points";
        foreach (GameObject can in allCans)
        {
            cansPositions[can] = can.transform;
        }
    }
    public void ResetMinigame()
    {
        foreach (GameObject can in allCans)
        {
            can.transform.position = cansPositions[can].position;
            can.transform.rotation = cansPositions[can].rotation;
            scoreText.text = "0 Points";
        }
        foreach (Throwable ball in allBalls)
        {
            ball.transform.position = ball.GetInitialTransform().position;
            ball.transform.rotation = ball.GetInitialTransform().rotation;
            ball.ResetCollision();
        }
    }
    #endregion
}
