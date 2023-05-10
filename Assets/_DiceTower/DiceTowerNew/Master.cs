using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    public class Master : MonoBehaviour
    {
        [SerializeField] private GameplayManager _gameplayManager;
        [SerializeField] private bool _isUsingRemoteRequests;
        [SerializeField] private HomeController _homeControl;

        [SerializeField] private ScreenManager _screen;

        private List<GameSystemBase> _gameSystems;

        private ClientMsgSender _clientSender;

        private GameAssetsManager _assetDatabase;
        [SerializeField] private ScreenCategory _startScreen;

        private void Awake()
        {
            //// Maybe this is not necessary since this object will be load always in scene
            //DontDestroyOnLoad(this);

            _clientSender = new ClientMsgSender(_isUsingRemoteRequests ? new RemoteRequestHandler() :  new LocalRequestHandler());
            _screen.Init(_clientSender);

            // maybe remove this
            _assetDatabase = new GameAssetsManager();

            _gameSystems = new List<GameSystemBase>()
            {
                _gameplayManager,
            };
        }

        private void Start()
        {
            _screen.GoTo(_startScreen);
        }

        public void InitGameplay()
        {
        }

        private void Update()
        {
            
        }
    }
}
