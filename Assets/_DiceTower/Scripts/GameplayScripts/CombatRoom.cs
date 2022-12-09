using System;
using System.Collections;
using System.Collections.Generic;
using Timba.Patterns;
using UnityEngine;

public class CombatRoom : DiceRoomController
{
    [SerializeField] private Transform[] positions;
    private List<EnemyController> _enemies;
    private PoolManager _poolManager;

    private void Awake()
    {
        _poolManager = ServiceLocator.Instance.GetService<PoolManager>();
        _enemies = new List<EnemyController>();
    }

    public override void SetRoom(RoomData roomData, CharacterData characterData)
    {
        _roomData = roomData;
        _characterData = characterData;
        SpawnEnemies();

        // Some time to see the combar room
        Invoke(nameof(SetBet), 2);
        //SetBet();
    }

    public override void AcceptBet(bool isAccepted)
    {
        if (isAccepted)
        {
            SpawnBetEnemies();
        }
    }

    public override void Calculate(List<int> ints)
    {
        int health = _characterData.health;
        int gold = 0;
        for (int i = 0; i < _roomData.Enemies.Length; i++)
        {
            int difference = ints[i] - _enemies[i].GetEnemyData().diceResult;
            if (difference > 0)
            {
                gold += difference;
            }
            else
            {
                health += difference;
            }
        }

        if (health <= 0)
        {
            Defeated();
        }
        else
        {
            Victory();
        }
    }

    public void SpawnEnemies()
    {
        for (int i = 0; i < _roomData.Enemies.Length; i++)
        {
            if (i < positions.Length)
            {
                _enemies.Add(_poolManager.Spawn(_roomData.Enemies[i].enemyID, positions[i].position, null)
                    .GetComponent<EnemyController>());
                _enemies[_enemies.Count - 1].SetEnemy(_roomData.Enemies[i]);
            }
        }
    }

    public void SpawnBetEnemies()
    {
        if (_enemies.Count < _roomData.Enemies.Length + _roomData.BetEnemies.Length)
            for (int i = 0; i < _roomData.BetEnemies.Length; i++)
            {
                if (_roomData.Enemies.Length + i < positions.Length)
                {
                    _enemies.Add(_poolManager.Spawn(_roomData.BetEnemies[i].enemyID,
                        positions[_roomData.Enemies.Length + i].position,
                        null).GetComponent<EnemyController>());
                    _enemies[_enemies.Count - 1].SetEnemy(_roomData.BetEnemies[i]);
                }
            }
    }

    public override int GetEnemiesAmount()
    {
        return _enemies.Count;
    }

    private void ReleaseAllEnemies()
    {
        for (int i = 0; i < _enemies.Count; i++)
        {
            _enemies[i].Release();
        }
    }
}