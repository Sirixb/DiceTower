using PlayFab;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Analytics;

namespace DiceTowerNew
{
    // This is the base class for combat rooms both normal enemies and boss room
    public class CombatRoomController : RoomBase<CombatRoomData>
    {
        private readonly CombatRoomUI _combatRoomUI;
        private readonly List<EnemyBase> _enemiesInRoom;
        private readonly PoolManager _poolManager;
        private readonly ClientMsgSender _sender;
        private readonly Camera _camera;

        private CombatRoomData _currentRoom;
        private PlayerRunData _runData;

        private Stack<PairCompare> _pairing;

        private PairCompare _currentComparison;

        private Action _onRoomCompleted;
        private Action _onRoomLoss;

        public CombatRoomController(ClientMsgSender clientSender, CombatRoomUI combatRoomUI, PoolManager poolManager, Camera camera)
        {
            _sender = clientSender;
            _poolManager = poolManager;
            _camera = camera;
            _combatRoomUI = combatRoomUI;

            _enemiesInRoom = new List<EnemyBase>();
        }

        public override void OnInitialized(PlayerRunData runData, CombatRoomData roomData, Action onRoomCompleted, Action onRoomLoss)
        {
            _runData = runData;
            _currentRoom = roomData;

            _pairing = new Stack<PairCompare>();
            _currentComparison = new PairCompare();

            _onRoomCompleted = onRoomCompleted;
            _onRoomLoss = onRoomLoss;

            // TODO: the positions should be determined by the layout of the level.
            var pos = new Vector3[]
            {
                default,
                new Vector3(-53, 0, 0),
                new Vector3(53, 0, 0),
                new Vector3(0, 100, 0),
            };

            for (int i = 0; i < roomData.Enemies.Count; i++)
            {
                var enemy = _poolManager.Spawn<GoblinEnemy>(PoolType.EnemyPool, "GoblinNew", pos[i], null);

                ((IEnemyBase)enemy).Init(new GoblinEnemyData() { Life = 1, EnemyIndex = i }, OnEnemyCliked, _camera);

                // Enemies cannot be clicked before the player rolls the dices
                enemy.InteractionEnabled(false);

                _enemiesInRoom.Add(enemy);
            }

            UpdateStats();

            // Dice UI
            _combatRoomUI.DiceUI.Init(roomData.Enemies.Count, _poolManager, OnPlayerDieClick);
            _combatRoomUI.DiceUI.OnRollDice = OnRollDice;
        }

        private void OnRollDice()
        {
            // :Testing delete-----------------------
            _runData.Equipment.SetEquipment(BodyPart.Head, EquipmentType.PoisonusHelmet, 0);

            // req server to roll the dices
            _sender.ReqDiceRoll(_enemiesInRoom.Count(x => x.Data.IsAlive), _runData.Equipment, S2C_OnDicesRolled);
        }

        private void OnPlayerDieClick(DiePairInfo dieInfo)
        {
            _currentComparison.PlayerValue = dieInfo.Value;
            _currentComparison.PlayerDieIndex = dieInfo.Index;

            CheckComparison();

            // Add to the pair list and if the pair is completed lock the buttons
        }

        private void OnEnemyCliked(EnemyBase enemy)
        {
            var goblinData = enemy.Data as GoblinEnemyData;

            _currentComparison.EnemyValue = goblinData.CurrentThreshold;
            _currentComparison.EnemyIndex = goblinData.EnemyIndex;
            _currentComparison.CompType = ComparisonType.Threshold;


            CheckComparison();
            // Add to the pair list and if the pair is completed lock the buttons
        }

        private void CheckComparison()
        {
            if (_currentComparison.IsValid)
            {
                // When a comparison is finished move the stack.
                Debug.Log("P: " + _currentComparison.PlayerValue + " vs, E:" + _currentComparison.EnemyValue);
                _pairing.Push(_currentComparison);

                // Block Enemy Button
                _enemiesInRoom[_currentComparison.EnemyIndex].InteractionEnabled(false);
                _combatRoomUI.DiceUI.DieInteraction(_currentComparison.PlayerDieIndex, false);

                _currentComparison = new PairCompare();
            }

            if (_pairing.Count == _enemiesInRoom.Count(x => x.isActiveAndEnabled))
            {
                _sender.ReqComparePairs(_pairing.ToArray(), S2C_OnPairingCompleted);

                _currentComparison = new PairCompare();

                _pairing.Clear();
            }
        }

        private void S2C_OnDicesRolled(S2C_ResponseBase msg)
        {
            var res = msg as S2C_ReqDiceRoll;

            if (res.Success == ErrorCode.Success)
            {
                _combatRoomUI.DiceUI.ShowDice(res.Dice);

                // Enable enemies interaction, so the dices can be paired.
                SetEnemiesInteraction(true);
            }
        }

        private void S2C_OnPairingCompleted(S2C_ResponseBase msg)
        {
            var res = msg as S2C_ReqPairsComparison;

            if (res.Success == ErrorCode.Success)
            {
                for (int i = 0; i < res.Results.Length; i++)
                {
                    var comparisonResult = res.Results[i];

                    var diff = comparisonResult.Difference;

                    var enemy = _enemiesInRoom[comparisonResult.EnemyIndex];

                    if (comparisonResult.IsWin)
                    {
                        enemy.gameObject.SetActive(false);
                        enemy.Data.IsAlive = false;

                        Debug.Log("Win: " + diff);
                    }
                    else
                    {
                        enemy.InteractionEnabled(true);

                        _runData.Life -= diff;
                        UpdateStats();

                        Debug.Log("Loss: " + diff);
                    }
                }

                if (_runData.Life > 0)
                {
                    // RPH: This checks if the room is clear (no enemies left)
                    if (_enemiesInRoom.All(x => !x.Data.IsAlive))
                    {
                        _combatRoomUI.DiceUI.Restart(false);

                        _onRoomCompleted?.Invoke();
                        Debug.Log("Room is clear, player wins!");
                    }
                    else
                    {
                        SetEnemiesInteraction(false);

                        _combatRoomUI.DiceUI.Restart();
                    }
                }
                else
                {
                    Debug.Log("Player died, run lost");

                    SetEnemiesInteraction(false);

                    _combatRoomUI.DiceUI.Restart(false);
                }

            }
            else
            {
                Debug.LogError("Pair comparison error");
            }
        }

        private void UpdateStats()
        {
            _combatRoomUI.StatsUI.SetCoinsValue(_runData.Coins);
            _combatRoomUI.StatsUI.SetLifeValue(_runData.Life);
        }

        private void SetEnemiesInteraction(bool enabled)
        {
            for (int i = 0; i < _enemiesInRoom.Count; i++)
            {
                _enemiesInRoom[i].InteractionEnabled(enabled);
            }
        }
        public override void Update()
        {

        }

        public override void OnClosed()
        {

        }
    }
}
