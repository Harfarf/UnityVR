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
        scoreText.text = "0 Points";

        foreach (GameObject can in allCans)
        {
            can.transform.position = cansPositions[can];
            can.transform.rotation = cansRotations[can];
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
