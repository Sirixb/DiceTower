using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.IO;
using UnityEngine;


namespace DiceTowerNew
{
    [Serializable]
    public class LocalDB : IDBHandler
    {
        [JsonProperty] private PlayerRunData _playerRunData;
        private TowerInfo _towerData;
        [JsonProperty] private PlayerData _playerData;

        private FloorInfo _currentFloorInfo;

        private IRoomBaseData[][] _currentRoomsData;
        [JsonProperty] private Dictionary<EquipmentType, List<Equipment>> _equipmentDatabase;
        [JsonProperty] private Dictionary<CurrencyType, int> _currencies;
        [JsonProperty] private List<Equipment> _unlockedEquipment;
        private List<Equipment> _unlockableEquipment;

        private EquipmentUpgradeCost _defaultUpgradeCost;

        private Dictionary<EquipmentType, Dictionary<int, EquipmentUpgradeCost>> _equipUpgradeCostByValue;
        private List<EnemyBaseData> _enemiesInCombat;
        private Dictionary<EnemyRaceType, Effect> _enemyWeakness;
        private (Die, Effect)[] _playerCurrentDices;

        private Dictionary<TowerType, TowerLayout> _towerLayouts;
        private NPCRoomTitleData _minigameDatabase;

        private bool _isFTUE = true; 

        private FTUEData _fTUEData;
        private Dictionary<GameEvent, bool> _gameEventsRaised;

        /// <summary>
        /// This property contains only information about how many values are added to die when it has effect adventage<br></br>
        /// NOTE: This value required to be use in a general config. This information will be in TitleData.
        /// </summary>
        public const int WeaknessAdventageValue = 1;


        public LocalDB(GameAssetsManager assetDatabase)
        {
            InitEquipmentDatabase(assetDatabase);

            _enemyWeakness = new Dictionary<EnemyRaceType, Effect>()
            {
                { EnemyRaceType.Goblin, Effect.Poison },
                { EnemyRaceType.GoblinArcher, Effect.Electricity },
                { EnemyRaceType.Orc, Effect.Curse },
                { EnemyRaceType.WarlockBoss, Effect.Electricity },
                { EnemyRaceType.Slime, Effect.Poison },
                { EnemyRaceType.Spider, Effect.Electricity },
                { EnemyRaceType.Plant, Effect.Curse },
                { EnemyRaceType.Mot, Effect.Electricity },
                { EnemyRaceType.FireElemental1, Effect.Ice },
                { EnemyRaceType.Hydra, Effect.Ice },
                { EnemyRaceType.Golem, Effect.Ice },
                { EnemyRaceType.Dragon, Effect.Ice },

            };

            var equipment = new PlayerEquipment();

            equipment.SetEquipment(EquipmentType.Sword, SwordEquipment.Default);
            equipment.SetEquipment(EquipmentType.Helmet, HelmetEquipment.Default);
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
                //{ (int)HelmetEquipment.PoisonousHelmet, new EquipmentUpgradeCost() { Currencies = { (CurrencyType.CO, 10) } } },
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
                Life = 20,
                Equipment = equipment,
                Hero = new HeroData() { Hero = HeroType.Warrior },
                Intuition = 0
            };

            var newRunIDValue = PlayerPrefs.GetInt(Consts.IDs.Analytics.PlayerPrefs.Run, 0) + 1;
            PlayerPrefs.SetInt(Consts.IDs.Analytics.PlayerPrefs.Run, newRunIDValue);

            // TODO: use PlayerPref temporarily. Use playfab PlayerData instead to save the runID
            var currentRunID = $"run_{newRunIDValue}";
            _playerRunData = new PlayerRunData(currentRunID) 
            { 
                Life = _playerData.Life, 
                Equipment = _playerData.Equipment 
            };

            if (File.Exists(Application.persistentDataPath + "SaveData.save"))
            {
                Dictionary<string, string> data = JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(Application.persistentDataPath + "SaveData.save"));

