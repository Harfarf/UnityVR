using UnityEngine;

[System.Serializable]
public enum Minigames
{
    NONE = 0,
    TARGET = 1,
    CANS = 2,
    SIMON_SAYS = 3,
    ELECTRICITY = 4,
    BALLOONS = 5,
    DARK_SOUNDS = 6
}

public class ResetMinigame : MonoBehaviour
{
    [SerializeField] Minigames minigame;
    private string controllerTag = "VRcontroller";



    private void ResetingMinigame()
    {
        if (TryGetComponent<IMinigame>(out var minigameMainScript))
        {
            minigameMainScript.ResetMinigame();
        }

        switch (minigame)
        {
            case Minigames.TARGET:
                break;
            case Minigames.CANS:
                break;
            case Minigames.SIMON_SAYS:
                break;
            case Minigames.ELECTRICITY:
                break;
            case Minigames.BALLOONS:
                break;
            case Minigames.DARK_SOUNDS:
                break;
            default:
                break;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.CompareTag(controllerTag))
        {
            ResetingMinigame();
        }
    }
}
