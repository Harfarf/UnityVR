using UnityEngine;
using TMPro;

public class TargetDards : MonoBehaviour
{
    [SerializeField] TextMeshPro scoreText;
    int score = 0;

    public void AddScore(int points)
    {
        score += points;
        scoreText.text = score + "Points";
    }
}
