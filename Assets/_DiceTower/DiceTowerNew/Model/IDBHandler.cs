using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DiceTowerNew
{
    public interface IDBHandler
    {
        PlayerData GetPlayerData();
        PlayerRunData GetPlayerRunData();
        FloorInfo GetCurrentFloorInfo();
        IRoomBaseData[][] GetCurrentRooms();
        TowerInfo GetCurrentTowerInfo();
        Dictionary<EquipmentType, List<Equipment>> GetEquipmentsData();
        EquipmentUpgradeCost GetEquipUpgradeCost(EquipmentType type, AbstractEnum value);
        EnemyRaceType[] GetCurrentEnemiesInCombat();
        Effect GetEnemyWeakness(EnemyRaceType raceType);

        void WritePlayerData(PlayerData data);
        void WriteCurrentTowerInfo(TowerInfo data);
        void WritePlayerRunData(PlayerRunData runData);
        void WriteFloorInfo(int floor, int roomIndex);
        void WriteRoomsData(IRoomBaseData[][] rooms);
        void WriteCurrency(CurrencyType type, int amount);
        void WriteUnlockedEquipment(EquipmentType type, AbstractEnum value);
        void WriteCurrentEnemiesInCombat(EnemyRaceType[] enemies);

        Dictionary<CurrencyType, int> GetCurrency();
        List<Equipment> GetUnlockedEquipment();


        void RestartRunData();
        IRoomBaseData GetCurrentRoomData();
        void WriteUpgradeEquipment(EquipmentType type, AbstractEnum equipValue);
    }
}
