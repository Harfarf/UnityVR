using TMPro;
using UnityEngine;

public class DarkSoundsMinigame : MonoBehaviour, IMinigame
{
    [SerializeField] GameObject[] allRadios;
    [SerializeField] TextMeshPro scoreText;
    [SerializeField] GameObject initPlatform;
    [SerializeField] Transform rightController;
    [SerializeField] Transform leftController;

    int score;
    int round;
    int runId;
    GameObject currentRadio;
    bool waitingAnswer;
    bool answered;
    bool canReplay;
    bool isMinigameActive;
    float answerStartTime;
    float totalReactionTime;

    private void Start()
    {
        foreach (GameObject radio in allRadios)
        {
            radio.GetComponentInChildren<Light>().enabled = false;
        }
    }

    private void Update()
    {
        if (!isMinigameActive || currentRadio != null) return;
        if (Vector3.Distance(Camera.main.transform.position, initPlatform.transform.position) > 2f) return;

        PlayGame(runId);
    }

    private async Awaitable PlayGame(int id)
    {
        score = 0;
        totalReactionTime = 0f;
        scoreText.text = "0 Points";

        for (round = 0; round < 5; round++)
        {
            foreach (GameObject radio in allRadios)
            {
                radio.GetComponent<AudioSource>().Stop();
                radio.GetComponentInChildren<Light>().enabled = false;
            }

            currentRadio = allRadios[Random.Range(0, allRadios.Length)];
            answered = false;
            canReplay = true;
            waitingAnswer = false;
            float soundDuration = 2f - round * 0.25f;

            await PlaySound(id, soundDuration);
            if (id != runId) return;

            waitingAnswer = true;
            answerStartTime = Time.time;
            while (!answered)
            {
                if (canReplay && InputManager.Instance.GetInput(InputCommand.PrimaryButtonRight))
                {
                    canReplay = false;
                    await PlaySound(id, soundDuration);
                    if (id != runId) return;
                }

                if (InputManager.Instance.GetInput(InputCommand.GripRight)) TrySelect(rightController);
                if (InputManager.Instance.GetInput(InputCommand.GripLeft)) TrySelect(leftController);

                await Awaitable.NextFrameAsync();
                if (id != runId) return;
            }

            waitingAnswer = false;
            await Awaitable.WaitForSecondsAsync(1.5f);
            if (id != runId) return;
        }

        EndGame();
    }

    private async Awaitable PlaySound(int id, float duration)
    {
        currentRadio.GetComponent<AudioSource>().Play();
        await Awaitable.WaitForSecondsAsync(duration);
        if (id != runId) return;
        currentRadio.GetComponent<AudioSource>().Stop();
    }

    private void TrySelect(Transform controller)
    {
        if (!Physics.Raycast(controller.position, controller.forward, out RaycastHit hit, 20f)) return;

        foreach (GameObject radio in allRadios)
        {
            if (hit.transform == radio.transform || hit.transform.IsChildOf(radio.transform))
            {
                SelectRadio(radio);
                return;
            }
        }
    }

    private void SelectRadio(GameObject radio)
    {
        if (!waitingAnswer || answered) return;

        answered = true;
        float reactionTime = Time.time - answerStartTime;
        totalReactionTime += reactionTime;
        Light correctLight = currentRadio.GetComponentInChildren<Light>();
        correctLight.color = Color.green;
        correctLight.enabled = true;

        if (radio == currentRadio)
        {
            score++;
            InputManager.Instance.TriggerVibration(0.6f);
            initPlatform.GetComponent<AudioSource>().Play();
        }
        else
        {
            Light wrongLight = radio.GetComponentInChildren<Light>();
            wrongLight.color = Color.red;
            wrongLight.enabled = true;
            InputManager.Instance.TriggerVibration(0.3f);
        }

        scoreText.text = score + " Points  " + reactionTime.ToString("0.00") + "s";
    }

    private void EndGame()
    {
        isMinigameActive = false;
        currentRadio = null;
        scoreText.text = "Game over  " + (totalReactionTime / 5f).ToString("0.00") + "s";

        foreach (GameObject radio in allRadios)
        {
            radio.GetComponent<AudioSource>().Stop();
            radio.GetComponentInChildren<Light>().enabled = false;
        }

        if (score <= 0) return;

        PlayerController player = FindFirstObjectByType<PlayerController>();
        if (player == null) return;
        player.GiveTickets(score);
    }

    #region IMinigame
    public void SetupMinigame()
    {
        score = 0;
        round = 0;
        totalReactionTime = 0f;
        currentRadio = null;
        waitingAnswer = false;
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
        runId++;
        SetupMinigame();
        isMinigameActive = true;
        scoreText.text = "Stand on the platform";
    }
    #endregion
}
