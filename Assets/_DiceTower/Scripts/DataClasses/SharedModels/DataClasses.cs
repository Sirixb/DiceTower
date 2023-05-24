using System;
using System.Collections.Generic;
using System.Numerics;
using DiceTower;
using static DiceTower.MinigameDatabase;

namespace DiceTower
{
    [Serializable]
    public class TowerMap : ICloneable
    {
        public string id;
        public List<TowerFloor> floors;

        public TowerMap(string id)
        {
            this.id = id;
            this.floors = new List<TowerFloor>();
        }

        public object Clone()
        {
            return (TowerMap)MemberwiseClone();
        }
    }

    [Serializable]
    public class PlayerTowerProgress
    {
        public int CurrentFloor;
        public string TowerId;
        public TowerProgress[] TowerProgress;
        public TowerMap TowerMap;
        public PlayerData PlayerData;
    }

    [Serializable]
    public class TowerProgress
    {
        public int SelectedRoom;
        public bool IsCompleted;
        public Dictionary<string, object> roomRegisterData;

        public MinigameResultData MinigameResultData;

        public TowerProgress()
        {
            SelectedRoom = -1;
            IsCompleted = false;
        }
    }

    [Serializable]
    public class RoomData : ICloneable
    {
        public RoomType RoomType;
        public CombatData CombatData;
        public NPCData NpcData;
        public TrapData TrapData;
        public TreasureData Treasure;

        /// <summary> The reward given to the player if he successfully completed the designated minigame on this floor. </summary>
        public MinigameRewardModel[] MinigameRewardModels;

        /// <summary> Set on run. Data of the minigame used by the controller to set the necessaries to play </summary>
        public MinigameData MinigameData { get; set; }

        public List<int> connections;
        public int betCost;

        public object Clone()
        {
            return (RoomData)MemberwiseClone();
        }
    }

    public class RoomInfo : ICloneable
    {
        public RoomType RoomType;
        public RoomBaseData RoomData { get; set; }
        public int _betCost;

        public object Clone()
        {
            return (RoomInfo)MemberwiseClone();
        }
    }

    public class RoomBaseData : ICloneable
    {
        public object Clone()
        {
            return MemberwiseClone();
        }
    }

    public class NewMinigameData
    {
       public MinigameData.MinigameModel Model { get; set; }
       
       
    }

    [Serializable]
    public class TowersData
    {
        public List<TowerData> MainRoadTowers;
        public List<TowerData> EventTowers;

        public TowersData()
        {
            MainRoadTowers = new List<TowerData>();
            EventTowers = new List<TowerData>();
        }
    }

    [Serializable]
    public class TowerData
    {
        public string id;

        public TowerData(string id)
        {
            this.id = id;
        }
        //public int cost;
    }

    [Serializable]
    public class TowerFloor
    {
        public int amount;
        public List<RoomData> RoomData;


        public TowerFloor()
        {
            RoomData = new List<RoomData>();
        }
    }

    [Serializable]
    public class PlayerData
    {
        public int gold;
        public int health;
        public CharacterData characterData;
        public List<DiceEnum> equippedDices;
        public List<Equipment> equipments;

        public PlayerData() //(CharacterData characterData)
        {
            //this.characterData = characterData;
            this.equippedDices = new List<DiceEnum>();
            //this.equipments = equipments;
        }
    }

    [Serializable]
    public class CharacterData
    {
        public Stats stats;
    }

    [Serializable]
    public class Equipment
    {
        public Stats stats;
    }

    [Serializable]
    public class EnemyData : ICloneable
    {
        public EnemyType enemyType;
        public string enemyID;
        public string addressableName;
        public List<DiceEnum> dices;
        public List<int> diceResults;
        public int minDiceValue;
        public int maxDiceValue;
        public Stats stats;

        public object Clone()
        {
            return MemberwiseClone();
        }
    }

    [Serializable]
    public class TreasureData : RoomBaseData, ICloneable
    {
        public List<Prize> prizes;

        public object Clone()
        {
            return MemberwiseClone();
        }
    }

    [Serializable]
    public class Prize
    {
        public string id;
        public int amount;
    }

    [Serializable]
    public class TrapData : RoomBaseData, ICloneable
    {
        public TrapFloor[] TrapMatrix;

        public object Clone()
        {
            return MemberwiseClone();
        }
    }

    [Serializable]
    public class TrapFloor
    {
        public TrapOptions[] Traps;
    }

    [Serializable]
    public class NPCData : RoomBaseData, ICloneable
    {
        /// <summary> The same as an addressable reference ID </summary>
        public string npcID;

        public string displayName;
        
        /// <summary>
        /// The minigames directly associated with tihs NPCData. 
        /// Set Null or empty to use every minigame related with the MPCRoom
        /// </summary>
        public MinigameType[] npcMinigamesTypes;

