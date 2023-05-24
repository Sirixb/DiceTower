using DiceTower;

namespace DiceTower
{
    public static class TowerPersistentData
    {
        private static PlayerTowerProgress _towerProgressData;

        public static void SetTowerMap(PlayerTowerProgress currentTowerMap)
        {
            _towerProgressData = currentTowerMap;
        }

        public static TowerMap GetTowerMap()
        {
            return _towerProgressData?.TowerMap;
        }

        public static PlayerData GetPlayerData()
        {
            return _towerProgressData.PlayerData;
        }
    }
}