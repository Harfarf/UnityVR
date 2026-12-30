using System;
using UnityEngine;
using TMPro;

public class PlayerController : MonoBehaviour
{
    [Header("DEVICE INFO")]
    [SerializeField] TextMeshPro deviceText;
    [SerializeField] TextMeshPro fpsText;
    [Header("GAMEPLAY INFO")]
    [SerializeField] TextMeshPro ticketsText;
    [SerializeField] AudioSource finishSFX;

    public event Action<int> OnTicketsUpdated;
    public int playerTickets { get; private set; } = 0;
    private FPScounter fpsCounter;

    private void Start()
    {
        //Load Data
        PlayerData data = DataManager.Instance.LoadData();
        playerTickets = data.playerTickets;
        OnTicketsUpdated?.Invoke(playerTickets);

        ticketsText.text = "Tickets:\n" + playerTickets;

        //Load Device Data
        deviceText.text = InputManager.Instance.GetDevice();
        fpsCounter = GetComponent<FPScounter>();
    }

    private void Update()
    {
        fpsText.text = fpsCounter.GetFPSText();
    }

    public void GiveTickets(int amount)
    {
        playerTickets += amount;
        ticketsText.text = "Tickets:\n" + playerTickets;
        OnTicketsUpdated?.Invoke(playerTickets);

        PlayerData data = DataManager.Instance.LoadData();
        data.playerTickets = playerTickets;
        DataManager.Instance.SaveData(data);
    }

    public void OnMinigameFinishedSFX()
    {
        finishSFX.Stop();
        finishSFX.Play();
    }
}
