using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using _DiceTower.Scripts.DataClasses;
using _DiceTower.Scripts.DataClasses.SharedModels;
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
        private DataBaseManager _dataBase;

        [SerializeField] private ParticleSystem particleSystem;
        private readonly WaitForSeconds _waitForSeconds = new WaitForSeconds(1);
        [SerializeField] private DiceEnemySelectionUI diceEnemySelectionUI;
        private List<int> _currentDiceValues;
        private bool _isVictory = false;
        [SerializeField] private CombatUI combatUI;
        [SerializeField] private DiceRoller diceRoller;
        private bool _isBetAccepted;

        protected override void Awake()
        {
            base.Awake();
            _dataBase = ServiceLocator.Instance.GetService<DataBaseManager>();
            _enemies = new List<EnemyController>();
        }


        public override void SetRoom(RoomData roomData, PlayerData playerData, int floor, int roomIndex)
        {
            base.SetRoom(roomData, playerData, floor, roomIndex);

            _uiHandler.ShowView("Combat");
            ReleaseAllEnemies();
            //THIS SHOULD BE SERVER SIDE
            ThrowEnemyDices(roomData.CombatData.Enemies);
            ThrowEnemyDices(roomData.CombatData.BetEnemies);

            combatUI.SetCharacterHealth(_playerData.gold, _playerData.gold);
            _currentDiceValues = new List<int>();
            diceEnemySelectionUI.Set(_roomData.CombatData.Enemies,
                Array.Empty<int>()); //, _playerData.characterData.stats.intuition);
            diceEnemySelectionUI.OnCardOderChanged -= ChangeDiceOrder;
            diceEnemySelectionUI.OnCardOderChanged += ChangeDiceOrder;
            SpawnEnemies();
            combatUI.OnRollDiceButton -= AskServerDices;
            combatUI.OnRollDiceButton += AskServerDices;
            // Some time to see the combar room
            Invoke(nameof(SetBet), 2);
            //SetBet();
        }

        protected override void SetBet()
        {
            _uiHandler.ShowView("Bet");
            betController.Config(
                _descriptionText: $"Do you want to increase the amount of enemies?");
            betController.BindOnAcceptAction(AcceptBet);
        }

        protected override void AcceptBet(bool isAccepted)
        {
            _uiHandler.ShowView("Combat");
            _isBetAccepted = isAccepted;
            if (isAccepted)
            {
                List<EnemyData> enemyDatas = new List<EnemyData>();
                enemyDatas.AddRange(_roomData.CombatData.Enemies);
                enemyDatas.AddRange(_roomData.CombatData.BetEnemies);

                SpawnBetEnemies();
                diceEnemySelectionUI.Set(enemyDatas.ToArray(),
                    Array.Empty<int>()); //,_playerData.characterData.stats.intuition);
            }
        }

        public override void Calculate(List<int> ints)
        {
            if (ints.Count <= 0) return;
            diceEnemySelectionUI.ShowEnemyValues(true);
//TODO CALCULATE MUST BE RAN BY SERVER
            StartCoroutine(CalculateAndKillEnemies(_currentDiceValues));
        }


        //THIS SHOULD BE SERVER SIDE HERE WE ONLY SHOW THE RESULTS

        private IEnumerator CalculateAndKillEnemies(List<int> diceValues)
        {
            //TODO THIS IS SERVER SIDE
            //int gold = _playerData.gold;

            int j = 0;
            for (int i = 0; i < _enemies.Count; i++)
            {
                int diceAmount = _enemies[i].CurrentEnemyData.dices.Count;
                if (diceAmount <= 0)
                {
                    diceAmount = 1;
                }

                for (int k = 0; k < diceAmount; k++)
                {
                    //CRITICS SERVER SIDE
                    if (false) //(_playerData.characterData.stats.luck > Random.Range(0, 100))
                    {
                        diceValues[j] *= 2;
                        diceEnemySelectionUI.AnimateDiceCard(j, diceValues[j], true);
                    }
                    else
                    {
                        diceEnemySelectionUI.AnimateDiceCard(j, diceValues[j], false);
                    }

                    int difference = diceValues[j] - _enemies[i].CurrentEnemyData.diceResults[k];

                    _playerData.gold += difference;
                    if (_playerData.gold < 0)
                    {
                        _playerData.gold = 0;
                    }

                    combatUI.SetCharacterHealth(_playerData.gold, _playerData.gold);
                    if (difference >= 0)
                    {
                        _enemies[i].CurrentEnemyData.stats.health -= 1 + difference;
                        diceEnemySelectionUI.UpdateEnemyCard(i, _enemies[i].CurrentEnemyData);
                        if (_enemies[i].CurrentEnemyData.stats.health <= 0)
                        {
                            KillEnemy(_enemies[i]);
                            i--;
                            j++;
                            yield return _waitForSeconds;
                            break;
                        }
                    }

                    j++;
                    yield return _waitForSeconds;
                }
            }

            if (_isVictory)
            {
                Victory();
            }
            else
            {
                Defeated();
                //SET TO REROLL SHOULD BE CALL AFTER THE PLAYER PURCHASE A REROLL
                combatUI.SetCharacterHealth(_playerData.gold, _playerData.gold);
                SetToReroll();
            }
        }

        public void SetToReroll()
        {
            diceRoller.ReleaseDices();
            _currentDiceValues = new List<int>();
            diceEnemySelectionUI.ShowDices(_currentDiceValues.ToArray());
            List<EnemyData> enemyData = new List<EnemyData>();
            for (int i = 0; i < _enemies.Count; i++)
            {
                enemyData.Add(_enemies[i].CurrentEnemyData);
            }

            diceEnemySelectionUI.ShowEnemies(enemyData); //, _playerData.characterData.stats.intuition);
            combatUI.ActiveRollDices(true);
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
            //enemyController.Release();
            _enemies.Remove(enemyController);
            enemyController.gameObject.SetActive(false);
        }

        public void SpawnEnemies()
        {
            for (int i = 0; i < _roomData.CombatData.Enemies.Length; i++)
            {
                if (i < positions.Length)
                {
                    _enemies.Add(_poolManager
                        .Spawn<EnemyController>(_roomData.CombatData.Enemies[i].enemyID, positions[i].position, null));
                    _enemies[^1].SetEnemy(_roomData.CombatData.Enemies[i]);
                }
            }
        }

        private void ThrowEnemyDices(EnemyData[] enemyData)
        {
            for (int i = 0; i < enemyData.Length; i++)
            {
                if (enemyData[i].dices == null || enemyData[i].dices.Count == 0)
                {
                    enemyData[i].dices = new List<DiceEnum>() { DiceEnum.EnemyBasic };
                }

                enemyData[i].diceResults = new List<int>();
                for (int j = 0; j < enemyData[i].dices.Count; j++)
                {
                    Dice dice = _dataBase.GetDice(enemyData[i].dices[j].ToString());
                    enemyData[i].diceResults.Add(dice.values[Random.Range(0, dice.values.Length)]);
                }
            }
        }

        public void SpawnBetEnemies()
        {
            if (_enemies.Count < _roomData.CombatData.Enemies.Length + _roomData.CombatData.BetEnemies.Length)
                for (int i = 0; i < _roomData.CombatData.BetEnemies.Length; i++)
                {
                    if (_roomData.CombatData.Enemies.Length + i < positions.Length)
                    {
                        _enemies.Add(_poolManager.Spawn<EnemyController>(_roomData.CombatData.BetEnemies[i].enemyID,
                            positions[_roomData.CombatData.Enemies.Length + i].position,
                            null).GetComponent<EnemyController>());
                        _enemies[^1].SetEnemy(_roomData.CombatData.BetEnemies[i]);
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

        public void AskServerDices()
        {
            Dictionary<string, object> dictionary = new Dictionary<string, object>();
            dictionary.Add("isBet", _isBetAccepted);
            _requestHandler.SendRequest<CombatResponse>("Combat", dictionary, OnDiceReceived);
        }

        private void OnDiceReceived(CombatResponse response)
        {
            _isVictory = response.isVictory;
            RollDices(response.diceResults.ToList(), response.faceResults.ToList());
        }

        private void RollDices(List<int> diceResult, List<int> currentDiceFaces)
        {
            _currentDiceValues = diceResult;
            //THIS FOR IS JUST FOR VISUAL
            List<Dice> dices = new List<Dice>();
            for (int i = 0; i < currentDiceFaces.Count; i++)
            {
                Dice dice = new Dice();
                if (i < _playerData.equippedDices.Count)
                {
                    dice = _dataBase.GetDice(_playerData.equippedDices[i]);
                }
                else
                {
                    dice = _dataBase.GetDice("Classic");
                }

                dices.Add(dice);
            }

            diceRoller.SetDices(dices, currentDiceFaces);
            diceRoller.Roll();


            Invoke(nameof(ShowDiceValue), 2);
            //Invoke(nameof(Calculate), 4);
        }

        private void ShowDiceValue()
        {
            ShowDiceValues(_currentDiceValues.ToArray());
        }

        public void ChangeDiceOrder(int Dice1Index, int Dice2Index)
        {
            //CHANGE DICE ORDER IS DEACTIVATED UNTIL THE GAME REQUIRES IT
            // if (Dice1Index != Dice2Index)
            // {
            //     (_currentDiceValues[Dice1Index], _currentDiceValues[Dice2Index]) = (_currentDiceValues[Dice2Index],
            //         _currentDiceValues[Dice1Index]);
            //     ShowDiceValues(_currentDiceValues.ToArray());
            // }
        }
    }
}