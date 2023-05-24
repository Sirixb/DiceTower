using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static UnityEngine.EventSystems.EventTrigger;

namespace DiceTowerNew {
    public class CombatRoomController : RoomBase<CombatRoomData, CombatRoomUI>
    {
        private readonly List<EnemyBase> _enemiesInRoom;
        private readonly ClientMsgSender _netSender;
        private readonly Camera _camera;

        private Stack<PairCompare> _pairing;

        private PairCompare _currentComparison;
        private UICharacterController _heroController;
        private int _playerHealth;

        // If another room needs any of these please abstract.
        public CombatRoomController(ClientMsgSender clientSender, Camera camera)
        {
            _netSender = clientSender;
            _camera = camera;

            _enemiesInRoom = new List<EnemyBase>();
            _pairing = new Stack<PairCompare>();
        }

        protected override void OnInitialized(PlayerRunData runData, CombatRoomData roomData)
        {
            _currentComparison = new PairCompare();

            _pairing.Clear();
            _enemiesInRoom.Clear();

            _heroController = PoolManager.Spawn<UICharacterController>(PoolType.HeroPool, Consts.IDs.WarriorFrontUIAssetBundleID);
            RoomUI.SetHeroPosition(_heroController);
            InstanceEnemies(roomData);

            UpdateStats(runData.Life, "Coin purse", runData.RoomStartingCoins, runData.RoomStartingLife);

            // Dice UI
            RoomUI.DiceUI.Init(roomData.Enemies.Length, PoolManager, CanvasRoom, OnPlayerDieClick);
            RoomUI.DiceUI.OnRollDice = OnRollDice;
            RoomUI.DiceUI.InteractableRollDiceButton(false);

            RoomUI.BetUIControl.UnBindOnAcceptAction(OnBetAccept);
            RoomUI.BetUIControl.BindOnAcceptAction(OnBetAccept);

            RoomUI.BetUIControl.Show(
                RoomUI,
                runData.TotalCoins,
                runData.Bet,
                $"Your bet is {runData.Bet.InitialBet} gold coins, do you want to double your bet?", 
                $"Coin purse <sprite={Consts.IDs.CoinAssetBundleID}>{runData.RoomStartingCoins}" , 
                ("Yes", "No"),
                delay: Consts.WaitToShowBetDoubleScreen);
        }

        private void OnBetAccept(bool accepted)
        {
            Debug.Log("Accept: " + accepted);
            _netSender.ReqDoubleBet(accepted, S2C_ReqDoubleBet);
        }

        private void InstanceEnemies(CombatRoomData roomData)
        {
            for (int i = 0; i < roomData.Enemies.Length; i++)
            {
                // At the momment the only enemy being spawn in the goblin.
                var enemy = PoolManager.Spawn<GoblinEnemy>(PoolType.EnemyPool, Consts.IDs.GoblinEnemyAssetBundleID);

                ((IEnemyBase)enemy).Init(new GoblinEnemyData() { Life = 1, EnemyIndex = i }, OnEnemyCliked, _camera);

                // Enemies cannot be clicked before the player rolls the dices
                enemy.InteractionEnabled(false);

                _enemiesInRoom.Add(enemy);
            }

            RoomUI.SetEnemiesPosition(_enemiesInRoom);
        }

        private void UpdateStats(int playerLife, string coinText, int totalCoins, int? initialLife = null)
        {
            RoomUI.StatsUI.SetCoinsValue(coinText, totalCoins);
            RoomUI.StatsUI.SetLifeValue(playerLife, initialLife);
        }

        private void OnRollDice()
        {
            // req server to roll the dices
            _netSender.ReqDiceRoll(_enemiesInRoom.Count(x => x.Data.IsAlive), S2C_ReqDiceRollReceive);
        }

        private void OnPlayerDieClick(DieUI playerDie, DiePairInfo dieInfo)
        {
            DieUI.SelectedDiceUIControl = playerDie;

            _currentComparison.PlayerValue = dieInfo.Value;
            _currentComparison.PlayerDieIndex = dieInfo.Index;

            CheckPairsComparison();

            // Add to the pair list and if the pair is completed lock the buttons
        }

        private void OnEnemyCliked(EnemyBase enemy)
        {
            EnemyUIControl.SelectedEnemyUIControl = enemy?.EnemyUIControl;
            var goblinData = enemy.Data as GoblinEnemyData;

            _currentComparison.EnemyValue = goblinData.CurrentThreshold;
            _currentComparison.EnemyIndex = goblinData.EnemyIndex;
            _currentComparison.CompType = ComparisonType.Threshold;


            CheckPairsComparison();
            // Add to the pair list and if the pair is completed lock the buttons
        }

