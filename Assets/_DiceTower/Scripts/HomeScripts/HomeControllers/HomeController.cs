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

        private IRequestHandler _requestHandler;
        private DataBaseManager _dataBase;

        private void Start()
        {
            _requestHandler = ServiceLocator.Instance.GetService<IRequestHandler>();
            _dataBase = ServiceLocator.Instance.GetService<DataBaseManager>();

            StartCoroutine(InitializeAsync());
        }


        private IEnumerator InitializeAsync()
        {
            yield return new WaitUntil(() => PlayFabSettings.staticPlayer.IsClientLoggedIn());
            InitializeDB();

            yield return new WaitUntil(() => _dataBase.IsReady());
            mainUI.SetLevels(_dataBase.GetTowersData(), 0);
            mainUI.SelectTower -= SelectTower;
            mainUI.SelectTower += SelectTower;
        }

        private void InitializeDB()
        {
            _requestHandler.GetTitleData(new List<string>()
            {
                "TowersData",
                "DiceDB",
                MinigameDatabase.DATABASE_ID
            }, _dataBase.OnDataLoaded);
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

            _requestHandler.SendRequest<PlayerTowerProgress>("SelectTower", data, StartBattleCallback);
        }

        private void StartBattleCallback(PlayerTowerProgress result)
        {
            TowerPersistentData.SetTowerMap(result);
            GoToGameplay();
        }

        private void GoToGameplay()
        {
            SceneManager.LoadScene(2);
        }
    }
}