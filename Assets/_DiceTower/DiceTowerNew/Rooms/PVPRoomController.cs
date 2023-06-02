using System;
using System.Collections;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

namespace DiceTowerNew
{
    public class PVPRoomController : CombatControllerBase<PVPRoomData, PVPRoomUI>
    {
        protected GameAssetsManager _assetManager;
        protected HumanEnemy _enemy;
        protected override bool IsPlayerWinner => _enemy?.EnemyData?.IsAlive ?? false;

        public PVPRoomController(ClientMsgSender clientSender, Camera camera, GameAssetsManager assetManager) : base(clientSender, camera)
        {
            _assetManager= assetManager;
            _enemy = null;
        }

        protected override async void OnInitialized(PlayerRunData runData, PVPRoomData roomData) 
        {
            base.OnInitialized(runData, roomData);

            // Yield necessary to wait monobehaviour Start functions complete their calls
            await Task.Yield();
            RoomUI.ShowNemesisPopUp(roomData.PVPPlayerData, runData.Bet, _assetManager, () => ShowBetPopUp(runData), null);
        }

        protected override void OnBetAccept(bool accepted)
        {
            Debug.Log("Accept: " + accepted);
            _netSender.ReqPVPDoubleBet(accepted, S2C_ReqDoubleBet);
        }

        protected override void InstanceEnemy(PVPRoomData roomData) 
        {
            _enemy = RoomUI.InstantiateEnemy(roomData);
            if (_enemy is null) 
            {
                Debug.LogWarning("<color=red>Enemy asset reference that you tried to instantiate is null</color>");
                return;
            }
            
            ((IEnemyBase)_enemy).Init(roomData.PVPPlayerData, OnEnemyDieCliked, _camera, PoolManager);

            // Enemies cannot be clicked before the player rolls the dices
            _enemy.InteractionEnabled(false);
        }

        protected async override void CheckPairsComparison() 
        {
            if (_currentComparison.IsValid) 
            {
                // When a comparison is finished move the stack.
                Debug.Log("P: " + _currentComparison.PlayerDieValue + " vs, E:" + _currentComparison.EnemyDiceAndThresholdValue);
                _pairing.Push(_currentComparison);

                // Block dice Buttons
                _enemy.InteractionEnabled(_currentComparison.EnemyDiceAndThresholdIndex ,false);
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

                RoomUI.SetLifeValue(_enemy.EnemyData.Life, _enemy.EnemyData.Life);
                base.S2C_ReqDoubleBet(msg);
            }
        }

        protected override void S2C_ReqDiceRollReceive(S2C_ReqDiceRoll msg)
        {
            if (msg.Success == ErrorCode.Success)
            {
                // TODO: set enemies dice
            }

            base.S2C_ReqDiceRollReceive(msg);
        }

        protected override void S2C_ReqPairsComparisonReceive(S2C_ReqPairsComparison res) 
        {
            RoomUI.RevealEnemiesDice(new IEnemyBase[] { _enemy }, res.EnemiesDice);
            RoomUI.StartCoroutine(ShowResult());

            IEnumerator ShowResult() {
                // Wait until the player could see the pairing dice
                yield return new WaitForSeconds(3f);

                _playerHealth = 0;

                // Get the sound start life to less battle values since it
                _netSender.ReqPlayerRunData(msg => 
                {
                    _playerHealth = msg.RunData.RoundStartLife;
                });

                for (int i = 0; i < res.Results.Length; i++) 
                {
                    var comparisonResult = res.Results[i];
                    var enemy = _enemy;

                    var playerDie = RoomUI.DiceUI.GetDieUI(comparisonResult.PairCompare.PlayerDieIndex);
                    var enemyDie = enemy.EnemyUIControl.GetDieUI(comparisonResult.PairCompare.EnemyDiceAndThresholdIndex);

                    var isInPosition = false;
                    playerDie.MoveTo(enemyDie, () => isInPosition = true);
                    yield return new WaitUntil(() => isInPosition == true);

                    // If the Hero won the match, kill the enemy and show its damage feedback
                    if (comparisonResult.IsWin)
                    {
                        // TODO: set die damage and defeat die if there aren't more dices
                        enemy.EnemyData.Life -= comparisonResult.Difference;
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
