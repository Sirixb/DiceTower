using DiceTower;
using DiceTowerNew.Analytics;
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
        private NonHumanEnemy _boss;
        protected WarlockBossRoomData _roomData;
        private List<NonHumanEnemy> _enemiesInRoom;

        protected override List<IEnemyBase> Enemies => _enemiesInRoom
            ?.Where(x => x is not null and { EnemyData: not null and { IsAlive: true } })
            ?.Select(x => x as IEnemyBase)?.ToList();

        public BossRoomController(ClientMsgSender clientSender, Camera camera, GameAssetsManager gameAssetsManager, EventsNotifier eventsNotifier) : base(clientSender, camera, gameAssetsManager, eventsNotifier)
        {
            RoomMusic = Consts.IDs.Audio.MusicClip.M_BossCombatRoom;

            _enemiesInRoom = new List<NonHumanEnemy>();

            EventsNotifier.CreateEvent(this, GameEvent.OnEnterBossRoom);
            EventsNotifier.CreateEvent(this, GameEvent.OnBossCombatWin);
        }

        protected override async void OnInitialized(PlayerRunData runData, WarlockBossRoomData roomData)
        {
            RoomUI.Initialize(_netSender, _assetsManager);

            ShowInitialBetAnalytics(runData);
            base.OnInitialized(runData, roomData);
            await Task.Yield();

            await EventsNotifier.OnTriggerEvent(this, GameEvent.OnEnterBossRoom);

            await InstantiateEnemyDice(new List<EnemyBaseData> { roomData.Boss }.Concat(roomData.CompanionsData).ToArray());
            await Task.Yield();

            ActiveBetOption(runData);
            AudioManager.PlayMusic(Consts.IDs.Audio.MusicClip.M_BossCombatRoom);
        }

        protected override async void CheckPairsComparison()
        {
            if (_currentComparison.IsValid)
            {
                // When a comparison is finished move the stack.
                Debug.Log("P: " + _currentComparison.PlayerDieValue + " vs, E:" + _currentComparison.EnemyDiceAndThresholdValue);

                var enemy = _enemiesInRoom[_currentComparison.EnemyIndex];

                if (enemy as WarlockBossEnemy != null)
                {
                    _currentComparison.CompType = (enemy.EnemyData as WarlockBossEnemyData).CompType;
                }
                else
                {
                    _currentComparison.CompType = ComparisonType.Threshold;
                }

                _pairing.Push(_currentComparison);

                // Block dice Buttons

                _enemiesInRoom[_currentComparison.EnemyIndex].InteractionEnabled(_currentComparison.EnemyDiceAndThresholdIndex, false);

                //_boss.InteractionEnabled(_currentComparison.EnemyDiceAndThresholdIndex, false);
                //RoomUI.DiceUI.DieInteraction(_currentComparison.PlayerDieIndex, false);

                await CheckAndDisplacePlayerDice();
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
            AudioManager.PlaySound(Consts.IDs.Audio.UIClip.UI_Combat_RollButton);
            base.OnRollDice();
        }
        protected override async void S2C_ReqDiceRollReceive(S2C_ReqDiceRoll msg)
        {
            if (msg.Success == ErrorCode.Success)
            {
                if (!msg.IsFirstRoll)
                {
                    await InstantiateEnemyDice(msg.Enemies);
                }

                base.S2C_ReqDiceRollReceive(msg);
            }
        }
        protected override void InstanceEnemy(WarlockBossRoomData roomData)
        {
            _boss = RoomUI.InstantiateEnemy(roomData);
            _roomData = roomData;

            ((IEnemyBase)_boss).Init(roomData.Boss, OnEnemyDieCliked, _camera, PoolManager);

            _boss.InteractionEnabled(false);

            var boss = (_boss as WarlockBossEnemy);

            var compType = (boss.EnemyData as WarlockBossEnemyData).CompType;

            boss.ChangeDieValues(compType);
            RoomUI.ChangeState(compType);
            RoomUI.SetBossLifeValue(roomData.Boss.StartingLife, roomData.Boss.StartingLife);

            _enemiesInRoom.Add(_boss);
        }

        protected override void OnBetAccept(bool accepted)
        {
			base.OnBetAccept(accepted);
            _netSender.ReqBossDoubleBet(accepted, S2C_ReqDoubleBet);
            AudioManager.PlaySound(Consts.IDs.Audio.UIClip.Combat_IncreasedDifficulty);
        }

        protected override async void S2C_ReqDoubleBet(S2C_ReqDoubleBet msg)
        {
            if (msg.Success == ErrorCode.Success)
            {
                if (msg.Bet.IsBetDoubled)
                {
                    RoomUI.SetBossLifeValue(_roomData.Boss.StartingLife, _roomData.Boss.StartingLife);

                    // Get boss instance and update his values
                    var bossData = msg.Enemies.FirstOrDefault(x => x is BossEnemyBaseData);
                    var bossInstance = _enemiesInRoom.FirstOrDefault(x => x.EnemyData.EnemyIndex == bossData.EnemyIndex);
                    if (bossInstance is not null)
                    {
                        bossInstance.OnBetIncreased();
                    }

                    // Update boss ice and initialize companions
                    var companionsDatas = msg.Enemies?.Where(x => x != bossData).ToList();
                    var companionsInstances = RoomUI.InstantiateCompanions(_roomData).ToList();
                    _enemiesInRoom.AddRange(companionsInstances);

                    for (int i = 0; i < companionsDatas.Count; i++)
                    {
                        var enemyData = companionsDatas[i] as NonHumanEnemyData;

                        // Get the first enemy instance that match with the data race and that is not assigned.
                        var unnasignedEnemy = _enemiesInRoom?.FirstOrDefault(x => x.EnemyData == null && x.Type == enemyData.Race);

                        if (unnasignedEnemy is null)
                        {
                            Debug.LogWarning($"<color=red>Don't find any enemy instance with index {enemyData.EnemyIndex}</color>");
                            continue;
                        }

                        (unnasignedEnemy as IEnemyBase).Init(enemyData, OnEnemyDieCliked, _camera, PoolManager);
                        unnasignedEnemy.InteractionEnabled(false);
                    }

                    Debug.Log("Total enemies: " + _enemiesInRoom.Count);

                    RoomUI.DiceUI.SpawnDices(_enemiesInRoom.Count - 1 + _roomData.StartingDiceCount);
                    await InstantiateEnemyDice(msg.Enemies?.TakeLast(msg.Enemies.Length - 1)?.ToArray());
                }
            }


            base.S2C_ReqDoubleBet(msg);
        }

        protected override void OnClosed()
        {
            // Since this is the last room, the system will destroy it automatically.
            EventsNotifier.DeleteEvent(this, GameEvent.OnBossCombatWin);
        }

        protected override void S2C_ReqPairsComparisonReceive(S2C_ReqPairsComparison res)
        {
            //var diceEnemies = res.EnemiesDiceAntThreshold.Select(x => x as IDiceEnemyData).ToArray();


            //--RoomUI.RevealEnemiesDice(new IEnemyBase[] { _boss }, diceEnemies);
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
                    var bossComparisonResult = res.Results[i] as PairCompareNonHumanResult;
                    Debug.Log(bossComparisonResult.CanEnemyReceiveDamage);
                    Debug.Log(GetComparisonLog(bossComparisonResult));

                    var enemy = _enemiesInRoom[bossComparisonResult.PairCompare.EnemyIndex];

                    // Update the local enemy data according the received data
                    var newEnemyData = (NonHumanEnemyData)res.EnemiesDiceAntThreshold?.First(x => (x as NonHumanEnemyData).EnemyIndex == bossComparisonResult.PairCompare.EnemyIndex);
                    enemy.UpdateData(newEnemyData);

                    if (bossComparisonResult.IsWin)
                    {
                        if (bossComparisonResult.CanEnemyReceiveDamage)
                        {
                            RoomUI.SetEnemyDamageFeedback(enemy, bossComparisonResult.EnemyLifePairing.EndLife,
                                $"{(bossComparisonResult.EnemyLifePairing.LifeOnCompare == 0 ? "-1" : $"-{bossComparisonResult.EnemyLifePairing.LifeOnCompare}")}");
                        }
                        else // If not, indicate that the hero missed the attack
                        {
                            AudioManager.PlaySound(Consts.IDs.Audio.UIClip.UI_Combat_Miss);
                            RoomUI.SetEnemyDamageFeedback(enemy, bossComparisonResult.EnemyLifePairing.EndLife, "Miss", true);
                        }

                    }
                    else // If not, show the hero damage feedback
                    {
                        RoomUI.SetPlayerDamageFeedback(_heroController, $"-{bossComparisonResult.PlayerLifePairing.LifeOnCompare}");
                    }

                    // Increase enemy size temporarily
                    enemy.ModifyScale(true);

                    yield return ShowEnemyPairing(enemy, bossComparisonResult);

                    // Set enemy size as default
                    enemy.ModifyScale(false);

                    //// If someone died in this turn, check who is an break the loop
                    if (bossComparisonResult.PairCompare.IsSomeoneDead && 
                        ((!bossComparisonResult.IsWin && res.PlayerLife <= 0) || 
                        (bossComparisonResult.IsWin && _enemiesInRoom.All(x => !x.EnemyData.IsAlive))))
                    {
                        break;
                    }
                }

                // Once the attacks end, restart some enemy values
                _diceUIPairing.Clear();

                _enemiesInRoom?.ForEach(x =>
                {
                    ActiveAliveEnemy(x);
                });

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
                _netSender.ReqOrcCompTypeChange(false, default, (rlt) =>
                {
                    var boss = (_boss as WarlockBossEnemy);
                    var compType = (boss.EnemyData as WarlockBossEnemyData).CompType;

                    boss.ChangeDieValues(compType);
                    RoomUI.ChangeState(compType);
                    //RoomUI.HideEnemiesDice(new IEnemyBase[] { _boss }, new IDiceEnemyData[] { (BossEnemyBaseData)_boss.EnemyData });

                    OnGetCombatRoomActivityRequest(msg);
                });
            });
        }

        protected override void OnGetCombatRoomActivityRequest(S2C_ReqRoomResult msg)
        {
            base.OnGetCombatRoomActivityRequest(msg);

            if (msg.ResultInfo.ActivityResultType is ActivityResultType.PlayerVictory)
            { 
                var auxQuantity = 1;
                var auxStartKeyBalance = PlayerPrefs.GetInt("Keys", 0);
                var auxEndKeyBalance = auxStartKeyBalance + auxQuantity;
                var auxReferenceID = PlayerPrefs.GetInt("Dungeon", 0) switch
                {
                    0 => Consts.IDs.Analytics.TowerType.Garden,
                    1 => Consts.IDs.Analytics.TowerType.Ice,
                    2 => Consts.IDs.Analytics.TowerType.RockAndFire,
                    _ => throw new NotImplementedException(),
                };

                EventsNotifier.OnTriggerEvent(this, GameEvent.OnBossCombatWin);

                // Save the new keys balance
                PlayerPrefs.SetInt("Keys", auxEndKeyBalance);

                // Send the analytics
                PlayfabAnalytics._instance.UpdateCommodity(
                    CommodityID.Key,
                    TransactionType.Receive,
                    auxQuantity,
                    (auxReferenceID, "tower_completed" ),
                    false,
                    startBalance: auxStartKeyBalance);
                
            }
        }   

        protected override void SetEnemiesInteraction(bool enabled)
        {
            for (int i = 0; i < _enemiesInRoom.Count; i++)
            {
                _enemiesInRoom[i].InteractionEnabled(enabled);
            }
        }
    }
}
