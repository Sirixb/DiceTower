using DiceTower;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DiceTowerNew
{
    public class CombatRoomController : RoomBase
    {
        public int EnemyCount { get; set; }

        private readonly PoolManager _poolManager;

        public CombatRoomController(PoolManager poolManager)
        {
            _poolManager = poolManager;
        }

        public override void OnInitialized()
        {
            for (int i = 0; i < 5; i++)
            {
                var globin = _poolManager.Spawn<GoblinEnemy>(PoolType.EnemyPool, "GoblinNew");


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
