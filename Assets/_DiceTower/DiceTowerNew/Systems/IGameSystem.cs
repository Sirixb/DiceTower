using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    public interface IGameSystemBase
    {
        void InitDependencies(ClientMsgSender clientSender, ScreenManager screenManager, GameAssetsManager assetManager,
                              PoolManager poolManager);
    }

    public abstract class GameSystemBase : MonoBehaviour, IGameSystemBase
    {
        private ClientMsgSender _clientSender;
        private ScreenManager _screenManager;
        private GameAssetsManager _assetManager;
        private PoolManager _poolManager;

        public ClientMsgSender ClientSender => _clientSender;
        public ScreenManager ScreenManager => _screenManager;
        public GameAssetsManager AssetManager => _assetManager;
        public PoolManager PoolManager => _poolManager;

        void IGameSystemBase.InitDependencies(ClientMsgSender clientSender,
                                              ScreenManager screenManager,
                                              GameAssetsManager assetManager,
                                              PoolManager poolManager)
        {
            _clientSender = clientSender;
            _screenManager = screenManager;
            _assetManager = assetManager;
            _poolManager = poolManager;
        }

        public abstract void OnInit();
        public abstract void OnExit();


    }
}
