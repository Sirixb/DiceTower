using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System.Text;

namespace DiceTowerNew
{
    public class LocalDB : IDBHandler
    {
        private PlayerRunData _playerRunData;
        private TowerInfo _towerData;
        private PlayerData _playerData;

        private FloorInfo _currentFloorInfo;

        private IRoomBaseData[][] _currentRoomsData;
        private Dictionary<EquipmentType, List<Equipment>> _equipmentDatabase;

        
        public LocalDB()
        {
            InitEquipmentDatabase();

            var equipment = new PlayerEquipment();
            // Testing, this should have the playerData equipment
            equipment.SetEquipment(BodyPart.Feets, EquipmentType.PoisonusHelmet, 0);
            equipment.SetEquipment(BodyPart.Hands, EquipmentType.Default, 0);
            equipment.SetEquipment(BodyPart.Head, EquipmentType.Default, 0);
            equipment.SetEquipment(BodyPart.Hips, EquipmentType.Default, 0);
            equipment.SetEquipment(BodyPart.Legs, EquipmentType.Default, 0);
            equipment.SetEquipment(BodyPart.Shoulders, EquipmentType.Default, 0);


            _playerData = new PlayerData() 
            { 
                Coins = 12, 
                Life = 10, 
                Equipment = equipment,
                Hero = new HeroData() { Hero = HeroType.Warrior },
                Intuition = 0
            };

            _playerRunData = new PlayerRunData() { TotalCoins = _playerData.Coins, Life = _playerData.Life, Equipment = equipment };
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
        public async Task<PlayerData> GetPlayerData()
        {
            return _playerData;
        }

        public async Task<PlayerRunData> GetPlayerRunData()
        {
            return _playerRunData;
        }

        public async Task<FloorInfo> GetCurrentFloorInfo()
        {
            return _currentFloorInfo;
        }
        
        public async Task WriteFloorInfo(int floor, int roomIndex)
        {
            _currentFloorInfo.FloorIndex = floor;
            _currentFloorInfo.RoomIndex = roomIndex;
        }

        public async Task WritePlayerData(PlayerData data)
        {
            _playerData = data;
        }

        public async Task WritePlayerRunData(PlayerRunData runData)
        {
            _playerRunData = runData;
        }

        public async Task<TowerInfo> GetCurrentTowerInfo()
        {
            return _towerData;
        }

        public async Task WriteCurrentTowerInfo(TowerInfo data)
        {
            _towerData = data;
        }

        public async Task<IRoomBaseData[][]> GetCurrentRooms()
        {
            return _currentRoomsData;
        }


        public async Task WriteRoomsData(IRoomBaseData[][] rooms)
        {
            _currentRoomsData = rooms;
        }

        public async Task<Dictionary<EquipmentType, List<Equipment>>> GetEquipmentsData()
        {
            return _equipmentDatabase;
        }

        public async Task ClearRoomData()
        {
            _currentRoomsData = null;
        }

        public async Task ClearTowerInfo()
        {
            _towerData = null;
        }

        public async Task ClearRunData()
        {
            _playerRunData = new PlayerRunData()
            {
                 Life = _playerData.Life,
                 TotalCoins = _playerData.Coins,
                 Equipment = _playerData.Equipment,
            };
        }

        public async Task<IRoomBaseData> GetCurrentRoomData()
        {
            return _currentRoomsData[_currentFloorInfo.FloorIndex][_currentFloorInfo.RoomIndex];
        }
    }
}
