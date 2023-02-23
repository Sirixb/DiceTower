using Doozy.Runtime.Nody;
using Doozy.Runtime.UIManager.Containers;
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

        public UIPopup GetPopUpView(string _popUpName, bool _isShowing = true) { 
            var popUp = UIPopup.Get(_popUpName);
            if (_isShowing) popUp.Show();
            return popUp;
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