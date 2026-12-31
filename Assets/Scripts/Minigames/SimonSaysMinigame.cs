using System.Collections.Generic;
using System.Threading;
using TMPro;
using UnityEngine;

public class SimonSaysMinigame : MonoBehaviour, IMinigame
{
    private enum GameState { Waiting, Showing, Repeating, End }

    [SerializeField] private SimonLight[] lights;
    [SerializeField] private TextMeshPro scoreText;
    [SerializeField] private TextMeshPro gameStateText;
    [SerializeField] private bool twoHandsMode = false;
    [SerializeField] private AudioSource errorSFX;

    private readonly List<int> sequence = new List<int>();
    private GameState state = GameState.Waiting;
    private int index;
    private int score;
    private bool triggerHeld;
    private bool gripHeld;
    private float triggerReleasedAt;
    private float gripReleasedAt;
    private CancellationTokenSource threadCancellationToken;
    private bool isMinigameActive = false;
    private PlayerController player;

    private void Start()
    {
        player = FindFirstObjectByType<PlayerController>();
    }

    private void Update()
    {
        if (!isMinigameActive) return;

        if ((state == GameState.Waiting || state == GameState.End) && InputManager.Instance.GetInput(InputCommand.JoystickClickRight))
        {
            StartGame();
            return;
        }


        //---- Analogic inputs (Trigger & Grip)
        float leftTrigger = InputManager.Instance.GetFloat(InputCommand.TriggerLeft);
        float rightTrigger = InputManager.Instance.GetFloat(InputCommand.TriggerRight);
        float triggerValue = Mathf.Max(leftTrigger, rightTrigger);
        bool triggerPressedNow = false;
        if (triggerValue > 0.8f)
        {
            triggerPressedNow = !triggerHeld;
            triggerHeld = true;
            triggerReleasedAt = 0f;
        }
        else if (triggerHeld && triggerValue < 0.2f)
        {
            if (triggerReleasedAt == 0f) triggerReleasedAt = Time.time;
            if (Time.time - triggerReleasedAt >= 0.25f) triggerHeld = false;
        }
        else
        {
            triggerReleasedAt = 0f;
        }

        float gripValue = twoHandsMode
            ? InputManager.Instance.GetFloat(InputCommand.GripRight)
            : Mathf.Max(InputManager.Instance.GetFloat(InputCommand.GripLeft), InputManager.Instance.GetFloat(InputCommand.GripRight));
        bool gripPressedNow = false;
        if (gripValue > 0.8f)
        {
            gripPressedNow = !gripHeld;
            gripHeld = true;
            gripReleasedAt = 0f;
        }
        else if (gripHeld && gripValue < 0.2f)
        {
            if (gripReleasedAt == 0f) gripReleasedAt = Time.time;
            if (Time.time - gripReleasedAt >= 0.25f) gripHeld = false;
        }
        else
        {
            gripReleasedAt = 0f;
        }

        if (state != GameState.Repeating) return;

        //---- Inputs (when state is not Repeating)
        if (InputManager.Instance.GetInput(InputCommand.PrimaryButtonRight))
        {
            Press(1, InputCommand.PrimaryButtonRight);
        }
        if (InputManager.Instance.GetInput(InputCommand.SecondaryButtonRight))
        {
            Press(2, InputCommand.SecondaryButtonRight);
        }
        if (InputManager.Instance.GetInput(InputCommand.PrimaryButtonLeft))
        {
            Press(3, InputCommand.PrimaryButtonLeft);
        }
        if (InputManager.Instance.GetInput(InputCommand.SecondaryButtonLeft))
        {
            Press(4, InputCommand.SecondaryButtonLeft);
        }
        if (triggerPressedNow)
        {
            Press(5, rightTrigger >= leftTrigger ? InputCommand.TriggerRight : InputCommand.TriggerLeft);
        }
        if (gripPressedNow)
        {
            Press(6, InputCommand.GripRight);
        }
    }

