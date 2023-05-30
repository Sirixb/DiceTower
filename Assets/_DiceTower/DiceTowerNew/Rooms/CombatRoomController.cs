using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace DiceTowerNew
{
    public class CombatRoomController : CombatControllerBase<CombatRoomData, CombatRoomUI>
    {
        protected List<NonHumanEnemy> _enemiesInRoom;

        // RPH: This checks if the room is clear (no enemies left)
        protected override bool IsPlayerWinner => _enemiesInRoom.All(x => !x.EnemyData.IsAlive);

        // If another room needs any of these please abstract.
        public CombatRoomController(ClientMsgSender clientSender, Camera camera) : base(clientSender, camera) 
        { 
            _enemiesInRoom = new();
        }

        protected override void OnInitialized(PlayerRunData runData, CombatRoomData roomData) 
        {
            _pairing.Clear();
            _diceUIPairing.Clear();
            _enemiesInRoom.Clear();
            base.OnInitialized(runData, roomData);
        }

        protected override void InstanceEnemy(CombatRoomData roomData) 
        {
            // Instantiate the enemies from the room data
            _enemiesInRoom = RoomUI.InstantiateEnemies(roomData);

            for (int i = 0; i < _enemiesInRoom.Count; i++) 
            {
                // Initialize the enemies from the interface and set the callback for when they are clicked
                ((IEnemyBase)_enemiesInRoom[i]).Init(
                    roomData.Enemies[i], 
                    OnEnemyDieCliked, 
                    _camera,
                    PoolManager);

                // Enemies cannot be clicked before the player rolls the dices
                _enemiesInRoom[i].InteractionEnabled(false);
            }
        }

        protected override void OnRollDice() 
        {
            // req server to roll the dices
            _netSender.ReqDiceRoll(_enemiesInRoom.Count(x => x.EnemyData.IsAlive), S2C_ReqDiceRollReceive);
        }

        protected override void OnEnemyDieCliked(EnemyDieUI enemyDie, int enemyIndex, DiePairInfo dieInfo)
        {
            _currentComparison.CompType = ComparisonType.Threshold;
            base.OnEnemyDieCliked(enemyDie, enemyIndex, dieInfo);
        }

        protected override void CheckPairsComparison() {
            // Check if the dice indeces are set properly
            if (_currentComparison.IsValid) {
                // When a comparison is finished move the stack.
                Debug.Log($"<color=blue>Player index: {_currentComparison.PlayerDieIndex}</color> vs <color=red>Enemy index: {_currentComparison.PlayerDieIndex}</color>");
                _pairing.Push(_currentComparison);

                // Block dice Buttons
                _enemiesInRoom[_currentComparison.EnemyIndex].InteractionEnabled(false);
                RoomUI.DiceUI.DieInteraction(_currentComparison.PlayerDieIndex, false);

                CheckAndDisplacePlayerDice();

                _currentComparison = new PairCompare();
            }

            if (_pairing.Count == _enemiesInRoom.Count(x => x.isActiveAndEnabled)) {
                _netSender.ReqComparePairs(S2C_ReqPairsComparisonReceive, _pairing.ToArray());

                _currentComparison = new PairCompare();

                _pairing.Clear();
            }
        }

        protected override void SetEnemiesInteraction(bool enabled)
        {
            for (int i = 0; i < _enemiesInRoom.Count; i++)
            {
                _enemiesInRoom[i].InteractionEnabled(enabled);
            }
        }

        protected override void CheckAndDisplacePlayerDice()
        {
            base.CheckAndDisplacePlayerDice();

            // Check if dice are properly determined; if so, mark them as paired and register their pair in each die
            if (SelectedPlayerDie is not null && SelectedEnemyDie is not null)
            {
                if (SelectedEnemyDie is null)
                    return;

                SelectedEnemyDie.SetActiveDie(false);

                // Move PlayerDie to EnemyDie
                SelectedPlayerDie?.MoveTo(SelectedEnemyDie.DicePosition);
            }
        }

        protected override void S2C_ReqDoubleBet(S2C_ReqDoubleBet msg) 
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

                base.S2C_ReqDoubleBet(msg);
            }
        }

        protected override void S2C_ReqPairsComparisonReceive(S2C_ReqPairsComparison res)
        {
            RoomUI.StartCoroutine(ShowResult());

            IEnumerator ShowResult() {
                // Wait until the player could see the pairing dice
                yield return new WaitForSeconds(1f);

                _playerHealth = 0;

                // Get the sound start life to less battle values since it
                _netSender.ReqPlayerRunData(msg => 
                {
                    _playerHealth = msg.RunData.RoundStartLife;
                });

                for (int i = 0; i < res.Results.Length; i++) 
                {
                    var comparisonResult = res.Results[i];
                    var enemy = _enemiesInRoom[comparisonResult.PairCompare.EnemyIndex];

                    // If the Hero won the match, kill the enemy and show its damage feedback
                    if (comparisonResult.IsWin)
                    {
                        enemy.DefeatDie();
                        RoomUI.SetEnemyDamageFeedback(enemy, $"-{comparisonResult.Difference}");
                    }
                    else // If not, show the hero damage feedback
                    {
                        RoomUI.SetPlayerDamageFeedback(_heroController, $"-{comparisonResult.Difference}");
                    }

                    // Increase enemy size temporarily
                    RoomUI.ModifyEnemyScale(enemy, true);

                    yield return ShowEnemyPairing(enemy, comparisonResult);

                    // Set enemy size as default
                    RoomUI.ModifyEnemyScale(enemy, false);
                }

                // Once the attacks end, restart some enemy values
                _diceUIPairing.Clear();
                _enemiesInRoom?.ForEach(x => 
                {
                    ActiveAliveEnemy(x);
                });

                _netSender.ReqPlayerRunData(msg =>
                {
                    CheckRoomActivityStatus(msg.RunData);
                });
            }
        }

        protected override void OnClosed() 
        {
            // TODO: Don't destroy reuse
            for (int i = 0; i < _enemiesInRoom.Count; i++) {
                GameObject.Destroy(_enemiesInRoom[i].gameObject);
            }

            Debug.Log("Closing combat room");
        }
    }
}
