using System;
using System.Collections;
using System.Collections.Generic;
using _DiceTower.Scripts.DataClasses;
using _DiceTower.Scripts.GameplayScripts.Dices;
using _DiceTower.Scripts.GameplayScripts.GameplayUIScripts;
using _DiceTower.Scripts.Utilities;
using Timba.Patterns;
using UnityEngine;
using Random = UnityEngine.Random;

namespace _DiceTower.Scripts.GameplayScripts
{
    public class CombatRoom : DiceRoomController
    {
        [SerializeField] private Transform[] positions;
        private List<EnemyController> _enemies;
        private PoolManager _poolManager;
        private DataBaseManager _dataBase;

        [SerializeField] private ParticleSystem particleSystem;
        private readonly WaitForSeconds _waitForSeconds = new WaitForSeconds(1);
        [SerializeField] private DiceEnemySelectionUI diceEnemySelectionUI;
        private List<int> _currentDiceValues;
        [SerializeField] private CombatUI combatUI;
        [SerializeField] private DiceRoller diceRoller;

        private void Awake()
        {
            _poolManager = ServiceLocator.Instance.GetService<PoolManager>();
            _dataBase = ServiceLocator.Instance.GetService<DataBaseManager>();
            _enemies = new List<EnemyController>();
        }

        public override void SetRoom(RoomData roomData, PlayerData playerData, int roomIndex)
        {
            _roomData = roomData;
            _playerData = playerData;
            _roomIndex = roomIndex;
            combatUI.SetCharacterHealth(_playerData.characterData.stats.health, _playerData.characterData.stats.health);
            _currentDiceValues = new List<int>();
            diceEnemySelectionUI.Set(_roomData.Enemies, Array.Empty<int>(), _playerData.characterData.stats.intuition);
            diceEnemySelectionUI.OnCardOderChanged -= ChangeDiceOrder;
            diceEnemySelectionUI.OnCardOderChanged += ChangeDiceOrder;
            SpawnEnemies();
            combatUI.OnRollDiceButton += RollDices;
            // Some time to see the combar room
            Invoke(nameof(SetBet), 2);
            //SetBet();
        }

        public override void AcceptBet(bool isAccepted)
        {
            if (isAccepted)
            {
                List<EnemyData> enemyDatas = new List<EnemyData>();
                enemyDatas.AddRange(_roomData.Enemies);
                enemyDatas.AddRange(_roomData.BetEnemies);

                SpawnBetEnemies();
                diceEnemySelectionUI.Set(enemyDatas.ToArray(), Array.Empty<int>(),
                    _playerData.characterData.stats.intuition);
            }
        }

        public override void Calculate(List<int> ints)
        {
            if (ints.Count <= 0) return;
            diceEnemySelectionUI.ShowEnemyValues(true);
            StartCoroutine(CalculateAndKillEnemies(_currentDiceValues));
        }

        private IEnumerator CalculateAndKillEnemies(List<int> diceValues)
        {
            //TODO THIS IS SERVER SIDE
            int health = _playerData.characterData.stats.health;
            int gold = 0;
            Debug.Log($"Values Length {diceValues.Count}");
            Debug.Log($"Dices Length {diceValues.Count}");
            for (int i = 0; i < _enemies.Count; i++)
            {
                //CRITICS SERVER SIDE
                if (_playerData.characterData.stats.luck > Random.Range(0, 100))
                {
                    diceValues[i] *= 2;
                    diceEnemySelectionUI.AnimateDiceCard(i, diceValues[i], true);
                }
                else
                {
                    diceEnemySelectionUI.AnimateDiceCard(i, diceValues[i], false);
                }

                int difference = diceValues[i] - _enemies[i].GetEnemyData().diceResult;
                yield return _waitForSeconds;
                if (difference >= 0)
                {
                    if (_enemies[i].GetEnemyData().enemyType == EnemyType.Special)
                    {
                        _enemies[i].GetEnemyData().stats.health -= difference;
                        if (_enemies[i].GetEnemyData().stats.health <= 0)
                        {
                            KillEnemy(_enemies[i]);
                        }
                    }
                    else
                    {
                        KillEnemy(_enemies[i]);
                    }
                    
                    gold += difference;
                }
                else
                {
                    difference += _playerData.characterData.stats.armor;
                    if (difference < 0)
                    {
                        health += difference;
                        combatUI.SetCharacterHealth(health, _playerData.characterData.stats.health);
                    }
                }
            }

            if (health <= 0)
            {
                Defeated();
            }
            else
            {
                Victory();
                ReleaseAllEnemies();
            }
        }

        public override void ShowDiceValues(int[] diceResults)
        {
            base.ShowDiceValues(diceResults);
            diceEnemySelectionUI.ShowDices(diceResults);
        }

        private void KillEnemy(EnemyController enemyController)
        {
            particleSystem.transform.position = enemyController.transform.position;
            particleSystem.Emit(1000);
            enemyController.gameObject.SetActive(false);
        }

        public void SpawnEnemies()
        {
            for (int i = 0; i < _roomData.Enemies.Length; i++)
            {
                if (i < positions.Length)
                {
                    _enemies.Add(_poolManager.Spawn(_roomData.Enemies[i].enemyID, positions[i].position, null)
                        .GetComponent<EnemyController>());
                    _enemies[^1].SetEnemy(_roomData.Enemies[i]);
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
                        _enemies[^1].SetEnemy(_roomData.BetEnemies[i]);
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

            _enemies = new List<EnemyController>();
        }

        private void RollDices()
        {
            //TODO REMOVE THIS, THIS IS JUST FOR LOCAL TESTING PURPOSES
            if (_currentDiceValues.Count > 0) return;
            int extraDices = _playerData.characterData.stats.speed / 10;
            List<int> currentDiceFaces = new List<int>();
            for (int i = 0; i < GetEnemiesAmount() + extraDices; i++)
            {
                int faceIndex = UnityEngine.Random.Range(0, 6);
                currentDiceFaces.Add(faceIndex);


                //This code gets the specific dice values of the different type of dices
                Dice dice;
                if (i < _playerData.equippedDices.Count)
                {
                    dice = _dataBase.GetDice(_playerData.equippedDices[i]);
                }
                else
                {
                    dice = _dataBase.GetDice("Classic");
                }

                _currentDiceValues.Add(dice.values[faceIndex]);
            }

            //diceRoller.SetDiceFaces(_playerData.equippedDices);
            diceRoller.SetDices(currentDiceFaces);
            diceRoller.Roll();


            for (int i = 0; i < _currentDiceValues.Count; i++)
            {
                _currentDiceValues[i] += _playerData.characterData.stats.damage;
            }

            Invoke(nameof(ShowDiceValue), 2);
            //Invoke(nameof(Calculate), 4);
        }

        private void ShowDiceValue()
        {
            ShowDiceValues(_currentDiceValues.ToArray());
        }

        public void ChangeDiceOrder(int Dice1Index, int Dice2Index)
        {
            if (Dice1Index != Dice2Index)
            {
                (_currentDiceValues[Dice1Index], _currentDiceValues[Dice2Index]) = (_currentDiceValues[Dice2Index],
                    _currentDiceValues[Dice1Index]);
                ShowDiceValues(_currentDiceValues.ToArray());
            }
        }
    }
}