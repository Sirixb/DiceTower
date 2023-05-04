using PlayFab;
using PlayFab.ServerModels;
using System.Threading.Tasks;

namespace Timba.DiceTower.AzureFunctions.PlayerData {
    /// <summary>Helper class that contains common PlayerData functions used in Azure features</summary>
    public class AzurePlayerDataHelper {
        /// <summary>Get the data of the player registered in playfab</summary>
        /// <param name="_playfabID">The playfab ID of the player</param>
        /// <param name="_keys">The keys of the PlayerDatas to get</param>
        /// <returns>Async task that wait until the PlayerData is obtained</returns>
        public static async Task<GetUserDataResult> GetPlayerData(string _playfabID, string[] _keys) =>
             (await new PlayFabServerInstanceAPI().GetUserDataAsync(new GetUserDataRequest() {
                PlayFabId = _playfabID,
                Keys = new(_keys)
            })).Result;
    }
}