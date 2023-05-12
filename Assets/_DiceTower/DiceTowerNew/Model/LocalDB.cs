using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DiceTowerNew
{
    public class LocalDB : IDBHandler
    {
        private FloorInfo _currentFloorInfo;
        private TowerFloorData[] _towerData;
        private PlayerRunData _playerRunData;
        private PlayerData _playerData;
        private (IRoomBaseData, RoomType)[][] _currentRoomsData;
        private Dictionary<EquipmentType, List<Equipment>> _equipmentDatabase;


        public LocalDB()
        {
            InitEquipmentDatabase();


        }

        private void InitEquipmentDatabase()
        {
            var defaultEquip = new List<Equipment>()
            {
                new Equipment()
                {
                   EquipmentType = EquipmentType.Default,
                   Status = Status.None,
                   Dices =
                   {
                       new Die() { DieValue = 1, IsCritic = false  },
                       new Die() { DieValue = 2, IsCritic = false  },
                       new Die() { DieValue = 3, IsCritic = false  },
                       new Die() { DieValue = 4, IsCritic = false  },
                       new Die() { DieValue = 5, IsCritic = false  },
                       new Die() { DieValue = 6, IsCritic = false  },
                   },
                }
            };

            var poisonusHelmet = new List<Equipment>()
            {
                new Equipment()
                {
                   EquipmentType = EquipmentType.PoisonusHelmet,
                   Status = Status.None,
                   Dices =
                   {
                       new Die() { DieValue = -1, IsCritic = false  },
                       new Die() { DieValue = 2,  IsCritic = false  },
                       new Die() { DieValue = 0,  IsCritic = false  },
                       new Die() { DieValue = 4,  IsCritic = false  },
                       new Die() { DieValue = -5, IsCritic = false  },
                       new Die() { DieValue = 8,  IsCritic = false  },
                   },
                }
            };

            _equipmentDatabase = new Dictionary<EquipmentType, List<Equipment>>()
            {
                { EquipmentType.Default, defaultEquip },
                { EquipmentType.PoisonusHelmet, poisonusHelmet },
            };
        }

        // This will act like playfab
        public PlayerData GetPlayerData()
        {
            throw new NotImplementedException();
        }

        // Rewards, equipment screen
        public PlayerRunData GetPlayerRunData()
        {
            throw new NotImplementedException();
        }

        public IRoomBaseData[] GetCurrentRooms()
        {
            return null;
        }

        public FloorInfo GetCurrentFloorInfo()
        {
            return _currentFloorInfo;
        }

        public void WriteFloorInfo(int floor, int roomIndex)
        {
            _currentFloorInfo.FloorIndex = floor;
            _currentFloorInfo.RoomIndex = roomIndex;
        }

        public void WritePlayerData(PlayerData data)
        {
            throw new NotImplementedException();
        }

        public void WritePlayerRunData(PlayerRunData runData)
        {
            throw new NotImplementedException();
        }
    }
}
