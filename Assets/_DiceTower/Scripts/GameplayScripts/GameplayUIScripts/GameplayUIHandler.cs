using Doozy.Runtime.Nody;
using UnityEngine;

namespace _DiceTower.Scripts.GameplayScripts.GameplayUIScripts
{
    public class GameplayUIHandler : MonoBehaviour, IService
    {
        [SerializeField] private FlowController flowController;

        public void ShowView(string node)
        {
            Debug.Log($"Show {node}");
            flowController.SetActiveNodeByName(node);
        }

        public bool IsReady()
        {
            return true;
        }
    }
}