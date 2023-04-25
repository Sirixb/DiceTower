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

        /// <summary>
        /// InitializeAsync is a IEnumerator method that initializes the data for the home scene.
        /// </summary>
        /// <returns>A wait until the client is logged in and the database is ready.</returns>
        private IEnumerator InitializeAsync()
        {
            yield return new WaitUntil(() => PlayFabSettings.staticPlayer.IsClientLoggedIn());
            InitializeDB();

            yield return new WaitUntil(() => _dataBase.IsReady());
            mainUI.SetLevels(_dataBase.GetTowersData(), 0);
            mainUI.SelectTower -= SelectTower;
            mainUI.SelectTower += SelectTower;
        }
        /// <summary>
        /// InitializeDB is a void method that initializes the database.
        /// </summary>
        private void InitializeDB()
        {
            _requestHandler.GetTitleData(new List<string>()
            {
                "TowersData",
                "DiceDB",
                MinigameDatabase.DATABASE_ID
            }, _dataBase.OnDataLoaded);
        }
        /// <summary>
        /// SelectTower is a void method that assigns the selected tower to the UserManager.
        /// </summary>
        /// <param name="towerSelected">The tower selected.</param>
        private void SelectTower(int towerSelected)
        {
            //TODO VALIDATE IF THAT TOWER IS UNLOCKED
            UserManager.Instance.SelectTower(towerSelected);
        }

        /// <summary>
        /// Battle is a void method that sends a request to select the tower, and then starts the battle.
        /// </summary>
        public void Battle()
        {
            Dictionary<string, object> data = new Dictionary<string, object>();
            int index = UserManager.Instance.GetSelectedTower();
            data.Add("towerName", _dataBase.GetTowersData().MainRoadTowers[index].id);

            _requestHandler.SendRequest<PlayerTowerProgress>("SelectTower", data, StartBattleCallback);
        }
        /// <summary>
        /// StartBattleCallback is a void method that sets the tower map, and then goes to the game play scene.
        /// </summary>
        /// <param name="result">The result of the request.</param>
        private void StartBattleCallback(PlayerTowerProgress result)
        {
            TowerPersistentData.SetTowerMap(result);
            GoToGameplay();
        }
        /// <summary>
        /// GoToGameplay is a void method that loads the game play scene.
        /// TODO CHANGE THIS 
        /// </summary>
        private void GoToGameplay()
        {
            SceneManager.LoadScene("Gameplay2");
        }
    }
}