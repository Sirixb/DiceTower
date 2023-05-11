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

        public void ReqDiceRoll(int diceCount, PlayerEquipment equipment, S2cCallback onResult)
        {
            var req = new C2S_ReqDiceRoll()
            {
                DiceCount = diceCount,
                Equipment = equipment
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

        public void ReqPlayer(S2cCallback s2cCallback)
        {

        }

        /// <summary>Get the currency of the player according the <see cref="IRequestHandler"/> source</summary>
        /// <param name="onResult">Callback invoked when the request has a result</param>
        public void ReqGetCurrency(Action<S2C_ReqCurrency> onResult) => _server?.GetPlayerCurrency(onResult);

        private void Send(C2S_MessageBase msg, S2cCallback onResult)
        {
            _server.SendRequest(msg, onResult);
        }

       
    }
}
