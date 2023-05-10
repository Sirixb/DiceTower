using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    public class GameMaster : MonoBehaviour
    {
        private GameAssetsManager _assetDatabase;
        [SerializeField] private GameplayManager _gameplayManager;
        [SerializeField] private bool _isUsingRemoteRequests;

        private List<GameSystemBase> _gameSystems;

        private ClientMsgSender _clientSender;

        private void Awake()
        {
            //// Maybe this is not necessary since this object will be load always in scene
            //DontDestroyOnLoad(this);

            _clientSender = new ClientMsgSender(_isUsingRemoteRequests ? new RemoteRequestHandler() :  new LocalRequestHandler());

            _assetDatabase = new GameAssetsManager();

            _gameSystems = new List<GameSystemBase>()
            {
                _gameplayManager,
            };

        }

        private void Start()
        {
            _gameplayManager.OnInit(_clientSender);
        }

        private void Update()
        {
            
        }
    }
}
