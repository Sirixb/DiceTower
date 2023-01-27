using _DiceTower.Scripts.DataClasses.DataScriptables;

namespace _DiceTower.Scripts.DataClasses
{
    public static class TowerPersistentData
    {
        private static TowerMap _currentTowerMap;

        public static void SetTowerMap(TowerMap currentTowerMap)
        {
            _currentTowerMap = currentTowerMap;
        }

        public static TowerMap GetTowerMap()
        {
            return _currentTowerMap;
        }
    }
}