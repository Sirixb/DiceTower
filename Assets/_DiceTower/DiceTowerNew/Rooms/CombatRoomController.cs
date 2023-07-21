using DiceTower;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

namespace DiceTowerNew
{
    public class CombatRoomController : CombatControllerBase<CombatRoomData, CombatRoomUI>
    {
        protected List<NonHumanEnemy> _enemiesInRoom;

        protected override List<IEnemyBase> Enemies => _enemiesInRoom
            ?.Where(x => x is not null and { EnemyData: not null and { IsAlive: true } })
            ?.Select(x => x as IEnemyBase)?.ToList();


        // If another room needs any of these please abstract.
        public CombatRoomController(ClientMsgSender clientSender, Camera camera, GameAssetsManager assetManager, EventsNotifier eventsNotifier) : base(clientSender, camera, assetManager, eventsNotifier)
        {
            RoomMusic = Consts.IDs.Audio.MusicClip.M_Combat;

            _enemiesInRoom = new();

            EventsNotifier.CreateEvent(this, GameEvent.OnEnterCombatRoom);
            EventsNotifier.CreateEvent(this, GameEvent.OnCombatWin);
        }

        protected override async void OnInitialized(PlayerRunData runData, CombatRoomData roomData)
        {
            _enemiesInRoom.Clear();

            ShowInitialBetAnalytics(runData);
            base.OnInitialized(runData, roomData);
            await InstantiateEnemyDice(roomData.Enemies);
            ActiveBetOption(runData);

            await EventsNotifier.OnTriggerEvent(this, GameEvent.OnEnterCombatRoom);


            RoomUI.Initialize(_netSender, _assetsManager);
        }

        protected override void OnBetAccept(bool accepted)
        {
            base.OnBetAccept(accepted);
            AudioManager.PlaySound(Consts.IDs.Audio.UIClip.Combat_IncreasedDifficulty);
            Debug.Log("Accept: " + accepted);
            _netSender.ReqDoubleBet(accepted, S2C_ReqDoubleBet);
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
            base.OnRollDice();
            AudioManager.PlaySound(Consts.IDs.Audio.UIClip.UI_Combat_RollButton);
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

        //protected override void OnEnemyDieCliked(EnemyDieUI enemyDie, int enemyIndex, DiePairInfo dieInfo)
        //{
        //    _currentComparison.CompType = ComparisonType.Threshold;
        //    base.OnEnemyDieCliked(enemyDie, enemyIndex, dieInfo);
        //}

        protected override void OnEnemyDieCliked(Dice3D enemyDie, int enemyIndex, DiePairInfo dieInfo)
        {
            _currentComparison.CompType = ComparisonType.Threshold;
            base.OnEnemyDieCliked(enemyDie, enemyIndex, dieInfo);
        }

        protected override async void CheckPairsComparison()
        {
            // Check if the dice indeces are set properly
            if (_currentComparison.IsValid)
            {
                // When a comparison is finished move the stack.
                Debug.Log($"<color=blue>Player index: {_currentComparison.PlayerDieIndex}</color> vs <color=red>Enemy index: {_currentComparison.PlayerDieIndex}</color>");
                _pairing.Push(_currentComparison);

                // Block dice Buttons
                //_enemiesInRoom[_currentComparison.EnemyIndex].InteractionEnabled(_currentComparison.EnemyDiceAndThresholdIndex, false);
                //RoomUI.DiceUI.DieInteraction(_currentComparison.PlayerDieIndex, false);

                await CheckAndDisplacePlayerDice();
            }

            if (_pairing.Count == _enemiesInRoom.Count(x => x.isActiveAndEnabled))
            {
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
                Debug.Log("each call this");
                if (msg.Bet.IsBetDoubled)
                {
                    Action onBetCallback = () =>
                    {
                        for (int i = 0; i < _enemiesInRoom.Count; i++)
                        {
                            var enemy = _enemiesInRoom[i];
                            var newEnemyData = msg.Enemies.FirstOrDefault(x => (x as NonHumanEnemyData).EnemyIndex == enemy.EnemyData.EnemyIndex);

                            enemy.UpdateData(newEnemyData);
                            enemy.OnBetIncreased();
                        }
                        RoomUI.DiceUI.SpawnDices(_enemiesInRoom.Count);
                    };
                    if (_enemiesInRoom.Count == 1 && _enemiesInRoom[0].EnemyData.Race == EnemyRaceType.Orc)
                    {
                        _netSender.ReqOrcDoubleBet(msg.Bet.IsBetDoubled, async (msg) =>
                        {
                            RoomUI.ClearEnemyDice();

                            // Instantiate the enemies from the room data
                            CombatRoomData combatRoomData = new CombatRoomData();

                            var enemiesData = msg.Enemies.TakeLast(msg.Enemies.Length - 1)?.Select(x => x as NonHumanEnemyData).ToArray();
                            combatRoomData.Enemies = enemiesData;

                            var result = RoomUI.InstantiateOrcEnemies(enemiesData);
                            _enemiesInRoom = _enemiesInRoom.Concat(result).ToList();

                            for (int i = 0; i < enemiesData.Length; i++)
                            {
                                // Initialize the enemies from the interface and set the callback for when they are clicked
                                ((IEnemyBase)_enemiesInRoom[i + 1]).Init(
                                    combatRoomData.Enemies[i],
                                    OnEnemyDieCliked,
                                    _camera,
                                    PoolManager);

                                // Enemies cannot be clicked before the player rolls the dices
                                _enemiesInRoom[i + 1].InteractionEnabled(false);
                            }

                            _pairing.Clear();
                            _diceUIPairing.Clear();

                            await InstantiateEnemyDice(msg.Enemies);

                            onBetCallback?.Invoke();
                        });
                    }
                    else
                    {
                        onBetCallback?.Invoke();
                    }
                }
            }

            base.S2C_ReqDoubleBet(msg);
        }

        protected override void S2C_ReqPairsComparisonReceive(S2C_ReqPairsComparison res)
        {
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
                    Debug.Log(GetComparisonLog(comparisonResult));

                    // Get a reference of the current enemy
                    var enemy = _enemiesInRoom[comparisonResult.PairCompare.EnemyIndex];

                    // Update the local enemy data according the received data
                    var newEnemyData = (NonHumanEnemyData)res.EnemiesDiceAntThreshold?.FirstOrDefault(x => (x as NonHumanEnemyData).EnemyIndex == comparisonResult.PairCompare.EnemyIndex);
                    enemy.UpdateData(newEnemyData);

                    // If the Hero won the comparisson, make damage to the enemy and show its on feedback text
                    if (comparisonResult.IsWin)
                    {
                        RoomUI.SetEnemyDamageFeedback(enemy, $"{(comparisonResult.EnemyLifePairing.LifeOnCompare == 0 ? "-1" : $"-{comparisonResult.EnemyLifePairing.LifeOnCompare}")}");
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
                    //GoblinEnemyArcher archerEnemy = x as GoblinEnemyArcher;
                    //if (archerEnemy != null && archerEnemy.EnemyData.IsAlive)
                    //{
                    //    var goblinData = archerEnemy.EnemyData as GoblinArcherEnemyData;
                    //    var goblinUi = archerEnemy.EnemyUIControl as GoblinEnemyArcherUIControl;
                    //    goblinUi.UpdateValue();
                    //}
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

            _netSender.ReqCombatRoomActivityResult(msg =>
            {
                OnGetCombatRoomActivityRequest(msg);
            });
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
