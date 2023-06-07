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

		private GameAssetsManager _assetDatabase;
		private ClientMsgSender _clientSender;
		private PoolManager _poolManager;

		[SerializeField] private ScreenCategory _startScreen;

		private void Awake()
		{
            _assetDatabase = new GameAssetsManager();
            _poolManager = new PoolManager(_assetDatabase);

            _clientSender = new ClientMsgSender(_isUsingRemoteRequests ? new RemoteRequestHandler() : new LocalRequestHandler(_assetDatabase));


			InitScreens();

			Application.targetFrameRate = 60;
		}


		--------
		// TODO: when a UIview enters the system in charge needs to be Initialized by doozy using the OnInit Method
		private void Init-Screens()
		{
			for (int i = 0; i < _gameSystems.Count; i++)
			{
				(_gameSystems[i] as IGameSystemBase).InitDependencies(_clientSender, _screen, _assetDatabase, _poolManager);
			}

			//_screen.Init();
			_topUIManager.Config(_clientSender);
		}

		private void Start()
		{
			_screen.GoTo(_startScreen);
		}

		private void Update()
		{

		}
	}
}
