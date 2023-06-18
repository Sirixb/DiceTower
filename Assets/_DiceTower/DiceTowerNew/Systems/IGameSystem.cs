using PixelCrushers.DialogueSystem;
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
                              PoolManager poolManager, DialogueSystemController dialogueSystemController);
    }

    public abstract class GameSystemBase : MonoBehaviour, IGameSystemBase
    {
        private ClientMsgSender _netSender;
        private ScreenManager _screenManager;
        private GameAssetsManager _assetManager;
        private PoolManager _poolManager;
        private DialogueSystemController _dialogueSystemController;

        public ClientMsgSender NetSender => _netSender;
        public ScreenManager ScreenManager => _screenManager;
        public GameAssetsManager AssetManager => _assetManager;
        public PoolManager PoolManager => _poolManager;
        public DialogueSystemController DialogueSystemController => _dialogueSystemController;

        void IGameSystemBase.InitDependencies(ClientMsgSender clientSender,
                                              ScreenManager screenManager,
                                              GameAssetsManager assetManager,
                                              PoolManager poolManager,
                                              DialogueSystemController dialogueSystemController)
        {
            _netSender = clientSender;
            _screenManager = screenManager;
            _assetManager = assetManager;
            _poolManager = poolManager;
            _dialogueSystemController = dialogueSystemController;
        }

        public abstract void OnInit();
        public abstract void OnExit();


    }
}
