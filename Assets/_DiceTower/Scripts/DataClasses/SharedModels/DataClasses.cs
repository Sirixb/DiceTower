using System;
using System.Collections.Generic;
using _DiceTower.Scripts.DataClasses.SharedModels;

namespace _DiceTower.Scripts.DataClasses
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
        public List<int> connections;
        public int cost;

        public object Clone()
        {
            return (RoomData)MemberwiseClone();
        }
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
        public CharacterData characterData;
        public List<string> equippedDices;
        public List<Equipment> equipments;

        public PlayerData() //(CharacterData characterData)
        {
            //this.characterData = characterData;
            this.equippedDices = new List<string>();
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
        public List<DiceEnum> dices;
        public List<int> diceResults;
        public Stats stats;

        public object Clone()
        {
            return MemberwiseClone();
        }
    }

    [Serializable]
    public class TreasureData : ICloneable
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
    public class TrapData : ICloneable
    {
        public object Clone()
        {
            return MemberwiseClone();
        }
    }

    [Serializable]
    public class NPCData : ICloneable
    {
        public string ID { get; private set; }
        public string DisplayName { get; private set; }

        public string SpriteID { get; private set; }
        // TODO: Add some dialogue database

        public object Clone() => MemberwiseClone();
    }

    [Serializable]
    public class CombatData : ICloneable
    {
        public EnemyData[] Enemies;
        public EnemyData[] BetEnemies;

        public object Clone()
        {
            return MemberwiseClone();
        }
    }

    [Serializable]
    public class CombatResponse
    {
        public int[] diceResults;
        public int[] faceResults;
        public bool isVictory;
    }

    [Serializable]
    public class Stats : ICloneable
    {
        public int health;
        public int speed;

        public int luck;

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
}