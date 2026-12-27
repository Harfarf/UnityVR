using System;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public event Action<int> OnTicketsUpdated;
    public int playerTickets { get; private set; } = 0;

    private void Start()
    {
        //Load Data
        PlayerData data = DataManager.Instance.LoadData();
        playerTickets = data.playerTickets;
        OnTicketsUpdated?.Invoke(playerTickets);
    }

    public void GiveTickets(int amount)
    {
        playerTickets += amount;
        PlayerData data = DataManager.Instance.LoadData();
        data.playerTickets = playerTickets;
        DataManager.Instance.SaveData(data);
        OnTicketsUpdated?.Invoke(playerTickets);
    }
}