    private void StartGame()
    {
        CancelGame();
        threadCancellationToken = CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken);
        state = GameState.Showing;
        sequence.Clear();
        index = 0;
        triggerHeld = false;
        gripHeld = false;
        triggerReleasedAt = 0f;
        gripReleasedAt = 0f;
        _ = GameLoop(threadCancellationToken.Token); //_ cause is not called in await and compiler gets confused
    }

    //Game Loop
    private async Awaitable GameLoop(CancellationToken token)
    {
        try
        {
            while (state != GameState.End)
            {
                state = GameState.Showing;
                sequence.Add(Random.Range(1, lights.Length + 1));
                UpdateTexts();

                await ShowSequence(token);
                if (token.IsCancellationRequested) return;

                state = GameState.Repeating;
                index = 0;
                gameStateText.text = "Repeat";

                while (state == GameState.Repeating)
                {
                    await Awaitable.NextFrameAsync(token);
                }

                if (state == GameState.End) return;

                await Awaitable.WaitForSecondsAsync(LightDuration(), token);
                await Awaitable.WaitForSecondsAsync(1f, token);
            }
        }
        catch (System.OperationCanceledException)
        {
        }
    }

    private async Awaitable ShowSequence(CancellationToken token)
    {
        float lightDuration = LightDuration();
        float pause = PauseDuration();
        gameStateText.text = "Showing";

        for (int i = 0; i < sequence.Count; i++)
        {
            await lights[sequence[i] - 1].TurnOn(lightDuration);
            if (token.IsCancellationRequested) return;
            await Awaitable.WaitForSecondsAsync(pause, token);
        }
    }

    private void Press(int button, InputCommand command)
    {
        if (state != GameState.Repeating) return;

        InputManager.Instance.TrigerVibration(command);
        _ = lights[button - 1].TurnOn(LightDuration());

        if (button != sequence[index])
        {
            EndGame();
            return;
        }

        index++;
        if (index < sequence.Count) return;

        state = GameState.Showing;
    }

    private void EndGame()
    {
        state = GameState.End;
        int roundsCompleted = Mathf.Max(0, sequence.Count - 1);

        InputManager.Instance.LongVibration();
        errorSFX.Play();
        player.OnMinigameFinishedSFX();

        if (roundsCompleted > score)
        {
            score = roundsCompleted;
        }

        AwardTickets(roundsCompleted);
        scoreText.text = "Round: " + roundsCompleted + "\nBest Score: " + score;
        gameStateText.text = "End. Round " + sequence.Count + "\nReset to play again";
        isMinigameActive = false;
    }

    private float LightDuration()
    {
        int level = Mathf.Max(0, sequence.Count - 1) / 3;
        return 0.5f * Mathf.Pow(0.8f, level); //0.8 elevado a la 'level'
    }

    private float PauseDuration()
    {
        int level = Mathf.Max(0, sequence.Count - 1) / 3;
        return 0.2f * Mathf.Pow(0.8f, level);
    }

    private void UpdateTexts()
    {
        scoreText.text = "Round: " + sequence.Count + "\nBest Score: " + score;
    }

    private void AwardTickets(int roundsCompleted)
    {
        if (roundsCompleted <= 0) return;

        player.GiveTickets(roundsCompleted);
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
        sequence.Clear();
        index = 0;
        triggerHeld = false;
        gripHeld = false;
        triggerReleasedAt = 0f;
        gripReleasedAt = 0f;
        state = GameState.Waiting;
        scoreText.text = "Round: 0 \nBest Score: " + score;
        gameStateText.text = "Press the right joystick to Start";

        foreach (SimonLight light in lights)
        {
            if (light != null) light.TurnOff();
        }
    }

    public void ResetMinigame()
    {
        SetupMinigame();
        isMinigameActive = true;
    }
    #endregion
}
