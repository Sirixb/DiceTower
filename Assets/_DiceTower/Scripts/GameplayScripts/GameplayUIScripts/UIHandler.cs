using Doozy.Runtime.Nody;
using UnityEngine;

namespace _DiceTower.Scripts.GameplayScripts.GameplayUIScripts
{
    public class UIHandler : MonoBehaviour, IService
    {
        [SerializeField] private FlowController flowController;

        /// <summary>
        /// Sets the active node by name
        /// </summary>
        /// <param name="node">The node to be activated</param>
        public void ShowView(string node)
        {
            Debug.Log($"Show {node}");
            flowController.SetActiveNodeByName(node);
        }
        /// <summary>
        /// Checks if the UIHandler is ready
        /// </summary>
        /// <returns>A boolean value; true if ready, false otherwise.</returns>
        public bool IsReady()
        {
            return true;
        }
    }
}