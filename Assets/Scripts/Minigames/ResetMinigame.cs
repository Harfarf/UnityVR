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
    [SerializeField] Throwable[] itemsToReset;
    private string controllerTag = "VRcontroller";



    private void ResetingMinigame()
    {
        if (itemsToReset.Length > 0)
        {
            foreach (Throwable item in itemsToReset)
            {
                item.transform.position = item.GetInitialTransform().position;
                item.transform.rotation = item.GetInitialTransform().rotation;
                item.ResetCollision();
            }
        }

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
