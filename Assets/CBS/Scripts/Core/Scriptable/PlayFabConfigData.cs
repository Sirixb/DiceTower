using UnityEngine;

namespace CBS.Scriptable
{
    [CreateAssetMenu(fileName = "PlayFabConfigData", menuName = "CBS/Add new PlayFab Config Data")]
    public class PlayFabConfigData : ExternalData
    {
        public override string ResourcePath => "PlayFabConfigData";

        public override string EditorPath => "Assets/CBS_External/Resources";

        public override string EditorAssetName => "PlayFabConfigData.asset";

        public string ExternalClassToRegisterAzureFunction;
    }
}