                if (!data.ContainsKey("version"))
                {
                    File.Delete(Application.persistentDataPath + "SaveData.save");
                }
                else
                {
                    _playerData = JsonConvert.DeserializeObject<PlayerData>(data["playerData"]);
                    //_playerRunData = JsonConvert.DeserializeObject<PlayerRunData>(data["playerRunData"]);
                    _isFTUE = JsonConvert.DeserializeObject<bool>(data["isFTUE"]);
                    _currencies = JsonConvert.DeserializeObject<Dictionary<CurrencyType, int>>(data["currencies"]);
                    _equipmentDatabase = JsonConvert.DeserializeObject<Dictionary<EquipmentType, List<Equipment>>>(data["equipmentDatabase"]);

                    var unlockedEquipmentReferences = JsonConvert.DeserializeObject<List<Equipment>>(data["unlockedEquipment"]);
                    _unlockedEquipment = _equipmentDatabase
                        ?.SelectMany(x => x.Value)
                        ?.Distinct()
                        ?.Where(x => unlockedEquipmentReferences.Any(y => y.EquipmentType == x.EquipmentType && y.EquipValue.Name == x.EquipValue.Name))
                        ?.ToList();
                }
            }

            var classicTowerLayout = new TowerLayout()
            {
                Boss = EnemyRaceType.WarlockBoss,
                EnemiesRaces = new EnemyRaceType[]
                {
                    EnemyRaceType.Goblin,
                    EnemyRaceType.GoblinArcher,
                    EnemyRaceType.Orc
                }
            };

            _towerLayouts = new Dictionary<TowerType, TowerLayout>()
            {
                { TowerType.Classic, classicTowerLayout }
            };

            UnityEngine.Debug.Log("Init db");

            _minigameDatabase = new NPCRoomTitleData()
            {
                minigameDatas = new MinigameData[]
                {
                    new RockPaperScissorData(),
                },
                conversationModels = new ConversationData[]
                {
                    new ConversationData("The distracted buddhist monk who is lost in the tower", 1, NPCType.Monk),
                    new ConversationData("The distracted buddhist monk who is lost in the tower", 2, NPCType.Monk),
                    new ConversationData("The Brat princess", 1, NPCType.Princess),
                }
            };


            SetFTUEData();

            SetGameEventsValues();

