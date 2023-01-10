using _DiceTower.Scripts.DataClasses.DataScriptables;
using _DiceTower.Scripts.HomeScripts.HomeUI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace _DiceTower.Scripts.HomeScripts.HomeControllers
{
    public class HomeController : MonoBehaviour
    {
        [SerializeField] private TowerContainer mainRoadTowers;
        [SerializeField] private MainUI mainUI;

        private void Start()
        {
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
            GoToGameplay();
        }

        private void GoToGameplay()
        {
            SceneManager.LoadScene(1);
        }
    }
}