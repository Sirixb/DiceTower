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

        public void OnReqDiceRoll(int diceCount, PlayerEquipment equipment, S2cCallback onResult)
        {
            var rollDiceMsg = new C2S_DiceRoll()
            {
                DiceCount = diceCount,
                Equipment = equipment
            };

            Send(rollDiceMsg, onResult);
        }

        private void Send(C2S_MessageBase msg, S2cCallback onResult)
        {
            _server.Send(msg, onResult);
        }
    }
}
