using System.Collections.Generic;
using _DiceTower.Scripts.DataClasses.DataScriptables;
using _DiceTower.Scripts.HomeScripts.HomeUI;
using _DiceTower.Scripts.Networking;
using PlayFab.CloudScriptModels;
using Timba.Patterns;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace _DiceTower.Scripts.HomeScripts.HomeControllers
{
    public class HomeController : MonoBehaviour
    {
        [SerializeField] private TowerContainer mainRoadTowers;
        [SerializeField] private MainUI mainUI;

        private RequestHandler _requestHandler;

        private void Start()
        {
            _requestHandler = ServiceLocator.Instance.GetService<RequestHandler>();
            Initialize();
        }

        private void Initialize()
        {
            mainUI.SetLevels(mainRoadTowers, 0);
            mainUI.SelectTower -= SelectTower;
            mainUI.SelectTower += SelectTower;
        }

        private void SelectTower(int towerSelected)
        {
            //TODO VALIDATE IF THAT TOWER IS UNLOCKED
            UserManager.Instance.SelectTower(towerSelected);
        }

        //MAYBE HERE WE HAVE TO SEND THE SERVER THE SELECTED LEVEL AND WAIT FOR RESPONSE 
        public void Battle()
        {
            Dictionary<string, object> data = new Dictionary<string, object>();
            int index = UserManager.Instance.GetSelectedTower();
            data.Add("towerName", mainRoadTowers.towers[index].name);
            _requestHandler.SendRequest("SelectTower", data, StartBattleCallback);
        }

        private void StartBattleCallback(ExecuteFunctionResult result)
        {
            EnterBattleResponse enterBattleResponse =
                JsonUtility.FromJson<EnterBattleResponse>(result.FunctionResult.ToString());
            if (enterBattleResponse.isEntered)
            {
                GoToGameplay();
            }
        }

        private void GoToGameplay()
        {
            SceneManager.LoadScene(2);
        }
    }
}