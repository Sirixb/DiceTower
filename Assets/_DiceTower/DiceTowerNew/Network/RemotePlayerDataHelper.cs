using Newtonsoft.Json;
using PlayFab;
using PlayFab.ClientModels;
using PlayFab.CloudScriptModels;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DiceTowerNew
{
    /// <summary>Helper class that contains common PlayerData functions used in remote features</summary>
    public class RemotePlayerDataHelper {
        ///// <summary>Sends a request to the PlayFab Cloud Script Server (Azure) to get processed data</summary>
        ///// <typeparam name="C2S_MessageBaseType">The expected sub-class PlayerData of <see cref="C2S_MessageBase"/> base</typeparam>
        ///// <param name="_functionName">Name of the Azure Function</param>
        ///// <param name="_functionParameter">The data to be passed into the function</param>
        ///// <param name="_callback">The callback containing the result of the function</param>
        //public static void SendRequestToAzure<C2S_MessageBaseType>(string _functionName, Dictionary<string, object> _functionParameter, Action<S2C_ResponseBase> _callback) 
        //    where C2S_MessageBaseType : C2S_MessageBase, new() 
        //{ 
        //    // Call unity cloudscript with a function name to link with Azure function with the same one
        //    PlayFabCloudScriptAPI.ExecuteFunction(
        //        // Request parameters
        //        new ExecuteFunctionRequest() 
        //        {
        //            //This should be the name of your Azure Function that you created.
        //            FunctionName = _functionName, 
                    
        //            //This is the data that you would want to pass into your function. -> new Dictionary<string, object>() { { "ID", "Value" } }
        //            FunctionParameter = new { Keys = _functionParameter },
        //        },

        //        // On Success, 
        //        result => {
        //            var s2cMessage = result.FunctionResultTooLarge ?? false
        //                ? new S2C_ResponseBase() { ErrorMessage = $"The function result is to large for its interpretation {result.Error.Message}" }
        //                : JsonConvert.DeserializeObject<S2C_ResponseBase>(result.FunctionResult.ToString());

        //            _callback?.Invoke(s2cMessage);
        //        },

        //        // On error, show error message 
        //        _onError => _callback?.Invoke(new S2C_ResponseBase() { ErrorMessage = _onError.ErrorMessage }));
        //}

        ///// <summary>Send a request directly to Playfab to get simply PlayerData</summary>
        ///// <typeparam name="C2S_MessageBaseType">The expected sub-class PlayerData of <see cref="IPlayerData"/> base</typeparam>
        ///// <param name="_key">The key used to get the playerData</param>
        ///// <param name="_callback">The callback containing the result of the function</param>
        //public static void GetPlayerData<C2S_MessageBaseType>(string _key, Action<S2C_ResponseBase> _callback) where C2S_MessageBaseType : C2S_MessageBase, new() {
        //    PlayFabClientAPI.GetUserData(
        //        new GetUserDataRequest() { Keys = { _key } },

        //        // On Success, return the requested PlayerData
        //        result => {
        //            // Try to deserialize the data into the sub-class expected and invoked the call with this information
        //            try { _callback?.Invoke(JsonConvert.DeserializeObject<S2C_ResponseBase>(result.Data[_key].ToString())); }

        //            // If the deserialization doesn't has the correct type, invoke the callback sending the error
        //            catch (Exception _error) { _callback?.Invoke(new S2C_ResponseBase { ErrorMessage = _error.Message }); }
        //        },

        //        // On error, show error message 
        //        _error => _callback?.Invoke(new S2C_ResponseBase() { ErrorMessage = _error.ErrorMessage }));
        //}

        ///// <summary>Send a request using CBS to get each currency that the player has</summary>
        ///// <param name="_callback">The callback containing the result of the function</param>
        //public static void GetPlayerCurrencyData(Action<S2C_ReqCurrency> _callback) {
        //    CBSModule.Get<CBSCurrencyModule>()?.GetProfileCurrencies(
        //        result => {
        //            var currencies = result?.Currencies
        //                ?.ToDictionary(x => { Enum.TryParse(x.Key, out CurrencyType _result); return _result; }, x => x.Value?.Value ?? 0)
        //                ?.Where(X => X.Key is not CurrencyType.None)
        //                ?.ToDictionary(x => x.Key, x => x.Value);

        //            _callback?.Invoke(currencies is not null
        //                ? new S2C_ReqCurrency() { Success = ErrorCode.Success, Currency = currencies }
        //                : new S2C_ReqCurrency() { Success = ErrorCode.Fail, ErrorMessage = result.Error?.Message ?? "There aren't currencies registered to this player" });
        //        });
        //}
    }
}
