using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TargetDards : MonoBehaviour, IMinigame
{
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
    }
    #endregion
}
