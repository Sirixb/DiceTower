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
        [SerializeField] private RouletteController rouletteController;
        [SerializeField] private Sprite tempSprite;

        public override void SetRoom(RoomData roomData, PlayerData playerData, int roomIndex)
        {
            _uiHandler.ShowView("Treasure");


            PrizeData[] prizeData = new PrizeData[roomData.Treasure.prizes.Count];
            for (int i = 0; i < roomData.Treasure.prizes.Count; i++)
            {
                prizeData[i] = new PrizeData();
                prizeData[i].title = roomData.Treasure.prizes[i].id;
                prizeData[i].amount = roomData.Treasure.prizes[i].amount.ToString();
                //prizeData[i].icon = AssetsManager.Instance.LoadSprite("RouletteSprites",roomData.Treasure.prizes[i].id);
                prizeData[i].icon = tempSprite;
            }

            rouletteController.Initialize(prizeData, 2);
        }

        public void Spin()
        {
            //rouletteController.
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