using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DiceTower
{
    public class NetRequest
    {
        private IRequestHandler _requesthandler;

        public NetRequest(IRequestHandler requestHandler)
        {
            _requesthandler = requestHandler;
        }

        public void SelectTowerRequest<T>(string name, string id, Action<T> callback)
        {
            _requesthandler.SendRequest(IDs.SelectTowerRequest, GetData(name, id), callback);
        }

        private Dictionary<string, object> GetData(string key, object data)
        {
            return new Dictionary<string, object>() { { key, data } };
        }
    }
}
