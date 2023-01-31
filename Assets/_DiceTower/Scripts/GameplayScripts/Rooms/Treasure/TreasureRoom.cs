using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using _DiceTower.Scripts.DataClasses;
using _DiceTower.Scripts.GameplayScripts.GameplayUIScripts;
using _DiceTower.Scripts.Testing;
using PlayFab.CloudScriptModels;
using Timba.Patterns;
using UnityEngine;
using Random = UnityEngine.Random;

namespace _DiceTower.Scripts.GameplayScripts.Rooms
{
    public class TreasureRoom : DiceRoomController
    {
        private TreasureData _treasureData;
        [SerializeField] private TreasureUI treasureUI;
        [SerializeField] private RouletteController rouletteController;
        [SerializeField] private Sprite tempSprite;

        public override void SetRoom(RoomData roomData, PlayerData playerData, int floor, int roomIndex)
        {
            base.SetRoom(roomData, playerData, floor, roomIndex);
            _uiHandler.ShowView("Treasure");
            AskRouletteToServer(floor, roomIndex);
        }

        private void AskRouletteToServer(int floor, int roomIndex)
        {
            if (TestingDiceTower.Instance.isServerLess)
            {
                int index = Random.Range(0, _roomData.Treasure.prizes.Count);
                
                InitializeRoulette(_roomData.Treasure.prizes[index].id);
                return;
            }

            Dictionary<string, object> parameters = new Dictionary<string, object>();
            parameters.Add("layerIndex", floor);
            parameters.Add("roomIndex", roomIndex);
            _requestHandler.SendRequest("Roulette", parameters, InitializeRoulette);
        }

        private void InitializeRoulette(ExecuteFunctionResult result)
        {
            RouletteResponse rouletteResponse =
                JsonUtility.FromJson<RouletteResponse>(result.FunctionResult.ToString());
            
            
            InitializeRoulette(rouletteResponse.chosen.id);
        }

        private void InitializeRoulette(string chosenResult)
        {
            List<PrizeData> prizeData = new List<PrizeData>();

            for (int i = 0; i < _roomData.Treasure.prizes.Count; i++)
            {
                prizeData.Add(new PrizeData());
                prizeData[i].title = _roomData.Treasure.prizes[i].id;
                prizeData[i].amount = _roomData.Treasure.prizes[i].amount.ToString();
                //prizeData[i].icon = AssetsManager.Instance.LoadSprite("RouletteSprites",roomData.Treasure.prizes[i].id);
                prizeData[i].icon = tempSprite;
            }

            PrizeData chosenPrize = prizeData.Find((x => x.title == chosenResult));
            int index = prizeData.IndexOf(chosenPrize);
            //prizeData.Select(x => x.title == rouletteResponse.chosen.id));
            rouletteController.OnEndSpin += EndSpin;
            rouletteController.Initialize(prizeData, index);
        }

        private void EndSpin()
        {
            StartCoroutine(EndSpinDelayed());
        }

        private IEnumerator EndSpinDelayed()
        {
            yield return new WaitForSeconds(1);
            Victory();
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