            if (_isFTUE)
            {
                WriteUnlockedEquipment(EquipmentType.Sword, SwordEquipment.FrontierDice);
            }
        }

        public void SaveCurrentState()
        {
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add("playerData", JsonConvert.SerializeObject(_playerData,Formatting.Indented));
            //data.Add("playerRunData", JsonConvert.SerializeObject(_playerRunData));
            data.Add("isFTUE", JsonConvert.SerializeObject(_isFTUE, Formatting.Indented));
            data.Add("currencies", JsonConvert.SerializeObject(_currencies, Formatting.Indented));
            data.Add("unlockedEquipment", JsonConvert.SerializeObject(_unlockedEquipment, Formatting.Indented));
            data.Add("equipmentDatabase",JsonConvert.SerializeObject(_equipmentDatabase, Formatting.Indented));
            data.Add("version", Application.version);
            File.WriteAllText( Application.persistentDataPath + "SaveData.save", JsonConvert.SerializeObject(data, Formatting.Indented));
        }

        private void SetGameEventsValues()
        {
            _gameEventsRaised = new Dictionary<GameEvent, bool>();

            //TODO: in a save system environment this should be removed and the data of the player should be saved instead.
            var length = Enum.GetValues(typeof(GameEvent)).Length;
            for (int i = 0; i < length; i++)
            {
                _gameEventsRaised.Add((GameEvent)i, false);
            }
            //-------
        }

        private void SetFTUEData()
        {
            var introData = new IntroFTUEData()
            {
                TriggerArea = GameArea.Home,
                Dialogue = new DialogueData()
                {
                    Texts = new string[]
                    {
                       "Hello Stranger! \n \nAre you ready to test your \nstrength in the tower?",
                       "Don't worry, I'll be by your side, hehe.",
                    }
                }
            };

            var combatData = new CombatFTUEData()
            {
                TriggerArea = GameArea.CombatRoom,
                Dialogue = new DialogueData()
                {
                    Texts = new string[]
                    {
                       "Welcome to the Battle room!",
                       "Just roll the dice and see how the battle flows! \n \nIt happens automatically",
                       "Bad start eh? \n \nThe difference between rolls will be the damage received by the loser, got it?",
                       "You bested him! \nThe amount of coins won is based on your bet!",
                       "Did you know you can squeeze more coins out of your enemies?",
                       "Double the bet for a higher reward. But enemies will roll higher values.",
                       "You bested him! \nThe amount of coins won is based on your bet!",
                       "Oh a sword! It's better than the basic one \n \nThe gear you have equipped changes your dice!",
                       "Close one eh? Now you have a sweet loot for yourself",
                    }
                }
            };

            var treasure = new TreasureFTUEData()
            {
                TriggerArea = GameArea.TreasureRoom,
                Dialogue = new DialogueData()
                {
                   Texts = null
                }
            };


            var pvpData = new PVPFTUEData()
            {
                TriggerArea = GameArea.PVPRoom,
                Dialogue = new DialogueData()
                {
                    Texts = new string[]
                    {
                       "Oh A thief trying to get our loot... \n \nLet's give him a taste of his own medicine!",
                       "You got caught. We have to fight him now!",
                       "Close one eh? Now you have a sweet loot for yourself",
                    }
                }
            };

            var bossData = new BossFTUEData()
            {
                TriggerArea = GameArea.BossRoom,
                Dialogue = new DialogueData()
                {
                    Texts = new string[]
                    {
                        "This is the Boss! he has a special ability to avoid your attacks!",
                        "You see that colored die? \n \nThat's your new sword, you can tell by the icon on the bottom of the die!",
                        "The color represents the elemental damage of the dice.",
                        "When the dice colors match you deal extra damage!",
                        "You got a key! With enough you will be able to access new towers!",
                    }
                }
            };

            var upgradeData = new UpgradeFTUEData()
            {
                TriggerArea = GameArea.UpgradeScreen,
                Dialogue = new DialogueData()
                {
                    Texts = new string[]
                    {
                        "That was great! \n \nNow I will help you upgrade your equipment... For a price, of course!",
                        "Use your gold to make your equipment stronger for the adventure ahead. \n \nLet's try it",
                        "See those numbers? \n \nThey represent the dice faces this equipment give you in battle.",
                        "Great! the dice became stronger! \n \nNow you are ready for more adventures!",
                    }
                }
            };

            var randomEncounter = new RandomEncounterFTUEData()
            {
                TriggerArea = GameArea.TowerSelection,
                Dialogue = new DialogueData()
                {
                    Texts = new string[]
                    {
                        "Ah! a Random encounter, here you will find treasure, friends, enemies! you never know!",
                    }
                }
            };


            var activityDatas = new ActivityFTUEBaseData[]
            {
                introData,
                combatData,
                treasure,
                pvpData,
                bossData,
                randomEncounter,
                upgradeData,
            };

            _fTUEData = new FTUEData()
            {
                ActivitiesData = activityDatas
            };
        }

        private void InitEquipmentDatabase(GameAssetsManager assetDatabase)
        {
            _unlockedEquipment = new List<Equipment>();
            _unlockableEquipment = new List<Equipment>();


            var str = assetDatabase.LoadTextFile(Consts.IDs.EquipmentData);

            _equipmentDatabase = JsonConvert.DeserializeObject<Dictionary<EquipmentType, List<Equipment>>>(str);

            var total = 0;
            foreach (var item in _equipmentDatabase)
            {
                foreach (var equipment in item.Value)
                {
                    total++;
                    if (equipment.EquipValue != 0)
                    {
                        _unlockableEquipment.Add(equipment);
                    }
                }
            }
            UnityEngine.Debug.Log("Total: " + total + ", Locked: " + _unlockableEquipment.Count);

            // DUMMY CONFIGURATION
            //foreach (var item in _equipmentDatabase)
            //{
            //    item.Value.ForEach(x => x.Effect = Effect.Poison);
            //}
            // DUMMY CONFIGURATION

            //         // REMOVE THIS!
            //WriteUnlockedEquipment(EquipmentType.Belt, BeltEquipment.MiddleComfort);


            //for (int i = 0; i < _equipmentDatabase.Count; i++)
            //{
            //	_unlockedEquipment.Add(_equipmentDatabase.ElementAt(i).Value[0]);
            //}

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

            // TODO: use PlayerPref temporarily. Use playfab PlayerData instead to save the runID
            var newRunIDValue = PlayerPrefs.GetInt(Consts.IDs.Analytics.PlayerPrefs.Run, 0) + 1;
            PlayerPrefs.SetInt(Consts.IDs.Analytics.PlayerPrefs.Run, newRunIDValue);

            var currentRunID = $"run_{newRunIDValue}";
            _playerRunData = new PlayerRunData(currentRunID)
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
            if (amount < 0)
                amount = 0;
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

            if (!_unlockedEquipment.Any(x => x.EquipValue.Equals(equipment.EquipValue)))
            {
                _unlockedEquipment.Add(equipment);
            }
        }

        public void WriteUpgradeEquipment(EquipmentType type, AbstractEnum equipValue)
        {
            var equipment = _equipmentDatabase[type].First(x => x.EquipValue.EnumValue == equipValue.EnumValue);

            // for test only increase the level and dices value.
            equipment.Level++;

            if (equipment.Level % 2 != 0)
            {
                for (int i = 0; i < equipment.Dices.Length; i++)
                {
                    var dieFace = equipment.Dices[i];
                    dieFace.DieValue++;

                    equipment.Dices[i] = dieFace;
                }
            }
            SaveCurrentState();
        }

        public EquipmentUpgradeCost GetEquipUpgradeCost(EquipmentType type, AbstractEnum value)
        {
            var equipment = _equipmentDatabase[type].First(x => x.EquipValue.EnumValue == value);

            int costValue;
            switch (equipment.Level)
            {
                case 1:
                    costValue = 5;
                    break;
                case 2:
                    costValue = 10;
                    break;
                case 3:
                    costValue = 25;
                    break;
                case 4:
                    costValue = 50;
                    break;
                case 5:
                    costValue = 150;
                    break;
                case 6:
                    costValue = 300;
                    break;
                case 7:
                    costValue = 600;
                    break;
                case 8:
                    costValue = 1500;
                    break;
                default:
                    costValue = 5;
                    break;
            }

            var cost = new EquipmentUpgradeCost()
            {
                Currencies = { (CurrencyType.CO, costValue) },
                Resources = { /*Maybe nothing?*/ }
            };

            //if (_equipUpgradeCostByValue.TryGetValue(type, out var values))
            //{
            //    if (values.TryGetValue(value.EnumValue, out var upgradeCost))
            //    {
            //        cost = upgradeCost;
            //    }
            //}

            return cost;
        }

        public HumanEnemyData FindPVPEnemyData(int equipmentToUseQuantity)
        {
            var equipments = new EnemyEquipment[6]
            {
                new EnemyEquipment(0)
                {
                    EquipmentType = EquipmentType.Sword,
                    EquipValue = SwordEquipment.Default,
                    Dices = new Die[] {
                        new Die() { DieValue = 1, IsCritic = false  },
                        new Die() { DieValue = 3, IsCritic = false  },
                        new Die() { DieValue = 4, IsCritic = false  },
                        new Die() { DieValue = 3, IsCritic = false  },
                        new Die() { DieValue = 3, IsCritic = false  },
                        new Die() { DieValue = 5, IsCritic = false  }
                    }
                },
                new EnemyEquipment(1)
                {
                    EquipmentType = EquipmentType.Armor,
                    EquipValue = ArmorEquipment.Default,
                    Dices = new Die[] {
                        new Die() { DieValue = 0, IsCritic = false  },
                        new Die() { DieValue = 2, IsCritic = false  },
                        new Die() { DieValue = 1, IsCritic = false  },
                        new Die() { DieValue = 2, IsCritic = false  },
                        new Die() { DieValue = 2, IsCritic = false  },
                        new Die() { DieValue = 4, IsCritic = false  }
                    }
                },
                new EnemyEquipment(2)
                {
                    EquipmentType = EquipmentType.Gloves,
                    EquipValue = GlovesEquipment.Default,
                    Dices = new Die[]{
                        new Die() { DieValue = 0, IsCritic = false  },
                        new Die() { DieValue = 4, IsCritic = false  },
                        new Die() { DieValue = 0, IsCritic = false  },
                        new Die() { DieValue = 0, IsCritic = false  },
                        new Die() { DieValue = 4, IsCritic = false  },
                        new Die() { DieValue = 5, IsCritic = false  }
                    }
                },
                new EnemyEquipment(3)
                {
                    EquipmentType = EquipmentType.Helmet,
                    EquipValue = HelmetEquipment.Default,
                    Dices = new Die[] {
                        new Die() { DieValue = 3, IsCritic = false  },
                        new Die() { DieValue = 3, IsCritic = false  },
                        new Die() { DieValue = 3, IsCritic = false  },
                        new Die() { DieValue = 3, IsCritic = false  },
                        new Die() { DieValue = 3, IsCritic = false  },
                        new Die() { DieValue = 3, IsCritic = false  }
                    }
                },
                new EnemyEquipment(4)
                {
                    EquipmentType = EquipmentType.Boots,
                    EquipValue = BootsEquipment.Default,
                    Dices = new Die[] {
                        new Die() { DieValue = 1, IsCritic = false  },
                        new Die() { DieValue = -2, IsCritic = false  },
                        new Die() { DieValue = -2, IsCritic = false  },
                        new Die() { DieValue = -2, IsCritic = false  },
                        new Die() { DieValue = -2, IsCritic = false  },
                        new Die() { DieValue = 5, IsCritic = false  }
                    }
                },
                new EnemyEquipment(5)
                {
                    EquipmentType = EquipmentType.Belt,
                    EquipValue = BeltEquipment.Default,
                    Dices = new Die[]{
                        new Die() { DieValue = -3, IsCritic = false  },
                        new Die() { DieValue = 1, IsCritic = false  },
                        new Die() { DieValue = 2, IsCritic = false  },
                        new Die() { DieValue = 0, IsCritic = false  },
                        new Die() { DieValue = 2, IsCritic = false  },
                        new Die() { DieValue = 7, IsCritic = false  }
                    }
                }
            };

            return new HumanEnemyData(equipmentToUseQuantity, equipments)
            {
                ID = "0000",
                DisplayName = "Nemesis",
                EnemyType = HeroType.Warrior,
            };
        }

        public EnemyBaseData[] GetCurrentEnemiesInCombat()
        {
            return _enemiesInCombat?.ToArray();
        }

        public void WriteCurrentEnemiesInCombat(EnemyBaseData[] enemies)
        {
            _enemiesInCombat = enemies.ToList();
        }

        public Effect GetEnemyWeakness(EnemyRaceType raceType)
        {
            return _enemyWeakness[raceType];
        }

        public (Die, Effect)[] GetPlayerCurrentDices()
        {
            return _playerCurrentDices;
        }

        public void WritePlayerCurrentDices((Die, Effect)[] dices)
        {
            _playerCurrentDices = dices.ToArray();
        }

        public TowerLayout GetTowerLayoutInfo(TowerType type)
        {
            if (_towerLayouts.TryGetValue(type, out var layout))
            {
                return layout;
            }

            UnityEngine.Debug.LogError($"Cannot find layout of tower {type}, maybe is not added.");

            return null;
        }

        public MinigameData GetRandomMinigame()
        {
            return _minigameDatabase?.minigameDatas
                ?.ToList()
                ?.MixUp()
                ?.FirstOrDefault();
        }

        public ConversationData GetRandomNPCConversation()
        {
            return _minigameDatabase?.conversationModels
                ?.ToList()
                ?.MixUp()
                ?.FirstOrDefault();
        }
        public List<Equipment> GetUnlockableEquipments()
        {
            return _unlockableEquipment.ToList();
        }

        public List<Equipment> GetAllUnlockableEquipmentNotEquiped()
        {
            var playerEquipment = GetPlayerData().Equipment.GetAllEquipment();
            var equipments = GetUnlockableEquipments().ToList();

            for (int i = 0; i < playerEquipment.Length; i++)
            {
                var type = playerEquipment[i].Key;
                var value = playerEquipment[i].Value;

                var index = equipments.FindIndex(x => (int)x.EquipValue == (int)value && type == x.EquipmentType);

                if (index >= 0)
                {
                    equipments.RemoveAt(index);
                }
            }

            return equipments;
        }

        public bool GetIsFTUE()
        {
            return _isFTUE;
        }

        public void WriteFTUEValue(bool enabled)
        {
            _isFTUE = enabled;
        }

        public int GetWeaknessAdventageValue(EquipmentType type, AbstractEnum value)
        {
            return WeaknessAdventageValue;
        }

        public FTUEData GetFTUEData()
        {
            return _fTUEData;
        }

        public bool GetIsGameEventRaisedBefore(GameEvent evt)
        {
            if (_gameEventsRaised.TryGetValue(evt, out var hasBeenRaisedBefore))
            {
                return hasBeenRaisedBefore;
            }
            else
            {
                UnityEngine.Debug.LogError($"Property {evt} hasn't been added to the dictionary.");
            }

            return false;
        }

        public void WriteGameEventRaisedBefore(GameEvent evt)
        {
            _gameEventsRaised[evt] = true;
        }
    }
}