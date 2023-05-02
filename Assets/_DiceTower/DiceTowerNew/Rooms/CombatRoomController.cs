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

        private readonly List<EnemyBase> _enemiesAlive;

        private PairCompare _currentComparison;

        public CombatRoomController(ClientMsgSender clientSender, PlayerDiceUIControl playerDiceControl, PoolManager poolManager, Camera camera)
        {
            _sender = clientSender;
            _poolManager = poolManager;
            _camera = camera;
            _playerDiceUIControl = playerDiceControl;

            _enemiesAlive = new List<EnemyBase>();
        }

        public override void OnInitialized(PlayerRunData runData, CombatRoomData roomData)
        {
            _runData = runData;
            _currentRoom = roomData;

            _pairing = new Stack<PairCompare>();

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

                _enemiesAlive.Add(enemy);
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
            SetPairValues(dieInfo.Value, true);
            // Add to the pair list and if the pair is completed lock the buttons
        }

        private void OnEnemyCliked(EnemyBase enemy)
        {
            var goblinData = enemy.Data as GoblinEnemyData;

            SetPairValues(goblinData.CurrentThreshold, false);

            // Add to the pair list and if the pair is completed lock the buttons
        }

        private void SetPairValues(int value, bool isPlayer)
        {
            if(_currentComparison == null)
            {
                _currentComparison = new PairCompare();
            }

            if (isPlayer)
            {
                _currentComparison.PlayerValue = value;
            }
            else
            {
                _currentComparison.EnemyValue = value;
            }

            if (_currentComparison.IsValid)
            {
                // When a comparison is finished move the stack.

                Debug.Log("P: " + _currentComparison.PlayerValue + " vs, E:" + _currentComparison.EnemyValue);
                _pairing.Push(_currentComparison);

                _currentComparison = new PairCompare();
            }

            if (_pairing.Count == _enemiesAlive.Count)
            {
                _sender.ReqComparePairs(_pairing.ToArray(), S2C_OnPairsCompared);

                _currentComparison = null;
                _pairing.Clear();
            }
        }

        private void S2C_OnPairsCompared(S2C_ResponseBase msg)
        {
            var res = msg as S2C_ReqPairsComparison;
            
            if (res.Success == ErrorCode.Success)
            {
                for (int i = 0; i < res.Results.Count; i++)
                {
                    var comparisonResult = res.Results[i];

                    var diff = comparisonResult.Difference;
                    var compType = comparisonResult.ComparisonType;

                    // this has issues, the right enemy isn't picked.
                    var enemy = _enemiesAlive[i];

                    if (compType == PairCompareResultType.Greater || compType == PairCompareResultType.Equal)
                    {
                        enemy.gameObject.SetActive(false);

                        // TODO: Not remove inside the loop.
                        //--_enemiesAlive.RemoveAt(i);

                        Debug.Log("Win: " + diff);
                    }
                    else
                    {
                        Debug.Log("Loss: " + diff);
                    }
                }
                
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
