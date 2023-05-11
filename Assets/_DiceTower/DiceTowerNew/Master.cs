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

        private EquipmentDataManager _equipmentDataManager;
        private GameAssetsManager _assetDatabase;
        private ClientMsgSender _clientSender;
        private PoolManager _poolManager;

        [SerializeField] private ScreenCategory _startScreen;

        private Player _player;

        private void Awake()
        {
            _clientSender = new ClientMsgSender(_isUsingRemoteRequests ? new RemoteRequestHandler() : new LocalRequestHandler());

            _assetDatabase = new GameAssetsManager();
            _poolManager = new PoolManager(_assetDatabase);

            _equipmentDataManager = new EquipmentDataManager(null/*Set json from network*/);

            _player = GetPlayer();
            InitScreens();

            // maybe remove this
        }

        private Player GetPlayer()
        {
            // Should be from network

            _clientSender.ReqPlayer((x) =>
            {
                // Player got
            });

            // this should come from playfab/azure------------
            var equipment = new PlayerEquipment();

            equipment.SetEquipment(BodyPart.Feets, _equipmentDataManager.GetEquipment(EquipmentType.PoisonusHelmet, 0));
            equipment.SetEquipment(BodyPart.Hands, _equipmentDataManager.GetEquipment(EquipmentType.Default, 0));
            equipment.SetEquipment(BodyPart.Head, _equipmentDataManager.GetEquipment(EquipmentType.Default, 0));
            equipment.SetEquipment(BodyPart.Hips, _equipmentDataManager.GetEquipment(EquipmentType.Default, 0));
            equipment.SetEquipment(BodyPart.Legs, _equipmentDataManager.GetEquipment(EquipmentType.Default, 0));
            equipment.SetEquipment(BodyPart.Shoulders, _equipmentDataManager.GetEquipment(EquipmentType.Default, 0));

            return new Player()
            {

                Data = new PlayerData()
                {
                    Coins = Consts.StartingPlayerCoins,
                    Life = Consts.StartingPlayerLife,
                    Equipment = equipment,
                    Hero = new HeroData() { Hero = HeroType.Warrior },
                    Intuition = 0
                },
                RunData = null
            };

            //-----------
        }

        private void InitScreens()
        {
            for (int i = 0; i < _gameSystems.Count; i++)
            {
                (_gameSystems[i] as IGameSystemBase).InitDependencies(_clientSender, _screen, _player, _assetDatabase, _poolManager);
            }

            _screen.Init(OnBeforeScreenChanged);
        }

        private void Start()
        {
            _screen.GoTo(_startScreen);
        }

        private void OnBeforeScreenChanged(ScreenCategory screen)
        {
            if (screen == ScreenCategory.Gameplay)
            {
                PrepareDataForRun();
            }
        }

        private void PrepareDataForRun()
        {
            _player.RunData = new PlayerRunData()
            {
                Equipment = _player.Data.Equipment,
                Life = _player.Data.Life,
            };

            // remove this--------------
            _player.RunData.Life = Consts.MaxPlayerLife;
        }

        private void Update()
        {

        }
    }
}
