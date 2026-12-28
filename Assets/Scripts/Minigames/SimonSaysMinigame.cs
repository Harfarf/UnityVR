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
    [SerializeField] private bool twoHandsMode = true;

    private readonly List<int> sequence = new List<int>();
    private GameState state = GameState.Waiting;
    private int index;
    private int record;
    private bool triggerHeld;
    private bool gripHeld;
    private CancellationTokenSource threadCancellationToken;
    private AudioSource audioSource;
    private bool isMinigameActive = false;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (!isMinigameActive) return;

        if ((state == GameState.Waiting || state == GameState.End) && InputManager.Instance.GetInput(InputCommand.JoystickClickRight))
        {
            StartGame();
            return;
        }

        if (state != GameState.Repeating) return;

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

        float triggerValue = twoHandsMode
            ? InputManager.Instance.GetFloat(InputCommand.TriggerLeft)
            : Mathf.Max(InputManager.Instance.GetFloat(InputCommand.TriggerLeft), InputManager.Instance.GetFloat(InputCommand.TriggerRight));
        bool triggerPressed = triggerValue > 0.8f;
        if (triggerPressed && !triggerHeld)
        {
            Press(5, twoHandsMode ? InputCommand.TriggerLeft : InputCommand.TriggerRight);
        }
        triggerHeld = triggerPressed;

        float gripValue = twoHandsMode
            ? InputManager.Instance.GetFloat(InputCommand.GripRight)
            : Mathf.Max(InputManager.Instance.GetFloat(InputCommand.GripLeft), InputManager.Instance.GetFloat(InputCommand.GripRight));
        bool gripPressed = gripValue > 0.8f;
        if (gripPressed && !gripHeld)
        {
            Press(6, InputCommand.GripRight);
        }
        gripHeld = gripPressed;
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
        GameLoop(threadCancellationToken.Token);
    }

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

        InputManager.Instance.TrigerVibration(command, VibrationType.Pulse);
        lights[button - 1].TurnOn(LightDuration());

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
        audioSource.Play();

        if (roundsCompleted > record)
        {
            record = roundsCompleted;
        }

        AwardTickets(roundsCompleted);
        scoreText.text = "Round: " + roundsCompleted + "  Record: " + record;
        gameStateText.text = "End. Round " + sequence.Count + "\nReset to play again";
        isMinigameActive = false;
    }

    private float LightDuration()
    {
        int level = Mathf.Max(0, sequence.Count - 1) / 3;
        return 0.5f * Mathf.Pow(0.8f, level);
    }

    private float PauseDuration()
    {
        int level = Mathf.Max(0, sequence.Count - 1) / 3;
        return 0.2f * Mathf.Pow(0.8f, level);
    }

    private void UpdateTexts()
    {
        scoreText.text = "Round: " + sequence.Count + "  Record: " + record;
    }

    private void AwardTickets(int roundsCompleted)
    {
        if (roundsCompleted <= 0) return;

        PlayerController player = FindFirstObjectByType<PlayerController>();
        if (player == null) return;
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
        state = GameState.Waiting;
        scoreText.text = "Round: 0  Record: " + record;
        gameStateText.text = "Press the right joystick";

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
