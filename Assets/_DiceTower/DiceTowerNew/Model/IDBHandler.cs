using DiceTower.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiceTowerNew
{
    public interface IDBHandler
    {
        Task<PlayerData> GetPlayerData();
        Task<PlayerRunData> GetPlayerRunData();
        Task<FloorInfo> GetCurrentFloorInfo();
        Task<IRoomBaseData[][]> GetCurrentRooms();
        Task<TowerInfo> GetCurrentTowerInfo();
        Task<Dictionary<EquipmentType, List<Equipment>>> GetEquipmentsData();

        //void DecreaseCurrency(CurrencyType currency, int amount);
        Task WritePlayerData(PlayerData data);
        Task WriteCurrentTowerInfo(TowerInfo data);
        Task WritePlayerRunData(PlayerRunData runData);
        Task WriteFloorInfo(int floor, int roomIndex);
        Task WriteRoomsData(IRoomBaseData[][] rooms);

        Task ClearRoomData();
        Task ClearTowerInfo();
        Task ClearRunData();
        Task<IRoomBaseData> GetCurrentRoomData();
    }
}
