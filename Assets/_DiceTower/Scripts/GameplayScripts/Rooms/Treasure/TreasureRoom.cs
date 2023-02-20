using System.Collections;
using System.Collections.Generic;
using _DiceTower.Scripts.DataClasses;
using UnityEngine;

namespace _DiceTower.Scripts.GameplayScripts.Rooms
{
    public class TreasureRoom : AbstractRoom
    {
        private TreasureData _treasureData;
        [SerializeField] private RouletteController rouletteController;

        /// <summary>
        /// Sets the information of the room to play the dice game
        /// </summary>
        /// <param name="roomData">The data of the room</param>
        /// <param name="playerData">The data of the player</param>
        /// <param name="floor">The current floor</param>
        /// <param name="roomIndex">The index of the room</param>
        public override void SetRoom(RoomData roomData, PlayerData playerData, int floor, int roomIndex)
        {
            base.SetRoom(roomData, playerData, floor, roomIndex);
            _uiHandler.ShowView("Treasure");
        }

        public override void PlayRoom() => AskRouletteToServer(_floorIndex, _roomIndex);

        /// <summary>
        /// Sends a request to the server for the roulette
        /// </summary>
        /// <param name="floor">The current floor</param>
        /// <param name="roomIndex">The index of the room</param>
        private void AskRouletteToServer(int floor, int roomIndex)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>();
            parameters.Add("layerIndex", floor);
            parameters.Add("roomIndex", roomIndex);
            _requestHandler.SendRequest<RouletteResponse>("Roulette", parameters, InitializeRoulette);
        }
        /// <summary>
        /// Initializes the roulette with the data from the server
        /// </summary>
        /// <param name="result">Roulette response from the server</param>
        private void InitializeRoulette(RouletteResponse result)
        {
            InitializeRoulette(result.chosen.id);
        }
        /// <summary>
        /// Initializes the roulette with the data from the server
        /// </summary>
        /// <param name="chosenResult">Chosen result from the server</param>
        private void InitializeRoulette(string chosenResult)
        {
            List<PrizeData> prizeData = new List<PrizeData>();

            for (int i = 0; i < _roomData.Treasure.prizes.Count; i++)
            {
                prizeData.Add(new PrizeData());
                prizeData[i].title = _roomData.Treasure.prizes[i].id;
                prizeData[i].amount = _roomData.Treasure.prizes[i].amount.ToString();
                prizeData[i].icon =
                    AssetsManager.Instance.LoadSprite("RouletteSprites", _roomData.Treasure.prizes[i].id);
            }

            PrizeData chosenPrize = prizeData.Find((x => x.title == chosenResult));
            int index = prizeData.IndexOf(chosenPrize);
            //prizeData.Select(x => x.title == rouletteResponse.chosen.id));
            rouletteController.OnEndSpin -= EndSpin;
            rouletteController.OnEndSpin += EndSpin;
            rouletteController.Initialize(prizeData, index);
        }
        /// <summary>
        /// Ends the spin
        /// </summary>
        private void EndSpin()
        {
            StartCoroutine(EndSpinDelayed());
        }
        /// <summary>
        /// Delays the end of the spin
        /// </summary>
        /// <returns>WaitForSeconds to delay the end of the spin</returns>
        private IEnumerator EndSpinDelayed()
        {
            yield return new WaitForSeconds(1);
            CompleteRoom();
        }
        
        /// <summary>
        /// Accepts the bet
        /// </summary>
        /// <param name="isAccepted">Boolean to accept or decline the bet</param>
        protected override void AcceptBet(bool isAccepted)
        {
            throw new System.NotImplementedException();
        }
        
    }
}