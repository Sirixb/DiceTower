using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.AspNetCore.Http;
using Microsoft.Azure.WebJobs.Host;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace CBS_Azure_Functions;

public class CurrentTowerData
{
    public int CurrentFloor;
    public int CurrencyAmount;
    public string TowerId;
    public TowerProgress[] TowerProgress;
}

public class TowerProgress
{
    public int SelectedRoom;
    public bool IsCompleted;

    public TowerProgress()
    {
        SelectedRoom = -1;
        IsCompleted = false;
    }
}

[Serializable]
public class EnterRoomResponse
{
    public int floor;
    public int roomIndex;
}