        /// <summary> The title of the conversation. Tihs is used like an id to search in DialogueDatabase </summary>
        public ConversationModel[] conversationsModels;

        public object Clone() => MemberwiseClone();

        /// <summary>  Contains the necessaries conversation variables in each dialogue route </summary>
        [Serializable]
        public class ConversationModel
        {
            public string title;
            public HurtRewardModel hurtNPCRewardModel;
            public HelpRewardModel helpPlayerRewardModel;

            /// <summary> Get one of the possibilities reward before to help the NPC </summary>
            [Serializable]
            public struct HurtRewardModel
            {
                public byte minCoins;
                public byte maxCoins;
            }

            /// <summary> Get one of the possibilities reward before to help the NPC </summary>
            [Serializable]
            public class HelpRewardModel
            {
                // Possibility 1: Get Coins
                public int coinsToGet = 2;

                // Possibility 2: Get Item(s)
                public string itemID;
                public int itemQuantity;

                // TODO: 
            }
        }
    }

    [Serializable]
    public class CombatData : RoomBaseData//, ICloneable
    {
        public int minEnemyAmount;
        public EnemyData[] Enemies;
        public EnemyData[] CurrentEnemies;

        //public object Clone()
        //{
        //    return MemberwiseClone();
        //}
    }

    [Serializable]
    public class CombatResponse
    {
        public RoomData roomData;
        public PlayerData playerData;
        public DiceResponse[] diceResults;
        public bool isVictory;
    }

    [Serializable]
    public class DiceResponse
    {
        public int diceResult;
        public int faceResult;
        public bool isCritic;
    }

    [Serializable]
    public class Stats : ICloneable
    {
        public int health;
        public int speed;

        public int luck;

        public bool isAlive = true;

        // public int damage;
        // public int intuition;
        // public int armor;
        public object Clone()
        {
            return MemberwiseClone();
        }
    }

    [Serializable]
    public class DiceDB
    {
        public Dice[] dices;
    }

    [Serializable]
    public struct Dice
    {
        public string id;
        public int[] values;
        public string[] specialEffect;
    }

    /// <summary> Class that contains all info about the minigames of DiceTower </summary>
    [Serializable]
    public class MinigameDatabase : ICloneable
    {
        public MinigameData[] minigameDatas;
        public MinigameRoom[] minigameRooms;

        public const string DATABASE_ID = "MinigameDB";
        public object Clone() => MemberwiseClone();

        /// <summary> Contains the basic and the specific data information about one minigame </summary>
        [Serializable]
        public class MinigameData
        {
            public string minigameEnumName;
            public string minigameName;

            public RockPaperScissorModel rockPaperScissorModel;
            public TilesAndTrapsModel tileAndTrapsModel;
            public TheStrawWarriorsModel theStrawWarriorsModel;

            #region Minigames Models

            [Serializable] public abstract class MinigameModel {
                public abstract string ID { get; }
            }

            [Serializable] public class RockPaperScissorModel : MinigameModel {
                public override string ID => "RockPaperScissor";
                public float duration;
            }
            
            [Serializable] public class TilesAndTrapsModel : MinigameModel {
                public override string ID => "TilesAndTraps";
                public byte matrixLenght = 3;
            }

            [Serializable] public class TheStrawWarriorsModel : MinigameModel {
                public override string ID => "TheStrawWarriors";
                public byte bombWarriors = 1;
                public WarriorsGrid warriorsGrid;
                public WarriorsDefeatedPrizeModel[] warriorsDefeatedPrizeModels;

                [Serializable] public struct WarriorsGrid {
                    public byte widthCount, heightCount;

                    public byte WarriorsCount() => (byte)(widthCount * heightCount);
                    public void SetWarriorsGrid(Vector2 _dimension) {
                        // Set the X axies the dimensioon that could be minimum 2 and the Y axies could be 1 as normally
                        widthCount = (byte)(_dimension.X >= 2 ? _dimension.X : 2);
                        heightCount = (byte)(_dimension.Y >= 1 ? _dimension.Y : 1);
                    }
                }

                [Serializable] public class WarriorsDefeatedPrizeModel {
                    public byte defeatRequiredQuantity;
                    public int coinsPrize;
                }
            }

            #endregion Minigames Models
        }

        /// <summary> Information of all the minigameType that could be in the room </summary>
        [Serializable]
        public class MinigameRoom
        {
            public RoomType minigameRoomType;
            public MinigameType[] minigamesTypes;
        }

    }

    [Serializable]
    public class MinigameRewardModel : ICloneable{
        public RewardType RewardType;
        public int Quantity;

        /// <summary> Only valid if the RewardType is an item. The type of the item won </summary> .
        public ItemType itemType;

        public object Clone() => MemberwiseClone();
    }

    [Serializable]
    public class MinigameResultData {
        public MinigameType MinigameType;
        public MinigameResult MinigameResult;
    }
}