using System;
using System.Collections.Generic;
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
        private readonly PoolManager _poolManager;
        private readonly Camera _camera;
        private readonly PlayerDiceUIControl _playerDiceUIControl;
        private readonly ClientMsgSender _sender;

        private CombatRoomData _currentRoom;
        private PlayerRunData _runData;

        private Stack<PairCompare> _pairing;

        private readonly List<EnemyBase> _enemiesInRoom;

        private PairCompare _currentComparison;

        public CombatRoomController(ClientMsgSender clientSender, PlayerDiceUIControl playerDiceControl, PoolManager poolManager, Camera camera)
        {
            _sender = clientSender;
            _poolManager = poolManager;
            _camera = camera;
            _playerDiceUIControl = playerDiceControl;

            _enemiesInRoom = new List<EnemyBase>();
        }

        public override void OnInitialized(PlayerRunData runData, CombatRoomData roomData)
        {
            _runData = runData;
            _currentRoom = roomData;

            _pairing = new Stack<PairCompare>();
            _currentComparison = new PairCompare();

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

                _enemiesInRoom.Add(enemy);
            }

            _playerDiceUIControl.Init(_poolManager, OnPlayerDieClick);
            _playerDiceUIControl.OnRollDice = OnRollDice;
        }

        // Server side.
        
        private void OnRollDice()
        {
            // :Testing delete-----------------------
            _runData.Equipment.SetEquipment(BodyPart.Head, EquipmentType.PoisonusHelmet, 0);

            // req server to roll the dice
            _sender.ReqDiceRoll(_currentRoom.Enemies.Count, _runData.Equipment, S2C_OnDicesRolled);
        }

        private void S2C_OnDicesRolled(S2C_ResponseBase msg)
        {
            var res = msg as S2C_ReqDiceRoll;

            if (res.Success == ErrorCode.Success)
            {
                _playerDiceUIControl.ShowDice(res.Dice);
            }
        }

        private void OnPlayerDieClick(DiePairInfo dieInfo)
        {
            _currentComparison.PlayerValue = dieInfo.Value;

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

                _currentComparison = new PairCompare();
            }

            if (_pairing.Count == _enemiesInRoom.Count(x => x.isActiveAndEnabled))
            {
                _sender.ReqComparePairs(_pairing.ToArray(), S2C_OnPairingCompleted);

                _currentComparison = new PairCompare();

                _pairing.Clear();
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
                    
                    if (comparisonResult.IsWin)
                    {
                        _enemiesInRoom[comparisonResult.EnemyIndex].gameObject.SetActive(false);

                        Debug.Log("Win: " + diff);
                    }
                    else
                    {
                        Debug.Log("Loss: " + diff);
                    }
                }

                // RPH: Check if room is clear
                if (_enemiesInRoom.All(x => !x.isActiveAndEnabled))
                {
                    Debug.Log("Room is clear, player wins!");
                }
            }
            else
            {
                Debug.LogError("Pair comparison error");
            }
        }

        public override void Update()
        {

        }

        public override void OnClosed()
        {

        }

        private void OnCompareDices()
        {

        }
    }
}
