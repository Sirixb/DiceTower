using System;
using System.Collections.Generic;
using System.Linq;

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
        private Dictionary<CurrencyType, int> _currencies;
        private List<Equipment> _unlockedEquipment;

        private EquipmentUpgradeCost _defaultUpgradeCost;

        private Dictionary<EquipmentType, Dictionary<int, EquipmentUpgradeCost>> _equipUpgradeCostByValue;

        public LocalDB()
        {
            InitEquipmentDatabase();
            var equipment = new PlayerEquipment();

            equipment.SetEquipment(EquipmentType.Sword, SwordEquipment.Default);
            equipment.SetEquipment(EquipmentType.Helmet, HelmetEquipment.PoisonousHelmet);
            equipment.SetEquipment(EquipmentType.Armor, ArmorEquipment.Default);
            equipment.SetEquipment(EquipmentType.Gloves, GlovesEquipment.Default);
            equipment.SetEquipment(EquipmentType.Belt, BeltEquipment.Default);
            equipment.SetEquipment(EquipmentType.Boots, BootsEquipment.Default);

            _defaultUpgradeCost = new EquipmentUpgradeCost()
            {
                Currencies = { (CurrencyType.CO, 5) },
                Resources = { /*Maybe nothing?*/ }
            };

            var helmetsUpgradeCost = new Dictionary<int, EquipmentUpgradeCost>()
            {
                { (int)HelmetEquipment.Default, new EquipmentUpgradeCost() { Currencies = { (CurrencyType.CO, 5) } } },
                { (int)HelmetEquipment.PoisonousHelmet, new EquipmentUpgradeCost() { Currencies = { (CurrencyType.CO, 10) } } },
            };

            // TODO: add the other equipments
            _equipUpgradeCostByValue = new Dictionary<EquipmentType, Dictionary<int, EquipmentUpgradeCost>>()
            {
                { EquipmentType.Helmet, helmetsUpgradeCost }
            };

            _currencies = new Dictionary<CurrencyType, int>()
            {
                { CurrencyType.CO, 12 },
                { CurrencyType.DM, 0 },
                { CurrencyType.HC, 0 },
                { CurrencyType.IR, 0 },
                { CurrencyType.KY, 0 },
                { CurrencyType.LT, 0 },

            };

            _playerData = new PlayerData()
            {
                Life = 10,
                Equipment = equipment,
                Hero = new HeroData() { Hero = HeroType.Warrior },
                Intuition = 0
            };

            _playerRunData = new PlayerRunData() { Life = _playerData.Life, Equipment = _playerData.Equipment };

            UnityEngine.Debug.Log("Init db");
        }

        private void InitEquipmentDatabase()
        {
            _unlockedEquipment = new List<Equipment>();

            var defaultDices = new List<Die>()
            {
               new Die() { DieValue = 1, IsCritic = false  },
               new Die() { DieValue = 2, IsCritic = false  },
               new Die() { DieValue = 3, IsCritic = false  },
               new Die() { DieValue = 4, IsCritic = false  },
               new Die() { DieValue = 5, IsCritic = false  },
               new Die() { DieValue = 6, IsCritic = false  },
            };

            var swords = new List<Equipment>()
            {
                new Equipment()
                {
                   EquipmentType = EquipmentType.Sword,
                   EquipValue = SwordEquipment.Default,
                   Effect = Effect.None,
                   Dices = defaultDices.ToList(),
                },
                new Equipment()
                {
                   EquipmentType = EquipmentType.Sword,
                   EquipValue = SwordEquipment.MasterSword,
                   Effect = Effect.None,
                   Dices = new List<Die>()
                   {
                      new Die() { DieValue = 7, IsCritic = false  },
                      new Die() { DieValue = 9, IsCritic = false  },
                      new Die() { DieValue = 12, IsCritic = false  },
                      new Die() { DieValue = -8, IsCritic = false  },
                      new Die() { DieValue = 26, IsCritic = false  },
                      new Die() { DieValue = 61, IsCritic = false  },
                   },
                },
            };


            var helmets = new List<Equipment>()
            {
                new Equipment()
                {
                   EquipmentType = EquipmentType.Helmet,
                   EquipValue = HelmetEquipment.Default,
                   Effect = Effect.None,
                   Dices = defaultDices.ToList(),
                },
                new Equipment()
                {
                   EquipmentType = EquipmentType.Helmet,
                   EquipValue = HelmetEquipment.PoisonousHelmet,
                   Effect = Effect.None,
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


            var Armor = new List<Equipment>()
            {
                new Equipment()
                {
                   EquipmentType = EquipmentType.Armor,
                   EquipValue = ArmorEquipment.Default,
                   Effect = Effect.None,
                   Dices = defaultDices.ToList(),
                },
                new Equipment()
                {
                   EquipmentType = EquipmentType.Armor,
                   EquipValue = ArmorEquipment.DiamondArmor,
                   Effect = Effect.None,
                   Dices =
                   {
                       new Die() { DieValue = 7, IsCritic = false  },
                       new Die() { DieValue = 7,  IsCritic = false  },
                       new Die() { DieValue = 7,  IsCritic = false  },
                       new Die() { DieValue = 7,  IsCritic = false  },
                       new Die() { DieValue = 7, IsCritic = false  },
                       new Die() { DieValue = 7,  IsCritic = false  },
                   },
                },
            };

            var gloves = new List<Equipment>()
            {
                new Equipment()
                {
                   EquipmentType = EquipmentType.Gloves,
                   EquipValue = GlovesEquipment.Default,
                   Effect = Effect.None,
                   Dices = defaultDices.ToList(),
                },
                new Equipment()
                {
                   EquipmentType = EquipmentType.Gloves,
                   EquipValue = GlovesEquipment.WoodGloves,
                   Effect = Effect.None,
                   Dices =
                   {
                       new Die() { DieValue = 4, IsCritic = false  },
                       new Die() { DieValue = 7,  IsCritic = false  },
                       new Die() { DieValue = 8,  IsCritic = false  },
                       new Die() { DieValue = -2,  IsCritic = false  },
                       new Die() { DieValue = -3, IsCritic = false  },
                       new Die() { DieValue = 7,  IsCritic = false  },
                   },
                },
            };

            var belts = new List<Equipment>()
            {
                new Equipment()
                {
                   EquipmentType = EquipmentType.Belt,
                   EquipValue = BeltEquipment.Default,
                   Effect = Effect.None,
                   Dices = defaultDices.ToList(),
                },
                new Equipment()
                {
                   EquipmentType = EquipmentType.Belt,
                   EquipValue = BeltEquipment.IronBelt,
                   Effect = Effect.None,
                   Dices =
                   {
                       new Die() { DieValue = 6, IsCritic = false  },
                       new Die() { DieValue = 7,  IsCritic = false  },
                       new Die() { DieValue = 9,  IsCritic = false  },
                       new Die() { DieValue = 1,  IsCritic = false  },
                       new Die() { DieValue = 2, IsCritic = false  },
                       new Die() { DieValue = 2,  IsCritic = false  },
                   },
                },
            };

            var boots = new List<Equipment>()
            {
                new Equipment()
                {
                   EquipmentType = EquipmentType.Boots,
                   EquipValue = BootsEquipment.Default,
                   Effect = Effect.None,
                   Dices = defaultDices.ToList(),
                },
                new Equipment()
                {
                   EquipmentType = EquipmentType.Boots,
                   EquipValue = BootsEquipment.FlyingBoots,
                   Effect = Effect.None,
                   Dices =
                   {
                       new Die() { DieValue = 9, IsCritic = false  },
                       new Die() { DieValue = 12,  IsCritic = false  },
                       new Die() { DieValue = 9,  IsCritic = false  },
                       new Die() { DieValue = 3,  IsCritic = false  },
                       new Die() { DieValue = 6, IsCritic = false  },
                       new Die() { DieValue = 5,  IsCritic = false  },
                   },
                },
            };

            _equipmentDatabase = new Dictionary<EquipmentType, List<Equipment>>()
            {
                { EquipmentType.Sword, swords },
                { EquipmentType.Helmet, helmets },
                { EquipmentType.Armor, Armor },
                { EquipmentType.Gloves, gloves },
                { EquipmentType.Belt, belts },
                { EquipmentType.Boots, boots },
            };

            for (int i = 0; i < _equipmentDatabase.Count; i++)
            {
                _unlockedEquipment.Add(_equipmentDatabase.ElementAt(i).Value[0]);
            }
            /*
              Sword,
        Helmet,
        Armor,
        Gloves,
        Belt,
        Boots*/
        }

        // This will act like playfab
        public PlayerData GetPlayerData()
        {
            return _playerData;
        }

        public PlayerRunData GetPlayerRunData()
        {
            return _playerRunData;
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
            _playerData = data;
        }

        public void WritePlayerRunData(PlayerRunData runData)
        {
            _playerRunData = runData;
        }

        public TowerInfo GetCurrentTowerInfo()
        {
            return _towerData;
        }

        public void WriteCurrentTowerInfo(TowerInfo data)
        {
            _towerData = data;
        }

        public IRoomBaseData[][] GetCurrentRooms()
        {
            return _currentRoomsData;
        }


        public void WriteRoomsData(IRoomBaseData[][] rooms)
        {
            _currentRoomsData = rooms;
        }

        public Dictionary<EquipmentType, List<Equipment>> GetEquipmentsData()
        {
            return _equipmentDatabase;
        }

        public void RestartRunData()
        {
            _currentRoomsData = null;

            _towerData = null;

            _currentFloorInfo = default;

            _playerRunData = new PlayerRunData()
            {
                Life = _playerData.Life,
                TotalCoins = _currencies[CurrencyType.CO],
                Equipment = _playerData.Equipment,
            };
        }

        public IRoomBaseData GetCurrentRoomData()
        {
            return _currentRoomsData[_currentFloorInfo.FloorIndex][_currentFloorInfo.RoomIndex];
        }
        
        public void WriteCurrentRoomData(IRoomBaseData roomBaseData)
        {
            _currentRoomsData[_currentFloorInfo.FloorIndex][_currentFloorInfo.RoomIndex] = roomBaseData;
        }

        public void WriteCurrency(CurrencyType type, int amount)
        {
            _currencies[type] = amount;
        }

        public Dictionary<CurrencyType, int> GetCurrency()
        {
            return _currencies;
        }

        public List<Equipment> GetUnlockedEquipment()
        {
            return _unlockedEquipment;
        }

        public void WriteUnlockedEquipment(EquipmentType type, AbstractEnum value)
        {
            var equipment = _equipmentDatabase[type][value.EnumValue];

            if (!_unlockedEquipment.Contains(equipment))
            {
                _unlockedEquipment.Add(equipment);
            }
        }

        public void WriteUpgradeEquipment(EquipmentType type, AbstractEnum equipValue)
        {
            var equipment = _equipmentDatabase[type].First(x => x.EquipValue.EnumValue == equipValue.EnumValue);

            // for test only increase the level and dices value.
            equipment.Level++;

            for (int i = 0; i < equipment.Dices.Count; i++)
            {
                var dieFace = equipment.Dices[i];
                dieFace.DieValue++;

                equipment.Dices[i] = dieFace;
            }
        }

        public EquipmentUpgradeCost GetEquipUpgradeCost(EquipmentType type, AbstractEnum value)
        {
            var cost = _defaultUpgradeCost;

            if (_equipUpgradeCostByValue.TryGetValue(type, out var values))
            {
                if (values.TryGetValue(value.EnumValue, out var upgradeCost))
                {
                    cost = upgradeCost;
                }
            }

            return cost;
        }

        public HumanEnemyData FindPVPEnemyData(int equipmentToUseQuantity) 
        {
            return new HumanEnemyData(equipmentToUseQuantity) 
            {
                ID = "0000",
                DisplayName = "Rodolfo de la Cruz de todos los Santos Alegres",
                EnemyType = HeroType.Warrior,
                BaseEquipments = new EnemyEquipment[6]
                {
                    new EnemyEquipment(0)
                    {
                        EquipmentType = EquipmentType.Sword,
                        Dices = new List<Die> {
                            new Die() { DieValue = 1, IsCritic = false  },
                            new Die() { DieValue = 3, IsCritic = false  },
                            new Die() { DieValue = 5, IsCritic = false  }
                        }
                    },
                    new EnemyEquipment(1)
                    {
                        EquipmentType = EquipmentType.Armor,
                        Dices = new List<Die> {
                            new Die() { DieValue = 0, IsCritic = false  },
                            new Die() { DieValue = 2, IsCritic = false  },
                            new Die() { DieValue = 4, IsCritic = false  }
                        }
                    },
                    new EnemyEquipment(2)
                    {
                        EquipmentType = EquipmentType.Gloves,
                        Dices = new List<Die> {
                            new Die() { DieValue = 0, IsCritic = false  },
                            new Die() { DieValue = 4, IsCritic = false  },
                            new Die() { DieValue = 5, IsCritic = false  }
                        }
                    },
                    new EnemyEquipment(3)
                    {
                        EquipmentType = EquipmentType.Helmet,
                        Dices = new List<Die> {
                            new Die() { DieValue = 3, IsCritic = false  },
                            new Die() { DieValue = 3, IsCritic = false  },
                            new Die() { DieValue = 3, IsCritic = false  }
                        }
                    },
                    new EnemyEquipment(4)
                    {
                        EquipmentType = EquipmentType.Boots,
                        Dices = new List<Die> {
                            new Die() { DieValue = 0, IsCritic = false  },
                            new Die() { DieValue = -2, IsCritic = false  },
                            new Die() { DieValue = 5, IsCritic = false  }
                        }
                    },
                    new EnemyEquipment(5)
                    {
                        EquipmentType = EquipmentType.Belt,
                        Dices = new List<Die> {
                            new Die() { DieValue = -3, IsCritic = false  },
                            new Die() { DieValue = -3, IsCritic = false  },
                            new Die() { DieValue = 7, IsCritic = false  }
                        }
                    }
                },
            };
        }
    }
}
