using System;
using System.Collections.Generic;
using _DiceTower.Scripts.DataClasses;
using _DiceTower.Scripts.DataClasses.DataScriptables;
using _DiceTower.Scripts.GameplayScripts.GameplayUIScripts;
using _DiceTower.Scripts.Networking;
using _DiceTower.Scripts.Testing;
using Newtonsoft.Json;
using PlayFab.CloudScriptModels;
using Timba.Patterns;
using UnityEngine;

namespace _DiceTower.Scripts.GameplayScripts
{
    public class MapManager : MonoBehaviour
    {
        [SerializeField] private MapCreator _mapCreator;

        [SerializeField] private MapUI mapUI;

        private TowerMap _towerMap;
        public event Action<RoomData, int, int> OnLevelSelected;

        private int _currentTower;
        private int _currentFloor;
        private int _previousRoom;

        private RequestHandler _requestHandler;

        private void Start()
        {
            _requestHandler = ServiceLocator.Instance.GetService<RequestHandler>();
        }

        public void InitializeMap(TowerMap towerMapScriptable)
        {
            _towerMap = towerMapScriptable;
            mapUI.CreateMap(_towerMap, _currentFloor, _previousRoom);
            mapUI.OnLevelSelected += SelectLevel;
        }

        public RoomData GetRoomData(int layerIndex, int roomIndex)
        {
            return (RoomData)_towerMap.floors[layerIndex].RoomData[roomIndex].Clone();
        }

        public void NextLevel(int previousRoom)
        {
            _currentFloor++;
            _previousRoom = previousRoom;
            mapUI.CreateMap(_towerMap, _currentFloor, _previousRoom);
        }

        private void SelectLevel(int floor, int roomIndex)
        {
            EnterLevel(floor, roomIndex);
            //OnLevelSelected?.Invoke((RoomData)_towerMap.floors[layer].RoomData[level].Clone(), layer, level);
        }

        private void EnterLevel(int floor, int roomIndex)
        {
            if (TestingDiceTower.Instance.isServerLess)
            {
                OnLevelSelected?.Invoke((RoomData)_towerMap.floors[floor].RoomData[roomIndex].Clone(),
                    floor, roomIndex);
                return;
            }

            Dictionary<string, object> dictionary = new Dictionary<string, object>();
            dictionary.Add("roomIndex", roomIndex);
            _requestHandler.SendRequest("EnterRoom", dictionary, OnEnterLevelResponse);
        }

        private void OnEnterLevelResponse(ExecuteFunctionResult result)
        {
            EnterRoomResponse response =
                JsonConvert.DeserializeObject<EnterRoomResponse>(result.FunctionResult.ToString());

            if (response != null)
            {
                OnLevelSelected?.Invoke((RoomData)_towerMap.floors[response.floor].RoomData[response.roomIndex].Clone(),
                    response.floor, response.roomIndex);
            }
        }
    }
}