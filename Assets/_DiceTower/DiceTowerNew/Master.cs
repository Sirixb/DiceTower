using PixelCrushers.DialogueSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    public class Master : MonoBehaviour
    {
        [SerializeField] private List<GameSystemBase> _gameSystems;
        [SerializeField] private bool _isUsingRemoteRequests;
        [SerializeField] private ScreenManager _screen;
        [SerializeField] private PersistentTopUIManager _topUIManager;
        [SerializeField] private DialogueSystemController _dialogueSystemController;
        [SerializeField] private FTUEManager _ftueManager;

        private GameAssetsManager _assetDatabase;
        private ClientMsgSender _clientSender;
        private AudioManager _audioManager;
        private PoolManager _poolManager;
        private VFXManager _vfxManager;
        private EventsNotifier _eventsNotifier;

        [SerializeField] private ScreenCategory _startScreen;

        private void Awake()
        {
            _assetDatabase = new GameAssetsManager();
            _poolManager = new PoolManager(_assetDatabase);
            _audioManager = new AudioManager(this, _assetDatabase, transform);
            _vfxManager = new VFXManager(_assetDatabase, _poolManager);
            _eventsNotifier = new EventsNotifier();

            _clientSender = new ClientMsgSender(_isUsingRemoteRequests ? new RemoteRequestHandler() : new LocalRequestHandler(_assetDatabase));

            InitScreens();

            Application.targetFrameRate = 60;


            //var fvx = VFXManager.GetVFX(Consts.VFX.IDs.ClickButtom);
            //Instantiate(fvx, transform.position, Quaternion.identity);

            //VFXManager.SpawnVFX(Consts.VFX.IDs.Fire_AmbientTower, transform.position,transform);
            Debug.Log("here");
        }

        private void InitScreens()
        {
            _clientSender.ReqGameLaunchData((msg) =>
            {
                for (int i = 0; i < _gameSystems.Count; i++)
                {
                    (_gameSystems[i] as IGameSystemBase).InitDependencies(_clientSender, _screen, _assetDatabase, _poolManager, _audioManager, _dialogueSystemController, _eventsNotifier);
                }

                _screen.Init();
                _topUIManager.Config(_clientSender);

                if (msg.IsFTUE)
                {
                    _ftueManager.Init(msg.FTUEData, _clientSender, _eventsNotifier);
                }
                else
                {
                    _ftueManager.gameObject.SetActive(false);
                    _screen.GoTo(_startScreen);
                }
            });
        }

        private void Start()
        {
            //_screen.GoTo(_startScreen);
        }

        private void Update()
        {
            _audioManager.Update();
        }
    }
}
