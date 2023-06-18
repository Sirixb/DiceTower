using DiceTower.Dices;
using DiceTowerNew;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DiceTower
{
    [Obsolete]
    public class CombatRoom_old : RoomBase_old
    {
        [SerializeField] private Transform[] positions;
        //private DataBaseManager DatabaseManager;

        [SerializeField] private new ParticleSystem particleSystem;
        private readonly WaitForSeconds _waitForSeconds = new WaitForSeconds(1);
        [SerializeField] private DiceEnemySelectionUI diceEnemySelectionUI;
        // [SerializeField] private BetRewardView _betRewardView;
        private bool _isVictory = false;
        [SerializeField] private CombatUI combatUI;
        [SerializeField] private DiceRoller diceRoller;
        private bool _isBetAccepted;
        private int _enemyMaxHealth;
        private int _characterMaxHealth;

        public List<EnemyController> _enemies;
        public List<DiceResponse> _diceResponses;

        protected override void Awake()
        {
            base.Awake();
            //DatabaseManager = ServiceLocator.Instance.GetService<DataBaseManager>();
            _enemies = new List<EnemyController>();
        }

        public override void InitDependencies(PoolManager poolManager, 
            UIHandler uiHandler,
            BetUIControl betController, 
            IRequestHandler requestHandler, 
            AssetsManager assetManager, 
            DataBaseManager databaseManager)
        {
            base.InitDependencies(poolManager, uiHandler, betController, requestHandler, assetManager, databaseManager);

            // diceRoller.InitDependencies(poolManager);
        }
        public override void SetRoom(RoomData roomData, PlayerData playerData, int floor, int roomIndex)
        {
            base.SetRoom(roomData, playerData, floor, roomIndex);

            _uiHandler.ShowView("Combat");
            ReleaseAllEnemies();

            _enemyMaxHealth = GetEnemiesTotalHealth(roomData.CombatData.CurrentEnemies);
            _characterMaxHealth = playerData.gold;
            combatUI.SetUI(_roomData.RoomType == RoomType.Boss);
            combatUI.SetCharacterGold(_playerData.gold);
            combatUI.SetValues(playerData.health);
            combatUI.SetBossHealth(GetEnemiesTotalHealth(roomData.CombatData.CurrentEnemies), _enemyMaxHealth);
            _diceResponses = new List<DiceResponse>();
            diceEnemySelectionUI.Set(_roomData.CombatData.CurrentEnemies);
            // _betRewardView.CreateBets(_roomData.CombatData.CurrentEnemies.Length);
            diceEnemySelectionUI.OnCardOderChanged -= ChangeDiceOrder;
            diceEnemySelectionUI.OnCardOderChanged += ChangeDiceOrder;
            diceEnemySelectionUI.OnAllCardsPaired -= OnAllCardsPairedHanlder;
            diceEnemySelectionUI.OnAllCardsPaired += OnAllCardsPairedHanlder;
            SpawnEnemies();
            _isVictory = false;
            combatUI.OnRollDiceButton -= OnRollDicesHandler;
            combatUI.OnRollDiceButton += OnRollDicesHandler;
        }

        public override void PlayRoom() =>
            // Some time to see the combar room
            Invoke(nameof(SetBet), 2);

        private int GetEnemiesTotalHealth(EnemyData[] enemyData)
        {
            int m = 0;
            for (int i = 0; i < enemyData.Length; i++)
            {
                if (enemyData[i].stats.isAlive)
                {
                    m += enemyData[i].stats.health;
                }
            }

            return m;
        }

        protected override void SetBet()
        {
            _uiHandler.ShowView("Bet");
            //_betController.Show(descriptionText: $"Double your bet?");
            _betController.UnBindOnAcceptAction(AcceptBet);
            _betController.BindOnAcceptAction(AcceptBet);
        }

        protected override void AcceptBet(bool isAccepted)
        {
            _uiHandler.ShowView("Combat");
            _isBetAccepted = isAccepted;
            if (isAccepted)
            {

                foreach (EnemyData enemy in _roomData.CombatData.CurrentEnemies)
                {
                    int diceValue = enemy.diceResults[^1] + 2 >= 6 ? 6 : enemy.diceResults[^1] + 2;
                    enemy.diceResults[^1] = diceValue;
                }

                // SpawnBetEnemies();
                diceEnemySelectionUI.Set(_roomData.CombatData.CurrentEnemies);
                // _betRewardView.CreateBets(enemyDatas.Count);
                combatUI.SetBossHealth(GetEnemiesTotalHealth(_roomData.CombatData.CurrentEnemies), _enemyMaxHealth);
            }
        }

        //public void Calculate()
        //{
        //    if (_diceResponses.Count <= 0) return;
        //    diceEnemySelectionUI.ShowEnemyValues(true);
        //    //TODO CALCULATE MUST BE RAN BY SERVER
        //    StartCoroutine(CalculateAndKillEnemies(_diceResponses));
        //}

        private void OnAllCardsPairedHanlder(List<DiceEnemySelectionUI.PairedCards> pairedCardsList)
        {
            if (_diceResponses.Count <= 0) return;
            diceEnemySelectionUI.ShowEnemyValues(true);
            SortPairedCards(pairedCardsList);
            StartCoroutine(CalculateAndKillEnemies2(pairedCardsList));
        }

        private void SortPairedCards(List<DiceEnemySelectionUI.PairedCards> pairedCardsList)
        {
            for (var i = 0; i < pairedCardsList.Count; i++)
            {
                DiceEnemySelectionUI.PairedCards pairedCards = pairedCardsList[i];
                pairedCards.diceCard.transform.SetSiblingIndex(pairedCards.enemyCard.transform.GetSiblingIndex());
            }
        }

        private IEnumerator CalculateAndKillEnemies2(List<DiceEnemySelectionUI.PairedCards> pairedCardsList)
        {
            for (var index = 0; index < pairedCardsList.Count; index++)
            {
                DiceEnemySelectionUI.PairedCards pair = pairedCardsList[index];
                EnemyCard enemyCard = pair.enemyCard;
                DiceCard diceCard = pair.diceCard;
                EnemyController enemyController =
                    _enemies.Find(x => x.CurrentEnemyData.enemyID == enemyCard._enemyData.enemyID);

                if (diceCard.diceResponse.isCritic)
                {
                    diceCard.diceResponse.diceResult *= 2;
                }

                diceCard.ShowAnimation();

                int difference = diceCard.diceResponse.diceResult - enemyCard._enemyData.diceResults[^1];

                // _betRewardView.SetBetCardState(index, difference >= 0);

                if (difference < 0)
                {
                    Debug.Log($"Player Lost {difference} HP");

                    // Player Lost the roll
                    // Hit player HP
                    combatUI.SetPlayerDamageReceived(Math.Abs(difference));
                }
                else
                {
                    Stats enemyStats = enemyController.CurrentEnemyData.stats;

                    Debug.Log(
                        $"{enemyController.CurrentEnemyData.enemyID} Current HP: {enemyStats.health} - Lost {1 + difference} HP");
                    // Player Won the roll
                    enemyStats.health -= 1 + difference;
                    if (enemyStats.health <= 0)
                    {
                        enemyStats.isAlive = false;
                        enemyCard.SetDeadState(true);
                        KillEnemy(enemyController);
                        Debug.Log($"Enemy: {enemyController.CurrentEnemyData.enemyID} Died");
                    }

                    Debug.Log($"{enemyController.CurrentEnemyData.enemyID} New HP: {enemyStats.health}");
                    enemyCard.UpdateStats(enemyController.CurrentEnemyData);
                    diceEnemySelectionUI.UpdateEnemyCard(enemyCard.cardIndex, enemyController.CurrentEnemyData);
                }

                yield return _waitForSeconds;
            }

            List<EnemyData> enemyData = new List<EnemyData>();
            for (int i = 0; i < _enemies.Count; i++)
            {
                if (_enemies[i].CurrentEnemyData.stats.isAlive)
                {
                    enemyData.Add(_enemies[i].CurrentEnemyData);
                }
            }
            diceEnemySelectionUI.ShowEnemies(enemyData);
            // _betRewardView.CreateBets(enemyData.Count);

            diceEnemySelectionUI.ResetAllSelections();
            diceEnemySelectionUI.SetAllDiceCards(false);
            combatUI.ActiveRollDices(true);
            diceRoller.ReleaseDices();

            if (enemyData.Count == 0)
            {
                Debug.Log($"Victory!");
                ResetRoom();
            }

            yield return null;
        }

        //THIS SHOULD BE SERVER SIDE HERE WE ONLY SHOW THE RESULTS

        //[Obsolete]
        //private IEnumerator CalculateAndKillEnemies(List<DiceResponse> diceResponse)
        //{
        //    //TODO THIS IS SERVER SIDE
        //    //int gold = _playerData.gold;
        //    List<EnemyData> enemiesList = new List<EnemyData>();
        //    for (int i = 0; i < _enemies.Count; i++)
        //    {
        //        enemiesList.Add(_enemies[i].CurrentEnemyData);
        //    }

        //    int j = 0;
        //    for (int i = 0; i < _enemies.Count; i++)
        //    {
        //        int diceAmount = _enemies[i].CurrentEnemyData.dices.Count;
        //        if (diceAmount <= 0)
        //        {
        //            diceAmount = 1;
        //        }

        //        for (int k = 0; k < diceAmount; k++)
        //        {
        //            if (diceResponse[j].isCritic)
        //            {
        //                diceResponse[j].diceResult *= 2;
        //                diceEnemySelectionUI.AnimateDiceCard(j, diceResponse[j], true);
        //            }
        //            else
        //            {
        //                diceEnemySelectionUI.AnimateDiceCard(j, diceResponse[j], false);
        //            }

        //            int difference = diceResponse[j].diceResult - _enemies[i].CurrentEnemyData.diceResults[k];

        //            if (_roomData.RoomType == RoomType.Boss)
        //            {
        //                if (difference < 0)
        //                {
        //                    _playerData.health += difference;
        //                    if (_playerData.health < 0)
        //                    {
        //                        _playerData.health = 0;
        //                    }
        //                }

        //                combatUI.SetPlayerDamageReceived(_playerData.health);
        //            }
        //            else
        //            {
        //                _playerData.gold += difference;
        //                if (_playerData.gold < 0)
        //                {
        //                    _playerData.gold = 0;
        //                }

        //                combatUI.SetCharacterGold(_playerData.gold);
        //            }

        //            if (difference >= 0)
        //            {
        //                _enemies[i].CurrentEnemyData.stats.health -= 1 + difference;
        //                diceEnemySelectionUI.UpdateEnemyCard(i, _enemies[i].CurrentEnemyData);

        //                combatUI.SetBossHealth(GetEnemiesTotalHealth(enemiesList.ToArray()), _enemyMaxHealth);
        //                if (_enemies[i].CurrentEnemyData.stats.health <= 0)
        //                {
        //                    // KillEnemy(_enemies[i]);
        //                    i--;
        //                    j++;
        //                    yield return _waitForSeconds;
        //                    break;
        //                }
        //            }

        //            j++;
        //            yield return _waitForSeconds;
        //        }
        //    }

        //    if (_isVictory)
        //    {
        //        CompleteRoom();
        //    }
        //    else
        //    {
        //        if (_roomData.RoomType == RoomType.Combat)
        //        {
        //            Defeated();
        //        }

        //        if (_roomData.RoomType == RoomType.Boss && _playerData.health <= 0)
        //        {
        //            Defeated();
        //        }

        //        //SET TO REROLL SHOULD BE CALL AFTER THE PLAYER PURCHASE A REROLL
        //        combatUI.SetCharacterGold(_playerData.gold);
        //        SetToReroll();
        //    }
        //}

        public void SetToReroll()
        {
            diceRoller.ReleaseDices();
            List<DiceResponse> diceResponses = new List<DiceResponse>();
            diceEnemySelectionUI.ShowDices(diceResponses);
            List<EnemyData> enemyData = new List<EnemyData>();
            for (int i = 0; i < _enemies.Count; i++)
            {
                if (_enemies[i].CurrentEnemyData.stats.isAlive)
                {
                    enemyData.Add(_enemies[i].CurrentEnemyData);
                }
            }

            diceEnemySelectionUI.ShowEnemies(enemyData); //, _playerData.characterData.stats.intuition);
            combatUI.ActiveRollDices(true);
        }

        public override void ShowDiceValues(List<DiceResponse> diceResults)
        {
            base.ShowDiceValues(diceResults);
            diceEnemySelectionUI.ShowDices(diceResults);
        }

        private void KillEnemy(EnemyController enemyController)
        {
            particleSystem.transform.position = enemyController.transform.position;
            particleSystem.Emit(1000);
            // enemyController.Release();
            _enemies.Remove(enemyController);
            enemyController.gameObject.SetActive(false);
        }

        public void SpawnEnemies()
        {
            for (int i = 0; i < _roomData.CombatData.CurrentEnemies.Length; i++)
            {
                if (i < positions.Length)
                {
                    _enemies.Add(_poolManager
                        .Spawn<EnemyController>(_roomData.CombatData.CurrentEnemies[i].addressableName, positions[i].position, null));
                    _enemies[^1].SetEnemy(_roomData.CombatData.CurrentEnemies[i]);
                }
            }
        }

        // private void ThrowEnemyDices(EnemyData[] enemyData)
        // {
        //     for (int i = 0; i < enemyData.Length; i++)
        //     {
        //         if (enemyData[i].dices == null || enemyData[i].dices.Count == 0)
        //         {
        //             enemyData[i].dices = new List<DiceEnum>() { DiceEnum.EnemyBasic };
        //         }
        //
        //         enemyData[i].diceResults = new List<int>();
        //         for (int j = 0; j < enemyData[i].dices.Count; j++)
        //         {
        //             Dice dice = _dataBase.GetDice(enemyData[i].dices[j].ToString());
        //             enemyData[i].diceResults.Add(dice.values[Random.Range(0, dice.values.Length)]);
        //         }
        //     }
        // }

        public void SpawnBetEnemies()
        {
            if (_enemies.Count < _roomData.CombatData.CurrentEnemies.Length + _roomData.CombatData.CurrentEnemies.Length)
                for (int i = 0; i < _roomData.CombatData.CurrentEnemies.Length; i++)
                {
                    if (_roomData.CombatData.CurrentEnemies.Length + i < positions.Length)
                    {
                        _enemies.Add(_poolManager.Spawn<EnemyController>(_roomData.CombatData.CurrentEnemies[i].addressableName,
                            positions[_roomData.CombatData.CurrentEnemies.Length + i].position,
                            null).GetComponent<EnemyController>());
                        _enemies[^1].SetEnemy(_roomData.CombatData.CurrentEnemies[i]);
                    }
                }
        }

        public int GetEnemiesAmount()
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

        public void OnRollDicesHandler()
        {
            combatUI.ActiveRollDices(false);
            GetServerDices(_enemies.Count);
        }

        public void GetServerDices(int amountOfDices)
        {
            Dictionary<string, object> dictionary = new Dictionary<string, object>();
            dictionary.Add("amountOfDices", amountOfDices);
            _requestHandler.SendRequest<RollDicesResponse>("GetDices", dictionary, OnDiceReceived);
        }

        private void OnDiceReceived(RollDicesResponse diceResponse)
        {
            _diceResponses = diceResponse.dices;
            RollDices();
        }

        public void PlayCombatInServer()
        {
            Dictionary<string, object> dictionary = new Dictionary<string, object>();
            dictionary.Add("isBet", _isBetAccepted);
            _requestHandler.SendRequest<CombatResponse>("Combat", dictionary, OnServerCombatResult);
        }

        private void OnServerCombatResult(CombatResponse response)
        {
            combatUI.ActiveRollDices(false);
            _roomData = response.roomData;
            _isVictory = response.isVictory;
            // RollDices(response.diceResults);
        }

        private void RollDices()
        {
            List<int> currentDiceFaces = new List<int>();
            for (int i = 0; i < _diceResponses.Count; i++)
            {
                currentDiceFaces.Add(_diceResponses[i].faceResult);
            }

            //THIS FOR IS JUST FOR VISUAL
            List<Dice> dices = new List<Dice>();
            for (int i = 0; i < _diceResponses.Count; i++)
            {
                Dice dice = new Dice();
                if (i < _playerData.equippedDices.Count)
                {
                    dice = DatabaseManager.GetDice(_playerData.equippedDices[i]);
                }
                else
                {
                    dice = DatabaseManager.GetDice("Classic");
                }

                dices.Add(dice);
            }

            diceRoller.SetDices(dices, currentDiceFaces);
            diceRoller.Roll();

            CancelInvoke(nameof(ShowDiceValue));
            // CancelInvoke(nameof(Calculate));
            Invoke(nameof(ShowDiceValue), 1);
            //Invoke(nameof(Calculate), 2);
        }

        private void ShowDiceValue()
        {
            var currentDiceValues = new List<DiceResponse>();
            for (int i = 0; i < _diceResponses.Count; i++)
            {
                currentDiceValues.Add(_diceResponses[i]);
            }

            ShowDiceValues(currentDiceValues);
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