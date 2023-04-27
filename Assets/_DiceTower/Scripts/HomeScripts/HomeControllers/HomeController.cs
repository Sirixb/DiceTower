using System.Collections;
using System.Collections.Generic;
using DiceTower.Testing;
using PlayFab;
using PlayFab.CloudScriptModels;
using UnityEditor.PackageManager.Requests;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DiceTower
{
    public class HomeController : MonoBehaviour
    {
        [SerializeField] private MainUI mainUI;

        private IRequestHandler _requestHandler;
        private DataBaseManager _dataBase;
        private ScreenManager _screenManager;
        private UserManager _userManager;

        private NetRequest _request;

        private void Start()
        {
            //_requestHandler = ServiceLocator.Instance.GetService<IRequestHandler>();
            //_dataBase = ServiceLocator.Instance.GetService<DataBaseManager>();

            Debug.Log("Home");
            StartCoroutine(InitializeAsync());
        }

        public void InitDependencies(IRequestHandler requestHandler, DataBaseManager databaseManager, UserManager userManager, ScreenManager screenManager)
        {
            _requestHandler = requestHandler;
            _dataBase = databaseManager;
            _userManager = userManager;
            _screenManager = screenManager;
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
            //UserManager.Instance.SelectTower(towerSelected);

            _userManager.SelectTower(towerSelected);
        }

        /// <summary>
        /// Battle is a void method that sends a request to select the tower, and then starts the battle.
        /// </summary>
        public void Battle() // This Method is called from the editor
        {
            Dictionary<string, object> data = new Dictionary<string, object>();
            //int index = UserManager.Instance.GetSelectedTower();
            int index = _userManager.GetSelectedTower();
            var id = _dataBase.GetTowersData().MainRoadTowers[index].id;

            data.Add("towerName", id);

            //--_request.SelectTowerRequest<PlayerTowerProgress>("towerName", id, StartBattleCallback);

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
            _screenManager.GoTo(ScreenCategory.Gameplay);

           // SceneManager.LoadScene("Gameplay2");
        }
    }
}