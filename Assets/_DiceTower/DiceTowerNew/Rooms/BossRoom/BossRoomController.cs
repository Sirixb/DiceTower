using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace DiceTowerNew
{
    public class BossRoomController : CombatControllerBase<WarlockBossRoomData, BossRoomUI>
    {
        protected NonHumanEnemy _boss;
        protected WarlockBossRoomData _roomData;

        public BossRoomController(ClientMsgSender clientSender, Camera camera, GameAssetsManager gameAssetsManager) : base(clientSender, camera, gameAssetsManager)
        {

        }

        protected override async void OnInitialized(PlayerRunData runData, WarlockBossRoomData roomData)
        {
            base.OnInitialized(runData, roomData);

            await Task.Yield();


            ShowBetPopUp(runData);
        }

        protected override void CheckPairsComparison()
        {
            if (_currentComparison.IsValid)
            {
                // When a comparison is finished move the stack.
                Debug.Log("P: " + _currentComparison.PlayerDieValue + " vs, E:" + _currentComparison.EnemyDiceAndThresholdValue);

                _currentComparison.CompType = _boss.CompType; //'-the boss should be able to change this' // TODO: change this

                _pairing.Push(_currentComparison);

                // Block dice Buttons
                _boss.InteractionEnabled(_currentComparison.EnemyDiceAndThresholdIndex, false);
                RoomUI.DiceUI.DieInteraction(_currentComparison.PlayerDieIndex, false);

                CheckAndDisplacePlayerDice();
            }

            if (_pairing.Count == RoomData.CurrentDiceCount)
            {
                _netSender.ReqComparePairs(S2C_ReqPairsComparisonReceive, _pairing.ToArray());

                _currentComparison = new PairCompare();

                _pairing.Clear();
            }
        }

        protected override void OnRollDice()
        {
            base.OnRollDice();
        }

        protected override void InstanceEnemy(WarlockBossRoomData roomData)
        {
            _boss = RoomUI.InstantiateEnemy(roomData);
            _roomData = roomData;

            ((IEnemyBase)_boss).Init(roomData.Boss, OnEnemyDieCliked, _camera, PoolManager);

            _boss.InteractionEnabled(false);
            
            RoomUI.SetBossLifeValue(roomData.Boss.StartingLife, roomData.Boss.StartingLife);
        }

        protected override void OnBetAccept(bool accepted)
        {
            _netSender.ReqDoubleBet(accepted, S2C_ReqDoubleBet);

        }

        protected override void S2C_ReqDoubleBet(S2C_ReqDoubleBet msg)
        {
            base.S2C_ReqDoubleBet(msg);

            if (msg.Success == ErrorCode.Success)
            {
                if (msg.Bet.IsBetDoubled)
                {
                    var newEnemyData = msg.Enemies.FirstOrDefault(x => (x as NonHumanEnemyData).EnemyIndex == _boss.EnemyData.EnemyIndex);

                    _boss.UpdateData(newEnemyData);
                    _boss.OnBetIncreased();

                    RoomUI.SetBossLifeValue(_roomData.Boss.StartingLife, _roomData.Boss.StartingLife);

                }
            }


            base.S2C_ReqDoubleBet(msg);
        }

        protected override void OnClosed()
        {

        }

        protected override void S2C_ReqPairsComparisonReceive(S2C_ReqPairsComparison res)
        {
            var diceEnemies = res.EnemiesDiceAntThreshold.Select(x => x as IDiceEnemyData).ToArray();

            // Update the local enemy data according the received data
            _boss.UpdateData(res.EnemiesDiceAntThreshold[0] as WarlockBossEnemyData);

            RoomUI.RevealEnemiesDice(new IEnemyBase[] { _boss }, diceEnemies);
            RoomUI.StartCoroutine(ShowResult());

            IEnumerator ShowResult()
            {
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
                    var playerDie = RoomUI.DiceUI.GetDieUI(comparisonResult.PairCompare.PlayerDieIndex);
                    var enemyDie = _boss.EnemyUIControl.GetDieUI(comparisonResult.PairCompare.EnemyDiceAndThresholdIndex);

                    // If the Hero won the match, kill the enemy and show its damage feedback
                    if (comparisonResult.IsWin)
                    {
                        if (comparisonResult.CanEnemyReceiveDamage)
                        {
                            RoomUI.SetEnemyDamageFeedback(_boss, comparisonResult.EnemyLifePairing.EndLife,
                           $"{(comparisonResult.EnemyLifePairing.LifeOnCompare == 0 ? "" : "-")}{comparisonResult.EnemyLifePairing.LifeOnCompare}");
                        }
                       
                    }
                    else // If not, show the hero damage feedback
                    {
                        RoomUI.SetPlayerDamageFeedback(_heroController, $"-{comparisonResult.PlayerLifePairing.LifeOnCompare}");
                    }

                    yield return ShowEnemyPairing(_boss, comparisonResult);

                    // If someone died in this turn, check who is an break the loop
                    if (comparisonResult.PairCompare.IsSomeoneDead && (!_boss.EnemyData.IsAlive || res.PlayerLife <= 0))
                    {
                        break;
                    }
                }

                // Once the attacks end, restart some enemy values
                _diceUIPairing.Clear();

                ActiveAliveEnemy(_boss);

                _netSender.ReqPlayerRunData(msg =>
                {
                    CheckRoomActivityStatus();
                });
            }

        }

        protected override void CheckRoomActivityStatus()
        {
            base.CheckRoomActivityStatus();

            _netSender.ReqBossRoomActivityResult(msg =>
            {
                OnGetCombatRoomActivityRequest(msg);
            });

            _boss.OnPairingFinish();
            RoomUI.HideEnemiesDice(new IEnemyBase[] { _boss }, new IDiceEnemyData[] { (BossEnemyBaseData)_boss.EnemyData });
        }

        protected override void SetEnemiesInteraction(bool enabled)
        {
            _boss.InteractionEnabled(enabled);
        }
    }
}
