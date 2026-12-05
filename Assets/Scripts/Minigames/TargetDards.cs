using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class TargetDards : MonoBehaviour
{
    [SerializeField] TextMeshPro scoreText;
    List<GameObject> throwableObjects = new List<GameObject>();
    int score = 0;

    public void AddScore(int points)
    {
        score += points;
        scoreText.text = score + "Points";
    }

    private void ResetThrowables()
    {
        foreach (var throwable in throwableObjects)
        {
            
        }
    }
}