        private void CheckPairsComparison()
        {
            if (_currentComparison.IsValid)
            {   
                // When a comparison is finished move the stack.
                Debug.Log("P: " + _currentComparison.PlayerValue + " vs, E:" + _currentComparison.EnemyValue);
                _pairing.Push(_currentComparison);

                // Block dice Buttons
                _enemiesInRoom[_currentComparison.EnemyIndex].InteractionEnabled(false);
                RoomUI.DiceUI.DieInteraction(_currentComparison.PlayerDieIndex, false);

                // Check if dice are properly determined; if so, mark them as paired and register their pair in each die
                if (DieUI.SelectedDiceUIControl is not null && EnemyUIControl.SelectedEnemyUIControl is not null) {
                    // Set dice as paired
                    EnemyUIControl.SelectedEnemyUIControl.IsPaired = true;
                    DieUI.SelectedDiceUIControl.IsPaired = true;

                    // Register pair die in each die
                    DieUI.SelectedDiceUIControl.EnemyUIDie = EnemyUIControl.SelectedEnemyUIControl;
                    EnemyUIControl.SelectedEnemyUIControl.PlayerDieUI = DieUI.SelectedDiceUIControl;

                    EnemyUIControl.SelectedEnemyUIControl.SetActiveDie(false);

                    // Move PlayerDie to EnemyDie
                    DieUI.SelectedDiceUIControl?.MoveTo(EnemyUIControl.SelectedEnemyUIControl.transform.position);
                }

                _currentComparison = new PairCompare();
            }

            if (_pairing.Count == _enemiesInRoom.Count(x => x.isActiveAndEnabled))
            {
                _netSender.ReqComparePairs(S2C_ReqPairsComparisonReceive, _pairing.ToArray());

                _currentComparison = new PairCompare();

                _pairing.Clear();
            }
        }

        private void S2C_ReqDoubleBet(S2C_ReqDoubleBet msg) 
        {
            if (msg.Success == ErrorCode.Success) 
            {
                if (msg.Bet.IsBetDoubled) 
                {
                    for (int i = 0; i < _enemiesInRoom.Count; i++) 
                    {
                        _enemiesInRoom[i].OnBetIncreased();
                    }
                }

                // Update UI stats according the bet doubled or not
                _netSender.ReqPlayerRunData(msg => 
                {
                    UpdateStats(msg.RunData.Life, "Current bet", msg.RunData.Bet.GetBet);
                });

                RoomUI.DiceUI.InteractableRollDiceButton(true);
            }
        }

        private void S2C_ReqDiceRollReceive(S2C_ResponseBase msg)
        {
            var res = msg as S2C_ReqDiceRoll;

            if (res.Success == ErrorCode.Success)
            {
                RoomUI.DiceUI.ShowDice(res.Dice);

                // Enable enemies interaction, so the dices can be paired.
                SetEnemiesInteraction(true);
            }
        }

