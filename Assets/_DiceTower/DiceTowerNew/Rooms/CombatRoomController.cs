using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.Analytics;

namespace DiceTowerNew
{
    public class CombatRoomController : RoomBase<CombatRoomData>
    {
        public int EnemyCount { get; set; }

        private readonly PoolManager _poolManager;
        private readonly Camera _camera;
        private readonly PlayerDiceUIControl _playerDiceUIControl;
        private readonly ClientMsgSender _sender;

        private CombatRoomData _currentRoom;
        private PlayerRunData _runData;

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

            var pos = new Vector3[]
            {
                new Vector3(),
                new Vector3(-53, 0, 0),
                new Vector3(53, 0, 0),
                new Vector3(0, 56, 0),
            };

            for (int i = 0; i < roomData.Enemies.Count; i++)
            {
                var globin = _poolManager.Spawn<GoblinEnemy>(PoolType.EnemyPool, "GoblinNew", pos[i], null) as IEnemyBase;

                globin.Init(new GoblinEnemyData() { Life = 1 }, OnEnemyCliked, _camera);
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
            _sender.OnReqDiceRoll(_currentRoom.Enemies.Count, _runData.Equipment, S2C_OnDiceRolled);
        }

        private void S2C_OnDiceRolled(S2C_ResponseBase response)
        {
            var roll = response as S2C_DiceRoll;

            if (roll.Success == ErrorCode.Success)
            {
                _playerDiceUIControl.ShowDice(roll.Dice);
            }
        }

        private void OnPlayerDieClick(DiePairInfo dieInfo)
        {

        }

        private void OnEnemyCliked(EnemyBase enemy)
        {
            var life = enemy.Data.Race;
            Debug.Log("Pair: " + life);


        }

        private void BeginComparison()
        {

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
