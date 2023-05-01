using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DiceTowerNew
{
    public class LocalRequestHandler : IRequestHandler
    {
        private readonly FakeServer _server;

        public LocalRequestHandler()
        {
            _server = new FakeServer();
        }

        public void Send(C2S_MessageBase msg, S2cCallback onResult)
        {
            _server.CallFunction(msg, onResult);
        }
    }
}
