using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace DiceTower
{
    public class GameMaster : MonoBehaviour
    {
        [SerializeField] private GameplayManager _gameplayManager;
        [SerializeField] private GameplayDependencies _gameplayDependencies;
        [SerializeField] private LocalServer _localServer;
        [SerializeField] private MapManager _mapManager;
        [SerializeField] private HomeController _homeController;
        [SerializeField] private UserManager _userManager;
        [SerializeField] private ScreenManager _screenManager;

        private void Awake()
        {
            //_screenManager.Init();
            _localServer.InitDependencies(_gameplayDependencies.DatabaseManager);

            _homeController.InitDependencies(_gameplayDependencies.RequestHandler, _gameplayDependencies.DatabaseManager, _userManager, _screenManager);
            _mapManager.InitDependencies(_gameplayDependencies.RequestHandler);
            _gameplayManager.InitDependencies(_gameplayDependencies);
            
        }
    }
}