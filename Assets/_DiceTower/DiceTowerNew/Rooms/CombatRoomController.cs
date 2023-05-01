using DiceTower;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    public class CombatRoomController : RoomBase<CombatRoomData>
    {
        public int EnemyCount { get; set; }

        private readonly PoolManager _poolManager;
        private readonly Camera _camera;
        private readonly PlayerDiceUIControl _playerDiceUIControl;

        public CombatRoomController(PlayerDiceUIControl playerDiceControl, PoolManager poolManager, Camera camera)
        {
            _poolManager = poolManager;
            _camera = camera;
            _playerDiceUIControl = playerDiceControl;
        }

        public override void OnInitialized(CombatRoomData roomData)
        {
            for (int i = 0; i < roomData.Enemies.Count; i++)
            {
                var globin = _poolManager.Spawn<GoblinEnemy>(PoolType.EnemyPool, "GoblinNew") as IEnemyBase;

                globin.Init(new GoblinEnemyData() { Life = 1 }, OnEnemyCliked, _camera);
            }

            _playerDiceUIControl.Init(_poolManager, OnPlayerDieClick);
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
