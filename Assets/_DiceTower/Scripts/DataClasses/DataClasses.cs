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
    }
    [Serializable]
    public class TowerLayer
    {
        public List<RoomData> RoomData;
    }
    [Serializable]
    public class CharacterData
    {
        public int health;
    }

    [Serializable]
    public class EnemyData
    {
        public string enemyID;
        public int diceResult;
    }
}