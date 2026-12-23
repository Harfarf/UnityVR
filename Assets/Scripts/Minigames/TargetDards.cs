using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TargetDards : MonoBehaviour, IMinigame
{
    [SerializeField] TextMeshPro scoreText;
    int score = 0;

    public void AddScore(int points)
    {
        score += points;
        scoreText.text = score + "Points";
    }

    #region
    public void SetupMinigame()
    {

    }
    public void ResetMinigame()
    {
        score = 0;
        scoreText.text = "0 Points";
    }
    #endregion
}
