using CBS;
using DiceTower.Shared;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using PlayFab;
using PlayFab.ServerModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Timba.DiceTower.AzureFunctions.PlayerData;

/// <summary>Helper class that contains common PlayerData functions used in Azure features</summary>
public class AzurePlayerDataHelper {
    /// <summary>Get the data of the player registered in playfab</summary>
    /// <param name="_playfabID">The playfab ID of the player</param>
    /// <param name="_keys">The keys of the PlayerDatas to get</param>
    /// <param name="_log">Los use to print information on backend console</param>
    /// <param name="_defaultDatas">A dictionary that contain the default values to create the datas when those are null</param>
    /// <returns>Async task that wait until the PlayerData is obtained</returns>
    public static async Task<GetUserDataResult> GetPlayerData(string _playfabID, string[] _keys, ILogger _log, Dictionary<string, object> _defaultDatas = null) {
        GettingData:

        // Try get every data defined into the keys array
        var getUserDataResult = await BaseAzureModule.FabServerAPI.GetUserDataAsync(new GetUserDataRequest() {
            PlayFabId = _playfabID,
            Keys = new(_keys)
        });

        if (getUserDataResult.Error is not null)
            _log.LogWarning($"Fail to get datas.\n\nError:\n{getUserDataResult.Error.ErrorMessage}");

        // If are lefting datas, get their keys and create them datas
        var leftingDataKeys = getUserDataResult is not null and { Result: not null }
            ? _keys.Where(x => !getUserDataResult.Result.Data.ContainsKey(x))?.ToList()
            : new(_keys);

        if (leftingDataKeys.Count > 0) { 
            _log.LogInformation($"Trying to create a new datas with keys:\n\n {leftingDataKeys?.Select(x => $"- {x}\n")}");

            // Create data for every one lefting
            var createUserDataResult = await UpdatePlayerData(
                _playfabID,
                _defaultDatas
                    ?.Where(x => leftingDataKeys.Contains(x.Key))
                    ?.ToDictionary(x => x.Key, y => y.Value),
                _log);

            // Go back to get the entire data again
            if (createUserDataResult is not null)
                goto GettingData;
        }

        return getUserDataResult?.Result;
    }

    /// <summary>Set or Create the data of the player registered in playfab</summary>
    /// <param name="_playfabID">The playfab ID of the player</param>
    /// <param name="_keyValuePairs">A dictionary that contain the values to modify the datas</param>
    /// <param name="_log">Los use to print information on backend console</param>
    /// <returns>Async task that wait until the PlayerData is modified</returns>
    public static async Task<UpdateUserDataResult> UpdatePlayerData(string _playfabID, Dictionary<string, object> _keyValuePairs, ILogger _log) { 
        // Try get every data defined into the keys array
        var updateUserDataResult = await BaseAzureModule.FabServerAPI.UpdateUserDataAsync(new UpdateUserDataRequest() { 
            PlayFabId = _playfabID,
            Data = _keyValuePairs?.ToDictionary(x => x.Key, y => y.Value is not null ? JsonConvert.SerializeObject(y.Value) : ""),
            Permission = UserDataPermission.Private
        });

        // Show a error message if the request fail
        if (updateUserDataResult.Error is not null) 
            _log.LogWarning($"Fail to modify or create datas.\n\nError:\n{updateUserDataResult.Error.ErrorMessage}");

        return updateUserDataResult?.Result;
    }

    /// <summary>Add/Subtract a specific currency quantity</summary>
    /// <param name="_playfabID">The playfab ID of the player</param>
    /// <param name="_currencyType">The currency type. Used to register as key for a dictionary</param>
    /// <param name="_quantity">The quantity of the <paramref name="_currencyType"/> currency defined</param>
    /// <returns>Async task that wait until the currency is modified</returns>
    public static async Task<ModifyUserVirtualCurrencyResult> ModifyCurrency(string _playfabID, CurrencyType _currencyType, int _quantity, ILogger _log) {
        PlayFabResult<ModifyUserVirtualCurrencyResult> modifyCurrencyResult = null;

        var cbsCurrencyProfile = await CurrencyModule.GetProfileCurrenciesAsync(_playfabID);

        // If the currency reach a negative value, add the difference to the quantity to implement
        if (cbsCurrencyProfile is not null and { Result: not null } &&
            cbsCurrencyProfile.Result.Currencies.TryGetValue(_currencyType.ToString(), out var cbsCurrencyModel) && 
            cbsCurrencyModel is not null)
        {
            // Set to the quantity value the neccesary value to reach zero and add the normal value if it's the case
            if (cbsCurrencyModel.Value < 0) {
                _log.LogInformation($"CurrencyInformation: Current currency is negative ({cbsCurrencyModel.Value}, {_currencyType}). It's neccesary to add its value in negative to reach zero quantity");
                _quantity = cbsCurrencyModel.Value < 0
                    ? Math.Abs(cbsCurrencyModel.Value) + (_quantity > 0 ? _quantity : 0)
                    : _quantity;
            }

            // If the difference between the current quantity and the quantity to add is minor than zero, set the quanty to add as the current quantity but in negative value
            else if (cbsCurrencyModel.Value + _quantity < 0) { 
                _log.LogInformation($"CurrencyInformation: Currency to add ({_quantity}, {_currencyType}) is negative and its result will being minor than zero ({cbsCurrencyModel.Value + _quantity}). It's neccesary to add current value ({cbsCurrencyModel.Value}) in negative to reach zero quantity");
                _quantity = -cbsCurrencyModel.Value;
            }
        }

        // If the quantity is positive, call the add currency function
        if (_quantity > 0) {
            modifyCurrencyResult = await BaseAzureModule.FabServerAPI.AddUserVirtualCurrencyAsync(
                new AddUserVirtualCurrencyRequest() {
                    PlayFabId = _playfabID,
                    Amount = _quantity,
                    VirtualCurrency = _currencyType.ToString(),
                });
        }

        // If the quantity is negative, call the substract currency function
        else if (_quantity < 0){
            modifyCurrencyResult = await BaseAzureModule.FabServerAPI.SubtractUserVirtualCurrencyAsync(
                new SubtractUserVirtualCurrencyRequest() {
                    PlayFabId = _playfabID,
                    Amount = Math.Abs(_quantity),
                    VirtualCurrency = _currencyType.ToString(),
                });
        }

        if (modifyCurrencyResult is not null and { Error: not null } )
            _log.LogWarning($"Fail to modify the currency.\n\nError:\n{modifyCurrencyResult.Error.ErrorMessage}");

        return modifyCurrencyResult?.Result;
    }
}