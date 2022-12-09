using System;
using UnityEngine.Serialization;

[Serializable]
public class RoomData
{
    public RoomType RoomType;
    public EnemyData[] Enemies;
    public EnemyData[] BetEnemies;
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