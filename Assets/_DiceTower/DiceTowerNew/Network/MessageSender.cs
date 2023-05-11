using DiceTower.Shared;
using PlayFab;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DiceTowerNew
{
    public interface IRequestHandler
    {
        void SendRequest<T>(T msg, S2cCallback onResult) where T : C2S_MessageBase, new();

        void GetPlayerCurrency(Action<S2C_ReqCurrency> s2c_ReqCurrency);
    }

    public delegate void S2cCallback(S2C_ResponseBase response);

    public class ClientMsgSender
    {
        private readonly IRequestHandler _server;

        public ClientMsgSender(IRequestHandler server)
        {
            _server = server;
        }

        public void ReqDiceRoll(int diceCount, S2cCallback onResult)
        {
            var req = new C2S_ReqDiceRoll()
            {
                DiceCount = diceCount,
            };

            Send(req, onResult);
        }

        public void ReqTower(S2cCallback onResult)
        {
            var req = new C2S_ReqTower();

            Send(req, onResult);
        }

        public void ReqRunLost(S2cCallback onResult)
        {
            var req = new C2S_ReqRunLost();

            Send(req, onResult);
        }

        // TODO: This is for the home menu
        public void ReqTowersInfo(S2cCallback onResult) { }

        public void ReqReward(S2cCallback onResult, params RewardInfo[] rewards)
        {
            var req = new C2S_ReqRewards()
            {
                RewardsInfo = rewards
            };

            Send(req, onResult);
        }

        public void ReqComparePairs(S2cCallback onResult, params PairCompare[] comparisons)
        {
            var req = new C2S_ReqPairsComparison()
            {
                Pairs = comparisons
            };

            Send(req, onResult);
        }

        public void ReqGeneratedRoom(RoomType roomData, S2cCallback onResult)
        {
            var req = new C2S_ReqGeneratedRoom()
            {
                RoomType = roomData
            };

            Send(req, onResult);
        }

        public void ReqTowerNextFloor(S2cCallback onResult)
        {
            var req = new C2S_ReqTowerNextFloor();

            Send(req, onResult);
        }

        /// <summary>Get the currency of the player according the <see cref="IRequestHandler"/> source</summary>
        /// <param name="onResult">Callback invoked when the request has a result</param>
        public void ReqGetCurrency(Action<S2C_ReqCurrency> onResult) => _server?.GetPlayerCurrency(onResult);


        public void ReqPlayerRunData(S2cCallback onResult)
        {
            throw new Exception("TODO");
        }

        /// <summary>'Amount's' negative values means substract.</summary>
        public void ReqAddCurrency(CurrencyType type, int amount, S2cCallback onResult)
        {
            throw new Exception("TODO");
        }

        public void ReqDecreasePlayerHealth(int lifeLost, S2cCallback onResult)
        {
            throw new Exception("TODO");
        }

        public void ReqIncreaseRunEnemyBeaten(int enemiesBeaten, S2cCallback onResult)
        {
            throw new Exception("TODO");
        }

        public void ReqCombatRoomActivityInfo(S2cCallback callback)
        {
            var req = new C2S_ReqCombatRoomActivityInfo();
            throw new Exception("TODO");

            Send(req, callback);
        }

        private void Send(C2S_MessageBase msg, S2cCallback onResult)
        {
            _server.SendRequest(msg, onResult);
        }


    }
}