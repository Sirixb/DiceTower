using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DiceTowerNew
{
    /// <summary>
    /// NOTE: All of these function will be async, then is necessary to use callback to get the data
    /// </summary>
    public interface IDBHandler
    {
        PlayerData GetPlayerData();
        PlayerRunData GetPlayerRunData();
        FloorInfo GetCurrentFloorInfo();
        IRoomBaseData[][] GetCurrentRooms();
        TowerInfo GetCurrentTowerInfo();
        Dictionary<EquipmentType, List<Equipment>> GetEquipmentsData();
        EquipmentUpgradeCost GetEquipUpgradeCost(EquipmentType type, AbstractEnum value);
        EnemyBaseData[] GetCurrentEnemiesInCombat();
        Effect GetEnemyWeakness(EnemyRaceType raceType);
        (Die die, Effect effect)[] GetPlayerCurrentDices();
        Dictionary<CurrencyType, int> GetCurrency();
        List<Equipment> GetUnlockedEquipment();
        List<Equipment> GetUnlockableEquipments();
        IRoomBaseData GetCurrentRoomData();
        HumanEnemyData FindPVPEnemyData(int equipmentToUseQuantity);
        TowerLayout GetTowerLayoutInfo(TowerType type);
        MinigameData GetRandomMinigame();
        ConversationData GetRandomNPCConversation();
        List<Equipment> GetAllUnlockableEquipmentNotEquiped();
        FTUEData GetFTUEData();
        bool GetIsGameEventRaisedBefore(GameEvent evt);
        bool GetIsFTUE();
        int GetWeaknessAdventageValue(EquipmentType type, AbstractEnum value);

        public void SaveCurrentState();
        void WritePlayerData(PlayerData data);
        void WriteCurrentTowerInfo(TowerInfo data);
        void WritePlayerRunData(PlayerRunData runData);
        void WriteFloorInfo(int floor, int roomIndex);
        void WriteRoomsData(IRoomBaseData[][] rooms);
        void WriteCurrency(CurrencyType type, int amount);
        void WriteUnlockedEquipment(EquipmentType type, AbstractEnum value);
        void WriteCurrentEnemiesInCombat(EnemyBaseData[] enemies);
        void WritePlayerCurrentDices((Die, Effect)[] dices);
        void WriteFTUEValue(bool isEnabled);
        void WriteGameEventRaisedBefore(GameEvent evt);



        void RestartRunData();
        void WriteCurrentRoomData(IRoomBaseData roomBaseData);
        void WriteUpgradeEquipment(EquipmentType type, AbstractEnum equipValue);
    }
}
