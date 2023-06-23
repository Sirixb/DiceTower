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
                              PoolManager poolManager, AudioManager audioManager, DialogueSystemController dialogueSystemController);
    }

    public abstract class GameSystemBase : MonoBehaviour, IGameSystemBase
    {
        private DialogueSystemController _dialogueSystemController;
        private GameAssetsManager _assetManager;
        private ScreenManager _screenManager;
        private ClientMsgSender _netSender;
        private AudioManager _audioManager;
        private PoolManager _poolManager;
        
        public ClientMsgSender NetSender => _netSender;
        public ScreenManager ScreenManager => _screenManager;
        public GameAssetsManager AssetManager => _assetManager;
        public PoolManager PoolManager => _poolManager;
        public DialogueSystemController DialogueSystemController => _dialogueSystemController;

        // Use this later.
        public AudioManager AudioManager => _audioManager;

        void IGameSystemBase.InitDependencies(ClientMsgSender clientSender,
                                              ScreenManager screenManager,
                                              GameAssetsManager assetManager,
                                              PoolManager poolManager,
                                              AudioManager audioManager,
                                              DialogueSystemController dialogueSystemController)
        {
            _netSender = clientSender;
            _screenManager = screenManager;
            _assetManager = assetManager;
            _poolManager = poolManager;
            _audioManager = audioManager;
            _dialogueSystemController = dialogueSystemController;
        }

        public abstract void OnInit();
        public abstract void OnExit();


    }
}
