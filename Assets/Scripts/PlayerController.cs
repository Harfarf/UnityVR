using System;
using UnityEngine;
using TMPro;

public class PlayerController : MonoBehaviour
{
    [SerializeField] TextMeshPro ticketsText;
    public event Action<int> OnTicketsUpdated;
    public int playerTickets { get; private set; } = 0;

    private void Start()
    {
        //Load Data
        PlayerData data = DataManager.Instance.LoadData();
        playerTickets = data.playerTickets;
        OnTicketsUpdated?.Invoke(playerTickets);

        ticketsText.text = "Tickets:\n" + playerTickets;
    }

    public void GiveTickets(int amount)
    {
        playerTickets += amount;
        PlayerData data = DataManager.Instance.LoadData();
        data.playerTickets = playerTickets;
        DataManager.Instance.SaveData(data);
        OnTicketsUpdated?.Invoke(playerTickets);

        ticketsText.text = "Tickets \n" + playerTickets;
    }
}
