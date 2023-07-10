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
                              PoolManager poolManager, AudioManager audioManager, DialogueSystemController dialogueSystemController, EventsNotifier eventsNotifier);
    }

    public abstract class GameSystemBase : MonoBehaviour, IGameSystemBase
    {
        private DialogueSystemController _dialogueSystemController;
        private GameAssetsManager _assetManager;
        private ScreenManager _screenManager;
        private ClientMsgSender _netSender;
        private AudioManager _audioManager;
        private PoolManager _poolManager;
        private EventsNotifier _eventsNotifier;

        public ClientMsgSender NetSender => _netSender;
        public ScreenManager ScreenManager => _screenManager;
        public GameAssetsManager AssetManager => _assetManager;
        public PoolManager PoolManager => _poolManager;
        public DialogueSystemController DialogueSystemController => _dialogueSystemController;
        public EventsNotifier EventsNotifier => _eventsNotifier;

        // Use this later.
        //--public AudioManager AudioManager => _audioManager;

        void IGameSystemBase.InitDependencies(ClientMsgSender clientSender,
                                              ScreenManager screenManager,
                                              GameAssetsManager assetManager,
                                              PoolManager poolManager,
                                              AudioManager audioManager,
                                              DialogueSystemController dialogueSystemController,
                                              EventsNotifier eventsNotifier)
        {
            _netSender = clientSender;
            _screenManager = screenManager;
            _assetManager = assetManager;
            _poolManager = poolManager;
            _audioManager = audioManager;
            _dialogueSystemController = dialogueSystemController;
            _eventsNotifier = eventsNotifier;
        }

        public abstract void OnInit();
        public abstract void OnExit();


    }
}
