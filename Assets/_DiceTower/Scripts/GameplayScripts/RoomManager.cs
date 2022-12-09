using System;
using System.Collections;
using System.Collections.Generic;
using Timba.Patterns;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;
using Random = System.Random;

public class RoomManager : MonoBehaviour, IService
{
    [SerializeField] private List<DiceRoomController> rooms;
    private DiceRoomController _currentRoom;
    [SerializeField] private MapManager mapManager;
    [SerializeField] private GameplayUIHandler uiHandler;
    [SerializeField] private BetController betController;
    [SerializeField] private CombatUI combatUI;
    [SerializeField] private DiceRoller diceRoller;
    [SerializeField] private CharacterData characterData;

    void Start()
    {
        //Invoke(nameof(InitializeRoom), 1);
        betController = ServiceLocator.Instance.GetService<BetController>();
        mapManager.InitializeMap();
        mapManager.OnLevelSelected += InitializeRoom;
        SetBindings();
    }

    private void SetBindings()
    {
        betController.BindOnAcceptAction(OnBetAccepted);
        combatUI.OnRollDiceButton += RollDices;
    }

    private void OnDestroy()
    {
        betController.UnBindOnAcceptAction(OnBetAccepted);
    }

    public void InitializeRoom(RoomData roomData)
    {
        //RoomData roomData = mapManager.GetRoomData(0, 0);
        if (roomData == null) return;
        _currentRoom = rooms[(int)roomData.RoomType];
        _currentRoom.OnShowBet += ShowBet;
        _currentRoom.OnVictory += OnRoomBeated;
        _currentRoom.OnDefeated += OnDefeated;
        uiHandler.ShowView("Combat");
        _currentRoom.SetRoom(mapManager.GetRoomData(0, 0), characterData);
    }

    private void ShowBet()
    {
        uiHandler.ShowView("Bet");
    }

    public void OnBetAccepted(bool isAccepted)
    {
        uiHandler.ShowView("Combat");
        _currentRoom.AcceptBet(isAccepted);
    }

    public bool IsReady()
    {
        return true;
    }

    private void RollDices()
    {
        //TODO REMOVE THIS, THIS IS JUST FOR LOCAL TESTING PURPOSES
        List<int> dicesValues = new List<int>();
        for (int i = 0; i < _currentRoom.GetEnemiesAmount(); i++)
        {
            int value = 5;
            //value = UnityEngine.Random.Range(1, 7);
            dicesValues.Add(value);
        }

        diceRoller.SetDices(dicesValues);
        diceRoller.Roll();
        //TODO CHECK IF WE HAVE TO ROLL INDIVIDUAL OR ALL DICES AND THIS IS SERVER SIDE
        Invoke(nameof(Calculate), 3);
    }

    private void Calculate()
    {
        _currentRoom.Calculate(new List<int>() { 5, 5, 5, 5, 5, 5 });
    }

    private void OnRoomBeated()
    {
        uiHandler.ShowView("Rewards");
    }

    private void OnDefeated()
    {
        uiHandler.ShowView("LastChance");
    }
}