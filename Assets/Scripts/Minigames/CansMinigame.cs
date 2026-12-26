using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class CansMinigame : MonoBehaviour, IMinigame
{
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
    }
    #endregion
}
