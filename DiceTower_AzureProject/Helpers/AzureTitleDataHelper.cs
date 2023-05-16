using PlayFab;
using PlayFab.ServerModels;
using System.Threading.Tasks;

namespace Timba.DiceTower.AzureFunctions.TitleData {
    /// <summary>Helper class that contains common TitleData functions used in Azure features</summary>
    public class AzureTitleDataHelper {
        /// <summary>Get the data of some title features registered in playfab</summary>
        /// <param name="_keys">The keys of the TitleDatas to get</param>
        /// <returns>Async task that wait until the TitleData is obtained</returns>
        public static async Task<GetTitleDataResult> GetTitleData(string[] _keys) =>
             (await new PlayFabServerInstanceAPI().GetTitleDataAsync(new GetTitleDataRequest() {
                Keys = new(_keys)
            })).Result;
    }
}