        private void S2C_ReqPairsComparisonReceive(S2C_ReqPairsComparison res)
        {
            RoomUI.StartCoroutine(ShowResult());

            IEnumerator ShowResult() {
                // Wait until the player could see the pairing dice
                yield return new WaitForSeconds(1f);

                var playerTurnHealth = 0;

                // Get the sound start life to less battle values since it
                _netSender.ReqPlayerRunData(msg => 
                {
                    playerTurnHealth = msg.RunData.RoundStartLife;
                });

                for (int i = 0; i < res.Results.Length; i++) {
                    var isAbleToNextIteration = false;
                    var comparisonResult = res.Results[i];

                    var diff = comparisonResult.Difference;
                    var enemy = _enemiesInRoom[comparisonResult.PairCompare.EnemyIndex];

                    RoomUI.ShowDiceFacing(comparisonResult.IsWin, comparisonResult.PairCompare);
                    enemy.EnemyUIControl.PlayerDieUI?.SetActiveDie(false);
                    

                    // If the Hero won the match, kill the enemy and show its damage feedback
                    if (comparisonResult.IsWin) 
                    { 
                        enemy.Data.IsAlive = false;
                        RoomUI.SetEnemyDamageFeedback(enemy, $"-{comparisonResult.Difference }");
                    } 

                    // If not, show the hero damage feedback
                    else 
                    {
                        RoomUI.SetPlayerDamageFeedback(_heroController, $"-{comparisonResult.Difference }");
                    }

                    Debug.Log((comparisonResult.IsWin ? "Win: " : "Lose: ") + diff);

                    // Increase enemy size temporarily
                    RoomUI.ModifyEnemyScale(enemy, true);
                    
                    // Set characters outline according if hero won or not
                    RoomUI.SetHeroOutline(_heroController, !comparisonResult.IsWin);
                    RoomUI.SetEnemyOutline(enemy, true);

                    // Set and Play the Hero animation according if he won or not
                    _heroController.StateMachineController.SetAndPlayAnimation(
                        comparisonResult.IsWin ? StateMachineAnimationType.Attack : StateMachineAnimationType.GetHit,
                        new[] { StateMachineAnimationType.Idle }, 
                        () => isAbleToNextIteration = true);

                    // Set and Play the Hero animation according if he won or not
                    enemy.StateMachineController.SetAndPlayAnimation(
                        comparisonResult.IsWin ? StateMachineAnimationType.GetHit : StateMachineAnimationType.Attack,
                        comparisonResult.IsWin 
                            ? enemy.Data.IsAlive ? new[] { StateMachineAnimationType.Idle } : new[] { StateMachineAnimationType.Death }
                            : new[] { StateMachineAnimationType.Idle },
                        () => isAbleToNextIteration = true);

                    // Update UI stats according the power difference and the current life
                    _netSender.ReqPlayerRunData(msg => 
                    {
                        playerTurnHealth -= !comparisonResult.IsWin ? comparisonResult.Difference : 0;
                        UpdateStats(playerTurnHealth, "Current bet", msg.RunData.Bet.GetBet);
                    });

                    yield return new WaitForSeconds(3);
                    yield return new WaitUntil(() => isAbleToNextIteration);

                    RoomUI.HideDiceFacing();

                    // Set enemy size as default
                    RoomUI.ModifyEnemyScale(enemy, false);

                    // Remove characters outline
                    RoomUI.SetHeroOutline(_heroController, false);
                    RoomUI.SetEnemyOutline(enemy, false);
                }

                // Once the attacks end, restart some enemy values
                _enemiesInRoom ?.ForEach(x => 
                {
                    (x.Data.IsAlive ? (Action<bool>)x.InteractionEnabled : x.gameObject.SetActive)?.Invoke(x.Data.IsAlive);
                    x.EnemyUIControl.IsPaired = false;
                    x.EnemyUIControl.SetActiveDie(true);
                });

                _netSender.ReqPlayerRunData(msg =>
                {
                    CheckRoomActivityStatus(msg.RunData);
                });
            }

        }

        private void CheckRoomActivityStatus(PlayerRunData runData)
        {
            if (runData.Life > 0)
            {
                // RPH: This checks if the room is clear (no enemies left)
                var allEnemiesBeaten = _enemiesInRoom.All(x => !x.Data.IsAlive);

                if (allEnemiesBeaten)
                {
                    RoomUI.DiceUI.Restart(false);

                    _netSender.ReqCombatRoomActivityResult(msg =>
                    {
                        OnRoomActivityFinished.Invoke(msg.ResultInfo);
                    });

                    Debug.Log("Room is clear, player wins!");
                }
                else
                {
                    SetEnemiesInteraction(false);
                    RoomUI.DiceUI.Restart();
                }
            }
            else
            {
                Debug.Log("Player died, run lost");
                SetEnemiesInteraction(false);
                RoomUI.DiceUI.Restart(false);

                _heroController.StateMachineController.SetAndPlayAnimation(
                    StateMachineAnimationType.Death,
                    onCompleteAnimations: () => {
                        _netSender.ReqCombatRoomActivityResult(msg =>
                        {
                            OnRoomActivityFinished.Invoke(msg.ResultInfo);
                        });
                    });
            }
        }

        private void SetEnemiesInteraction(bool enabled)
        {
            for (int i = 0; i < _enemiesInRoom.Count; i++)
            {
                _enemiesInRoom[i].InteractionEnabled(enabled);
            }
        }

        protected override void OnClosed()
        {
            // TODO: Don't destroy reuse
            for (int i = 0; i < _enemiesInRoom.Count; i++)
            {
                GameObject.Destroy(_enemiesInRoom[i].gameObject);
            }

            Debug.Log("Closing combat room");
        }
    }
}
