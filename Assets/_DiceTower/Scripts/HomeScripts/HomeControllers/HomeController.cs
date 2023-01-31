using System.Collections;
using System.Collections.Generic;
using _DiceTower.Scripts.DataClasses;
using _DiceTower.Scripts.DataClasses.DataScriptables;
using _DiceTower.Scripts.HomeScripts.HomeUI;
using _DiceTower.Scripts.Networking;
using _DiceTower.Scripts.Testing;
using PlayFab;
using PlayFab.CloudScriptModels;
using Timba.Patterns;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace _DiceTower.Scripts.HomeScripts.HomeControllers
{
    public class HomeController : MonoBehaviour
    {
        [SerializeField] private MainUI mainUI;

        private RequestHandler _requestHandler;
        private DataBaseManager _dataBase;

        private void Start()
        {
            _requestHandler = ServiceLocator.Instance.GetService<RequestHandler>();
            _dataBase = ServiceLocator.Instance.GetService<DataBaseManager>();
            Initialize();
        }

        private void Initialize()
        {
            StartCoroutine(InitializeAsync());
        }

        private IEnumerator InitializeAsync()
        {
            yield return new WaitUntil(() => PlayFabSettings.staticPlayer.IsClientLoggedIn());
            yield return new WaitUntil(() => _dataBase.IsReady());
            mainUI.SetLevels(_dataBase.GetTowersData(), 0);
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
            data.Add("towerName", _dataBase.GetTowersData().MainRoadTowers[index].id);
            
            if (TestingDiceTower.Instance.isServerLess)
            {
                TowerPersistentData.SetTowerMap(_dataBase.GetMainRoadTower(_dataBase.GetTowersData().MainRoadTowers[index].id));
                GoToGameplay();
                return;
            }
            
            _requestHandler.SendRequest("SelectTower", data, StartBattleCallback);
        }

        private void StartBattleCallback(ExecuteFunctionResult result)
        {
            var tower = Newtonsoft.Json.JsonConvert.DeserializeObject<TowerMap>(result.FunctionResult.ToString());
            TowerPersistentData.SetTowerMap(tower);
            GoToGameplay();
        }

        private void GoToGameplay()
        {
            SceneManager.LoadScene(2);
        }
    }
}