using DiceTower.Remote.PlayerData;
using System;
using System.Collections.Generic;

namespace DiceTowerNew {
    /// <summary>Remote version of the <see cref="IRequestHandler"/> that uses Azure as server database</summary>
    public class RemoteRequestHandler : IRequestHandler {
        /// <summary>Make a request using a helper that will communicate with the GetCurrency CBS function</summary>
        /// <param name="s2c_ReqCurrency">Callback invoked when the request made process the data</param>
        public void GetPlayerCurrency(Action<S2C_ReqCurrency> s2c_ReqCurrency) => RemotePlayerDataHelper.GetPlayerCurrencyData(s2c_ReqCurrency);

        /// <summary>Make a request using a helper that will communicate with the registered azure functions</summary>
        /// <typeparam name="T">Type of the sub-class that inheritd from <see cref="C2S_MessageBase"/></typeparam>
        /// <param name="msg">Sub-class type of the class <see cref="C2S_MessageBase"/> that will being serialize and register in playfab</param>
        /// <param name="onResult">Callback invoked when the request made process the data</param>
        public void SendRequest<T>(T msg, S2cCallback onResult) where T : C2S_MessageBase, new() =>
            RemotePlayerDataHelper.SendRequestToAzure<T>(
                msg.GetType().Name,
                new Dictionary<string, object>() { { msg.GetType().Name, msg } },
                c2s_MessageType => onResult?.Invoke(c2s_MessageType));
    }
}
