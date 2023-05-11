using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DiceTowerNew
{
    public class LocalRequestHandler : IRequestHandler
    {
        private readonly RequestFunctionSolver _server;

        public LocalRequestHandler()
        {
            _server = new RequestFunctionSolver();
        }

        /// <summary>
        /// TODO: Get the info from some file using SaveDataManager or somenthing like that
        /// </summary>
        /// <param name="s2c_ReqCurrency"></param>
        /// <exception cref="NotImplementedException"></exception>
        public void GetPlayerCurrency(Action<S2C_ReqCurrency> s2c_ReqCurrency) {
            throw new NotImplementedException();
        }

        public void SendRequest<T>(T msg, S2cCallback onResult) where T : C2S_MessageBase, new() {
            _server.CallFunction(msg, onResult);
        }
    }
}
