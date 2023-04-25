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
        [SerializeField] private MapUI mapUI;

        private TowerMap _towerMap;
        public event Action<RoomData, int, int> OnLevelSelected;

        // private int _currentTower;
        // private int _currentFloor;
        private int _previousRoom;

        private IRequestHandler _requestHandler;

        private void Start()
        {
            _requestHandler = ServiceLocator.Instance.GetService<IRequestHandler>();
        }
        ///<summary>
        ///Initializes the map
        ///</summary>
        ///<param name="towerMapScriptable">Scriptable object with the map data</param>
        public void InitializeMap(TowerMap towerMapScriptable)
        {
            _towerMap = towerMapScriptable;
            mapUI.CreateMap(_towerMap, 0, _previousRoom);
            mapUI.OnLevelSelected -= SelectLevel;
            mapUI.OnLevelSelected += SelectLevel;
        }
        ///<summary>
        ///Gets the RoomData of a particular level
        ///</summary>
        ///<param name="layerIndex">Index of the floor</param>
        ///<param name="roomIndex">Index of the room</param>
        ///<returns>RoomData of the specified level</returns>
        public RoomData GetRoomData(int layerIndex, int roomIndex)
        {
            return (RoomData)_towerMap.floors[layerIndex].RoomData[roomIndex].Clone();
        }
        ///<summary>
        ///Goes to the next level in the map
        ///</summary>
        ///<param name="previousRoom">Index of the previous room</param>
        ///<param name="currentFloor">Index of the current floor</param>
        public void NextLevel(int previousRoom, int currentFloor)
        {
      
            _previousRoom = previousRoom;
            mapUI.CreateMap(_towerMap, currentFloor, _previousRoom);
        }
        ///<summary>
        ///Sends a request to the server to enter a level
        ///</summary>
        ///<param name="floor">Index of the floor</param>
        ///<param name="roomIndex">Index of the room</param>
        public void SelectLevel(int floor, int roomIndex)
        {
            EnterLevel(floor, roomIndex);
            //OnLevelSelected?.Invoke((RoomData)_towerMap.floors[layer].RoomData[level].Clone(), layer, level);
        }
        ///<summary>
        ///Sends a request to the server to enter a level
        ///</summary>
        ///<param name="floor">Index of the floor</param>
        ///<param name="roomIndex">Index of the room</param>
        private void EnterLevel(int floor, int roomIndex)
        {
            Dictionary<string, object> dictionary = new Dictionary<string, object>();
            dictionary.Add("roomIndex", roomIndex);
            _requestHandler = ServiceLocator.Instance.GetService<IRequestHandler>();
            _requestHandler.SendRequest<EnterRoomResponse>("EnterRoom", dictionary, OnEnterLevelResponse);
        }
        ///<summary>
        ///Callback for the response of the server when trying to enter a level
        ///</summary>
        ///<param name="result">Result of the server response</param>
        private void OnEnterLevelResponse(EnterRoomResponse result)
        {
            if (result != null)
            {
                OnLevelSelected?.Invoke(result.roomData,
                    result.floor, result.roomIndex);
            }
        }
    }
}