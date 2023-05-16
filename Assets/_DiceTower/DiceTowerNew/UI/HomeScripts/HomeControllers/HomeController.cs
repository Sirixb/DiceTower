using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DiceTowerNew
{
    public class HomeController : GameSystemBase
    {
        [SerializeField] private MainUI mainUI;

        private void Start()
        {
            Debug.Log("Home");
            StartCoroutine(InitializeAsync());
        }

        public override void OnInit()
        {
        }

        /// <summary>
        /// InitializeAsync is a IEnumerator method that initializes the data for the home scene.
        /// </summary>
        /// <returns>A wait until the client is logged in and the database is ready.</returns>
        private IEnumerator InitializeAsync()
        {
            //yield return new WaitUntil(() => PlayFabSettings.staticPlayer.IsClientLoggedIn());
            //InitializeDB();

            //yield return new WaitUntil(() => _dataBase.IsReady());
            mainUI.SetLevels(new TowerFloorInfo[] { }, 0);
            //mainUI.SelectTower -= SelectTower;
            //mainUI.SelectTower += SelectTower;

            yield return null;
        }
  
        /// <summary>
        /// SelectTower is a void method that assigns the selected tower to the UserManager.
        /// </summary>
        /// <param name="towerSelected">The tower selected.</param>
        private void SelectTower(int towerSelected)
        {
            //TODO VALIDATE IF THAT TOWER IS UNLOCKED
            //UserManager.Instance.SelectTower(towerSelected);

            //_userManager.SelectTower(towerSelected);
        }

        /// <summary>
        /// Battle is a void method that sends a request to select the tower, and then starts the battle.
        /// </summary>
        public void _Battle() // This Method is called from the editor
        {
            ScreenManager.GoTo(ScreenCategory.Gameplay);
        }

        public void _GoToUpgrade()// This Method is called from the editor
        {
            ScreenManager.GoTo(ScreenCategory.Upgrade);
        }

        public override void OnExit()
        {

        }
    }
}