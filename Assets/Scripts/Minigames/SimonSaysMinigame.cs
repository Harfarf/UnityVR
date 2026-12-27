using System.Collections;
using TMPro;
using UnityEngine;

public class SimonSaysMinigame : MonoBehaviour, IMinigame
{
    [SerializeField] private GameObject[] colorLights;
    [SerializeField] private GameObject[] pushButtons;
    [SerializeField] private TextMeshPro scoreText;
    [SerializeField] private TextMeshPro gameStateText;

    private int score = 0;
    private int[] combination = new int[20];
    private int sequenceLength;
    private int expectedIndex;
    private bool canPress;
    private bool lost;

    void Start()
    {
        SetupMinigame();
    }

    public void SimonButtonPushed(int buttonID)
    {
        pushButtons[buttonID - 1].GetComponent<Throwable>().ResetCollision();
        if (!canPress) return;

        if (buttonID != combination[expectedIndex])
        {
            canPress = false;
            lost = true;
            gameStateText.text = "Game over!";
            return;
        }

        expectedIndex++;
        if (expectedIndex < sequenceLength) return;

        canPress = false;
        score++;
        scoreText.text = score + " Points";
    }

    private IEnumerator StartMinigameLoop()
    {
        canPress = false;
        lost = false;

        for (int i = 0; i < combination.Length; i++)
        {
            combination[i] = Random.Range(1, 5);
        }

        for (int i = 3; i > 0; i--)
        {
            gameStateText.text = i + "...";
            yield return new WaitForSeconds(1f);
        }

        gameStateText.text = "Game ongoing!";
        yield return new WaitForSeconds(1f);

        for (sequenceLength = 1; sequenceLength <= combination.Length; sequenceLength++)
        {
            for (int i = 0; i < sequenceLength; i++)
            {
                colorLights[combination[i] - 1].SetActive(true);
                yield return new WaitForSeconds(0.6f);
                colorLights[combination[i] - 1].SetActive(false);
                yield return new WaitForSeconds(0.25f);
            }

            expectedIndex = 0;
            canPress = true;
            while (canPress) yield return null;

            if (lost) yield break;
            yield return new WaitForSeconds(0.4f);
        }

        gameStateText.text = "Game over!";
    }

    #region IMinigame
    public void SetupMinigame()
    {
        score = 0;
        scoreText.text = "0 Points";
        canPress = false;
        lost = false;
        gameStateText.text = "...";

        foreach (GameObject colorLight in colorLights)
        {
            colorLight.SetActive(false);
        }
    }

    public void ResetMinigame()
    {
        StopAllCoroutines();
        SetupMinigame();
        StartCoroutine(StartMinigameLoop());
    }
    #endregion
}
