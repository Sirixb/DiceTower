using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace DiceTowerNew {
    public class CombatRoomController : CombatControllerBase<CombatRoomData, CombatRoomUI>
    {
        protected Stack<PairCompare> _pairing;
        protected List<EnemyBase> _enemiesInRoom;

        // RPH: This checks if the room is clear (no enemies left)
        protected override bool IsPlayerWinner => _enemiesInRoom.All(x => !x.Data.IsAlive);

        // If another room needs any of these please abstract.
        public CombatRoomController(ClientMsgSender clientSender, Camera camera) : base(clientSender, camera) 
        { 
            _pairing = new Stack<PairCompare>();
            _enemiesInRoom = new List<EnemyBase>();
        }

        protected override void OnInitialized(PlayerRunData runData, CombatRoomData roomData) 
        {
            _pairing.Clear();
            _enemiesInRoom.Clear();
            base.OnInitialized(runData, roomData);
        }

        protected override void InstanceEnemies(CombatRoomData roomData) {
            for (int i = 0; i < roomData.Enemies.Length; i++) {
                // At the momment the only enemy being spawn in the goblin.
                var enemy = PoolManager.Spawn<GoblinEnemy>(PoolType.EnemyPool, Consts.IDs.GoblinEnemyAssetBundleID);

                ((IEnemyBase)enemy).Init(new GoblinEnemyData() { Life = 1, EnemyIndex = i }, OnEnemyCliked, _camera);

                // Enemies cannot be clicked before the player rolls the dices
                enemy.InteractionEnabled(false);

                _enemiesInRoom.Add(enemy);
            }

            RoomUI.SetEnemiesPosition(_enemiesInRoom);
        }

        protected override void OnRollDice() 
        {
            // req server to roll the dices
            _netSender.ReqDiceRoll(_enemiesInRoom.Count(x => x.Data.IsAlive), S2C_ReqDiceRollReceive);
        }

        protected override void CheckPairsComparison() {
            if (_currentComparison.IsValid) {
                // When a comparison is finished move the stack.
                Debug.Log("P: " + _currentComparison.PlayerValue + " vs, E:" + _currentComparison.EnemyValue);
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
