using System;
using System.Collections;
using UnityEngine;

namespace DiceTowerNew
{
    public class PVPRoomController : CombatControllerBase<PVPRoomData, PVPRoomUI>
    {
        protected EnemyBase _enemy;
        protected override bool IsPlayerWinner => _enemy?.Data?.IsAlive ?? false;

        public PVPRoomController(ClientMsgSender clientSender, Camera camera) : base(clientSender, camera)
        {
            _enemy = null;
        }


        protected override void OnInitialized(PlayerRunData runData, PVPRoomData roomData) 
        {
            base.OnInitialized(runData, roomData);
        }

        protected override void InstanceEnemies(PVPRoomData roomData) 
        {
            var enemy = PoolManager.Spawn<HumanEnemy>(PoolType.EnemyPool, Consts.IDs.GetHumanEnemyAssetBundleID(roomData.PVPPlayerData.EnemyType));
            ((IEnemyBase)enemy).Init(enemy.Data, OnEnemyCliked, _camera);

            // Enemies cannot be clicked before the player rolls the dices
            enemy.InteractionEnabled(false);

            RoomUI.SetEnemyPosition(enemy);
        }

        protected override void OnRollDice() 
        {
            // req server to roll the dices
            _netSender.ReqDiceRoll(RoomData.DiceCount, S2C_ReqDiceRollReceive);
        }

        protected override void CheckPairsComparison() 
        {
            if (_currentComparison.IsValid) 
            {
                // When a comparison is finished move the stack.
                Debug.Log("P: " + _currentComparison.PlayerValue + " vs, E:" + _currentComparison.EnemyValue);
                _pairing.Push(_currentComparison);

                // Block dice Buttons
                _enemy.InteractionEnabled(false);
                RoomUI.DiceUI.DieInteraction(_currentComparison.PlayerDieIndex, false);

                CheckAndDisplacePlayerDice();

                _currentComparison = new PairCompare();
            }

            if (_pairing.Count == RoomData.DiceCount) 
            {
                _netSender.ReqComparePairs(S2C_ReqPairsComparisonReceive, _pairing.ToArray());

                _currentComparison = new PairCompare();

                _pairing.Clear();
            }
        }

        protected override void SetEnemiesInteraction(bool enabled) 
        {
            _enemy.InteractionEnabled(enabled);
        }

        protected override void S2C_ReqDoubleBet(S2C_ReqDoubleBet msg) 
        {
            if (msg.Success == ErrorCode.Success) 
            {
                if (msg.Bet.IsBetDoubled) 
                {
                    _enemy.OnBetIncreased();
                }

                base.S2C_ReqDoubleBet(msg);
            }
        }

        protected override void S2C_ReqPairsComparisonReceive(S2C_ReqPairsComparison res) 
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

                for (int i = 0; i < res.Results.Length; i++) 
                {
                    var isAbleToNextIteration = false;
                    var comparisonResult = res.Results[i];

                    var diff = comparisonResult.Difference;
                    var enemy = _enemy;

                    RoomUI.ShowDiceFacing(comparisonResult.IsWin, comparisonResult.PairCompare);
                    enemy.EnemyUIControl.PlayerDieUI?.SetActiveDie(false);


                    // If the Hero won the match, kill the enemy and show its damage feedback
                    if (comparisonResult.IsWin) {
                        enemy.Data.IsAlive = false;
                        RoomUI.SetEnemyDamageFeedback(enemy, $"-{comparisonResult.Difference}");
                    }

                    // If not, show the hero damage feedback
                    else {
                        RoomUI.SetPlayerDamageFeedback(_heroController, $"-{comparisonResult.Difference}");
                    }

                    Debug.Log((comparisonResult.IsWin ? "Win: " : "Lose: ") + diff);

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
                    _netSender.ReqPlayerRunData(msg => {
                        playerTurnHealth -= !comparisonResult.IsWin ? comparisonResult.Difference : 0;
                        UpdateStats(playerTurnHealth, "Current bet", msg.RunData.Bet.GetBet);
                    });

                    yield return new WaitForSeconds(3);
                    yield return new WaitUntil(() => isAbleToNextIteration);

                    RoomUI.HideDiceFacing();

                    // Remove characters outline
                    RoomUI.SetHeroOutline(_heroController, false);
                    RoomUI.SetEnemyOutline(enemy, false);
                }

                // Once the attacks end, restart some enemy values
                
                (_enemy.Data.IsAlive ? (Action<bool>)_enemy.InteractionEnabled : _enemy.gameObject.SetActive)?.Invoke(_enemy.Data.IsAlive);
                _enemy.EnemyUIControl.IsPaired = false;
                _enemy.EnemyUIControl.SetActiveDie(true);

                _netSender.ReqPlayerRunData(msg => 
                {
                    CheckRoomActivityStatus(msg.RunData);
                });
            }
        }

        protected override void OnClosed() 
        {
            GameObject.Destroy(_enemy.gameObject);

            Debug.Log("Closing PVP room");
        }
    }
}
