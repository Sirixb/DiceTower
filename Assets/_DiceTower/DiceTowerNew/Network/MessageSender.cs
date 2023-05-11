using DiceTower.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DiceTowerNew
{
    public interface IRequestHandler
    {
        void ReqPlayerRunData(Action<S2C_PlayerRunData> onResult);
        void ReqDiceRoll(C2S_ReqDiceRoll msg, Action<S2C_ReqDiceRoll> onResult);
        void ReqTower(C2S_ReqTower msg, Action<S2C_ReqTower> onResult);
        void ReqTowersInfo(Action<S2C_ResponseBase> onResult);
        void ReqRunLost(Action<S2C_ResponseBase> onResult);
        void ReqComparePairs(C2S_ReqPairsComparison msg, Action<S2C_ReqPairsComparison> onResult);
        void ReqGeneratedRoom(C2S_ReqGeneratedRoom msg, Action<S2C_ReqGeneratedRoom> onResult);
        void ReqTowerNextFloor(Action<S2C_ReqTowerNextFloor> onResult);








        void GetPlayerCurrency(Action<S2C_ReqCurrency> s2c_ReqCurrency);

    }

    public class ClientMsgSender
    {
        private readonly IRequestHandler _server;

        public ClientMsgSender(IRequestHandler server)
        {
            _server = server;
        }

        public void ReqDiceRoll(int diceCount, Action<S2C_ReqDiceRoll> onResult)
        {
            var msg = new C2S_ReqDiceRoll()
            {
                DiceCount = diceCount,
            };

            _server.ReqDiceRoll(msg, onResult);
        }

        public void ReqTower(int index, Action<S2C_ReqTower> onResult)
        {
            var msg = new C2S_ReqTower()
            {
                TowerIndex = index,
            };

            _server.ReqTower(msg, onResult);
        }

        public void ReqRunLost(Action<S2C_ResponseBase> onResult)
        {
            _server.ReqRunLost(onResult);
        }

        // TODO: This is for the home menu
        public void ReqTowersInfo(Action<S2C_ResponseBase> onResult)
        {
            _server.ReqTowersInfo(onResult);
        }

        public void ReqComparePairs(Action<S2C_ReqPairsComparison> onResult, params PairCompare[] comparisons)
        {
            var msg = new C2S_ReqPairsComparison()
            {
                Pairs = comparisons
            };

            _server.ReqComparePairs(msg, onResult);
        }

        public void ReqGeneratedRoom(int floorIndex, int roomIndex, Action<S2C_ReqGeneratedRoom> onResult)
        {
            var msg = new C2S_ReqGeneratedRoom()
            {
                FloorIndex = floorIndex,
                IndexIndex = roomIndex,
            };

            _server.ReqGeneratedRoom(msg, onResult);
        }

        public void ReqTowerNextFloor(Action<S2C_ReqTowerNextFloor> onResult)
        {
            _server.ReqTowerNextFloor(onResult);
        }

        public void ReqPlayerRunData(Action<S2C_PlayerRunData> onResult)
        {
            _server?.ReqPlayerRunData(onResult);
        }

        /// <summary>'Amount's' negative values means substract.</summary>
        public void ReqAddCurrency(CurrencyType type, int amount, Action<S2C_ResponseBase> onResult)
        {
            throw new Exception("TODO");
        }

        public void ReqDecreasePlayerHealth(int lifeLost, Action<S2C_ResponseBase> onResult)
        {
            throw new Exception("TODO");
        }

        public void ReqIncreaseRunEnemyBeaten(int enemiesBeaten, Action<S2C_ResponseBase> onResult)
        {
            throw new Exception("TODO");
        }

        public void ReqCombatRoomActivityInfo(Action<S2C_ResponseBase> callback)
        {
            var req = new C2S_ReqCombatRoomActivityInfo();
        }


        /// <summary>Get the currency of the player according the <see cref="IRequestHandler"/> source</summary>
        /// <param name="onResult">Callback invoked when the request has a result</param>
        public void ReqGetCurrency(Action<S2C_ReqCurrency> onResult) => _server?.GetPlayerCurrency(onResult);
    }
}