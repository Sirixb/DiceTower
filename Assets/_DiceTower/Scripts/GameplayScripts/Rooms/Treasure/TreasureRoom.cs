using System;
using System.Collections.Generic;
using _DiceTower.Scripts.DataClasses;
using _DiceTower.Scripts.GameplayScripts.GameplayUIScripts;
using Timba.Patterns;
using UnityEngine;

namespace _DiceTower.Scripts.GameplayScripts.Rooms
{
    public class TreasureRoom : DiceRoomController
    {
        private TreasureData _treasureData;
        [SerializeField] private TreasureUI treasureUI;

        

        public override void SetRoom(RoomData roomData, PlayerData playerData, int roomIndex)
        {
            _uiHandler.ShowView("Treasure");
          
        }

        public override void AcceptBet(bool isAccepted)
        {
            throw new System.NotImplementedException();
        }

        public override void Calculate(List<int> ints)
        {
            throw new System.NotImplementedException();
        }

        public override int GetEnemiesAmount()
        {
            throw new System.NotImplementedException();
        }

        public void OnSpinEnd()
        {
            Victory();
        }
    }
}