using System.Threading;
using TMPro;
using UnityEngine;

public class DarkSoundsMinigame : MonoBehaviour, IMinigame
{
    [SerializeField] GameObject[] allRadios;
    [SerializeField] TextMeshPro scoreText;
    [SerializeField] GameObject initPlatform;
    [SerializeField] Transform rightController;
    [SerializeField] Transform leftController;
    [SerializeField] AudioClip correctClip;
    [SerializeField] AudioClip wrongClip;

    int score;
    CancellationTokenSource threadCancellationToken;
    GameObject currentRadio;
    bool answered;
    bool canReplay;
    bool isMinigameActive;
    float answerStartTime;
    float totalReactionTime;
    PlayerController player;
    AudioSource correctSFX;

    private void Start()
    {
        player = FindFirstObjectByType<PlayerController>();
        foreach (GameObject radio in allRadios)
        {
            radio.GetComponentInChildren<Light>().enabled = false;
        }
        correctSFX = initPlatform.GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (!isMinigameActive || currentRadio != null) return;
        if (Vector3.Distance(Camera.main.transform.position, initPlatform.transform.position) > 2f) return;

        _ = PlayGame();
    }

    private async Awaitable PlayGame()
    {
        threadCancellationToken = CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken);
        CancellationToken token = threadCancellationToken.Token;

        try
        {
            score = 0;
            totalReactionTime = 0f;
            scoreText.text = "0 Points";

            for (int round = 0; round < 5; round++)
            {
                foreach (GameObject radio in allRadios)
                {
                    radio.GetComponent<AudioSource>().Stop();
                    radio.GetComponentInChildren<Light>().enabled = false;
                }

                currentRadio = allRadios[Random.Range(0, allRadios.Length)];
                answered = false;
                canReplay = true;
                float soundDuration = 2f - round * 0.25f;

                await PlaySound(soundDuration, token);

                answerStartTime = Time.time;
                while (!answered)
                {
                    if (canReplay && InputManager.Instance.GetInput(InputCommand.PrimaryButtonRight))
                    {
                        canReplay = false;
                        await PlaySound(soundDuration, token);
                    }

                    //Select radio input
                    if (InputManager.Instance.GetInput(InputCommand.GripRight)) TrySelect(rightController);
                    if (InputManager.Instance.GetInput(InputCommand.GripLeft)) TrySelect(leftController);

                    await Awaitable.NextFrameAsync(token);
                }

                await Awaitable.WaitForSecondsAsync(1.5f, token);
            }

            EndGame();
        }
        catch (System.OperationCanceledException)
        {
        }
    }

    private async Awaitable PlaySound(float duration, CancellationToken token)
    {
        //Sound is shorter each round
        currentRadio.GetComponent<AudioSource>().Play();
        await Awaitable.WaitForSecondsAsync(duration, token);
        currentRadio.GetComponent<AudioSource>().Stop();
    }

    private void TrySelect(Transform controller)
    {
        if (!Physics.Raycast(controller.position, controller.forward, out RaycastHit hit, 20f)) return;

        foreach (GameObject radio in allRadios)
        {
            if (hit.transform == radio.transform || hit.transform.IsChildOf(radio.transform))
            {
                if (answered) return;

                answered = true;
                //Reaction time measuring
                float reactionTime = Time.time - answerStartTime;
                totalReactionTime += reactionTime;
                //Colors
                Light correctLight = currentRadio.GetComponentInChildren<Light>();
                correctLight.color = Color.green;
                correctLight.enabled = true;

                if (radio == currentRadio)
                {
                    score++;
                    InputManager.Instance.TriggerVibration(0.6f);
                    correctSFX.PlayOneShot(correctClip);
                }
                else
                {
                    Light wrongLight = radio.GetComponentInChildren<Light>();
                    wrongLight.color = Color.red;
                    wrongLight.enabled = true;
                    InputManager.Instance.TriggerVibration(0.3f);
                    correctSFX.PlayOneShot(wrongClip);
                }

                scoreText.text = score + " Points  " + reactionTime.ToString("0.00") + "s";
                return;
            }
        }
    }

    private void EndGame()
    {
        isMinigameActive = false;
        currentRadio = null;
        player.OnMinigameFinishedSFX();
        scoreText.text = "Game over  " + (totalReactionTime / 5f).ToString("0.00") + "s";

        foreach (GameObject radio in allRadios)
        {
            radio.GetComponent<AudioSource>().Stop();
            radio.GetComponentInChildren<Light>().enabled = false;
        }

        if (score <= 0) return;

        player.GiveTickets(score);
    }

    private void CancelGame()
    {
        if (threadCancellationToken == null) return;
        threadCancellationToken.Cancel();
        threadCancellationToken.Dispose();
        threadCancellationToken = null;
    }

    private void OnDestroy()
    {
        CancelGame();
    }

    #region IMinigame
    public void SetupMinigame()
    {
        CancelGame();
        score = 0;
        totalReactionTime = 0f;
        currentRadio = null;
        answered = false;
        canReplay = false;
        scoreText.text = "0 Points";

        foreach (GameObject radio in allRadios)
        {
            radio.GetComponent<AudioSource>().Stop();
            radio.GetComponentInChildren<Light>().enabled = false;
        }
    }

    public void ResetMinigame()
    {
        SetupMinigame();
        isMinigameActive = true;
        scoreText.text = "Stand on the platform";
    }
    #endregion
}
