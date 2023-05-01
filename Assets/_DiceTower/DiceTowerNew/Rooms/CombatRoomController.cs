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
        public int EnemyCount { get; set; }

        private readonly PoolManager _poolManager;
        private readonly Camera _camera;
        private readonly PlayerDiceUIControl _playerDiceUIControl;
        private readonly ClientMsgSender _sender;

        private CombatRoomData _currentRoom;
        private PlayerRunData _runData;
        private PairCompare[] _pairing;

        public CombatRoomController(ClientMsgSender clientSender, PlayerDiceUIControl playerDiceControl, PoolManager poolManager, Camera camera)
        {
            _sender = clientSender;
            _poolManager = poolManager;
            _camera = camera;
            _playerDiceUIControl = playerDiceControl;

        }

        public override void OnInitialized(PlayerRunData runData, CombatRoomData roomData)
        {
            _runData = runData;
            _currentRoom = roomData;

            _pairing = new PairCompare[roomData.Enemies.Count];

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
                var globin = _poolManager.Spawn<GoblinEnemy>(PoolType.EnemyPool, "GoblinNew", pos[i], null) as IEnemyBase;

                globin.Init(new GoblinEnemyData() { Life = 1, EnemyIndex = i }, OnEnemyCliked, _camera);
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
            _sender.ReqDiceRoll(_currentRoom.Enemies.Count, _runData.Equipment, S2C_OnDiceRolled);
        }

        private void S2C_OnDiceRolled(S2C_ResponseBase msg)
        {
            var res = msg as S2C_ReqDiceRoll;

            if (res.Success == ErrorCode.Success)
            {
                _playerDiceUIControl.ShowDice(res.Dice);
            }
        }

        private void OnPlayerDieClick(DiePairInfo dieInfo)
        {
            SetPairValues(dieInfo.Index, dieInfo.Value, true);
            // Add to the pair list and if the pair is completed lock the buttons
        }

        private void OnEnemyCliked(EnemyBase enemy)
        {
            var goblinData = enemy.Data as GoblinEnemyData;

            SetPairValues(goblinData.EnemyIndex, goblinData.CurrentThreshold, false);

            // Add to the pair list and if the pair is completed lock the buttons
        }

        private void SetPairValues(int index, int value, bool isPlayer)
        {
            var pairValue = _pairing[index];

            if (isPlayer)
            {
                pairValue.PlayerValue = value;
            }
            else
            {
                pairValue.EnemyValue = value;
            }

            _pairing[index] = pairValue;

            if(_pairing.Length == _currentRoom.Enemies.Count)
            {
                Debug.Log("Compare");
                _sender.ReqComparePairs(_pairing, S2C_OnPairsCompared);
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


                    if (compType == PairCompareResultType.Greater)
                    {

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
