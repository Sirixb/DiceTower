using PlayFab;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DiceTowerNew
{
    public interface IRequestHandler
    {
        void Send(C2S_MessageBase msg, S2cCallback onResult);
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

        private void Send(C2S_MessageBase msg, S2cCallback onResult)
        {
            _server.Send(msg, onResult);

            //PlayFabCloudScriptAPI.ExecuteFunction(new PlayFab.CloudScriptModels.ExecuteFunctionRequest()
            //{
            //    Entity = new PlayFab.CloudScriptModels.EntityKey()
            //    {
            //        Id = PlayFabSettings.staticPlayer.EntityId,
            //        Type = PlayFabSettings.staticPlayer.EntityType,
            //    },
            //    FunctionName = "FuncName",
            //    FunctionParameter = ,

            //});
        }


    }
}
