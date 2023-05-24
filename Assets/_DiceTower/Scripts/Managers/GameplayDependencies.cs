using DiceTowerNew;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTower
{
    public class GameplayDependencies : MonoBehaviour
    {
        [SerializeField] private BetUIControl _controller;
        [SerializeField] private DataBaseManager _databaseManager;
        [SerializeField] private AssetsManager _assetManager;
        [SerializeField] private UserManager _userManager;

        private ServerRequestHandler _requestHandlerTest;
        [SerializeField] private LocalRequestHandler_old _localRequestTest;

        public IRequestHandler RequestHandler => _localRequestTest;

        public BetUIControl BetController => _controller;
        public DataBaseManager DatabaseManager => _databaseManager;
        public AssetsManager AssetManager => _assetManager;
    }
}
