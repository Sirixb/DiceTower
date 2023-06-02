using System;
using System.Collections;
using System.Linq;
using UnityEngine;

namespace DiceTowerNew
{
    public class PVPRoomController : CombatControllerBase<PVPRoomData, PVPRoomUI>
    {
        protected HumanEnemy _enemy;
        protected override bool IsPlayerWinner => _enemy?.EnemyData?.IsAlive ?? false;

        public PVPRoomController(ClientMsgSender clientSender, Camera camera, GameAssetsManager gameAssetsManager) : base(clientSender, camera,gameAssetsManager)
        {
            _enemy = null;
        }

        protected override void OnInitialized(PlayerRunData runData, PVPRoomData roomData) 
        {
            base.OnInitialized(runData, roomData);
        }

        protected override void InstanceEnemy(PVPRoomData roomData) 
        {
            var enemy = RoomUI.InstantiateEnemy(roomData);
            if (enemy is null) 
            {
                Debug.LogWarning("<color=red>Enemy asset reference that you tried to instantiate is null</color>");
                return;
            }
            
            ((IEnemyBase)enemy).Init(roomData.PVPPlayerData, OnEnemyDieCliked, _camera, PoolManager);

            // Enemies cannot be clicked before the player rolls the dices
            enemy.InteractionEnabled(false);
        }

        protected override void OnRollDice() 
        {
            // req server to roll the dices
            _netSender.ReqDiceRoll(RoomData.TotalDiceCount, S2C_ReqDiceRollReceive);
        }

        protected override void CheckPairsComparison() 
        {
            if (_currentComparison.IsValid) 
            {
                // When a comparison is finished move the stack.
                Debug.Log("P: " + _currentComparison.PlayerDieValue + " vs, E:" + _currentComparison.EnemyDiceAndThresholdValue);
                _pairing.Push(_currentComparison);

                // Block dice Buttons
                _enemy.InteractionEnabled(false);
                RoomUI.DiceUI.DieInteraction(_currentComparison.PlayerDieIndex, false);

                CheckAndDisplacePlayerDice();

                _currentComparison = new PairCompare();
            }

            if (_pairing.Count == RoomData.TotalDiceCount) 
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
                    var comparisonResult = res.Results[i];
                    var enemy = _enemy;

                    // If the Hero won the match, kill the enemy and show its damage feedback
                    if (comparisonResult.IsWin)
                    {
                        // TODO: set die damage and defeat die if there aren't more dices
                        RoomUI.SetEnemyDamageFeedback(enemy, $"-{comparisonResult.Difference}");
                    }
                    else // If not, show the hero damage feedback
                    {
                        RoomUI.SetPlayerDamageFeedback(_heroController, $"-{comparisonResult.Difference}");
                    }

                    yield return ShowEnemyPairing(enemy, comparisonResult);
                }

                // Once the attacks end, restart some enemy values
                _diceUIPairing.Clear();

                ActiveAliveEnemy(_enemy);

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
