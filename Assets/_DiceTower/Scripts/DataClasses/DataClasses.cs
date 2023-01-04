using System;
using System.Collections.Generic;
using UnityEngine.Serialization;

namespace _DiceTower.Scripts.DataClasses
{
    [Serializable]
    public class RoomData
    {
        public RoomType RoomType;
        public EnemyData[] Enemies;
        public EnemyData[] BetEnemies;
        public string NPC;
        public List<int> connections;
    }

    [Serializable]
    public class TowerLayer
    {
        public List<RoomData> RoomData;
    }

    [Serializable]
    public class CharacterData
    {
        public Stats stats;
    }

    [Serializable]
    public class EnemyData
    {
        public string enemyID;
        public int diceResult;
        public Stats stats;
    }
    
    [Serializable]
    public class Stats
    {
        public int health;
        public int armor;
        public int speed;
        public int luck;
        public int damage;
        public int intuition;
    }
}