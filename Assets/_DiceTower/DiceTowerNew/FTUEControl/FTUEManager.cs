using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    // 1-we should be able to Open any screen and popup from code.
    // 2-we should be able to present anything above any screen and popup.
    // 3-we should be able to control the order and when things happen.
    // 4-The system has an array of "actions" to complete, when presing continue, move to next action.
    // 5-The "continue" event can be determined by different factors: pressing a button etc..
    // 6-Actions has to be recorded in code?

    // The FTUE manager will run above all the other managers.
    // FTUEManager?
    // FTUEHome?
    //-----------------------
    // FTUEActivity: Contains multiple actions to complete?
    //

    public class FTUEManager : MonoBehaviour
    {
        [SerializeField] private FTUEMediator _mediator;

        [SerializeField] private FTUEActivtyBase[] _activities;

        private ClientMsgSender _netSender;
        private EventsNotifier _eventsNotifier;
        private Dictionary<Type, FTUEActivtyBase> _activitiesByTypeData;
        private int _activityIndex = 0;
        private FTUEData _ftueData;

        private FTUEActivtyBase _prevActivity;

        public void Init(FTUEData ftueData, ClientMsgSender clientSender, EventsNotifier eventsNotifier)
        {
            _ftueData = ftueData;

            gameObject.SetActive(true);

            _netSender = clientSender;
            _eventsNotifier = eventsNotifier;
            //ftueData.ActivitiesData
            _activitiesByTypeData = new Dictionary<Type, FTUEActivtyBase>()
            {
                { typeof(IntroFTUEData), _activities[0] },
                { typeof(CombatFTUEData), _activities[1] },
                { typeof(PVPFTUEData), _activities[2] },
            };

            for (int i = 0; i < _activitiesByTypeData.Count; i++)
            {
                _activitiesByTypeData.ElementAt(i).Value.OnActivityEnd += OnActivityFinished;
            }
            
            _eventsNotifier.AddListener(GameEvent.OnCurrentTowerFloor, OnCurrentTowerFloor); // TODO
            _eventsNotifier.AddListener(GameEvent.OnEnterPVPRoom, OnEnterPVPRoom);
            _eventsNotifier.AddListener(GameEvent.OnEnterCombatRoom, OnEnterCombatRoom);
            _eventsNotifier.AddListener(GameEvent.OnEnterHomeScreen, null); // TODO
            _eventsNotifier.AddListener(GameEvent.OnEnterEquipmentUpgradeScreen, null); // TODO

            NextActivity();
        }

        public void OnExit()
        {

        }

        public void OnActivityFinished(FTUEActivtyBase activity)
        {
            //NextActivity();
        }

        public void NextActivity()
        {
            if(_activityIndex < _activities.Length)
            {
                RunActivity(_activityIndex);

                _activityIndex++;
            }
            else
            {
                Debug.Log("Tutorial finish");
            }
        }

        public void RunActivity(int index)
        {
            if(_prevActivity != null)
            {
                // TODO: call exit activity instead.
                _prevActivity.OnCancelActivity();
            }

            _prevActivity = _activities[index];

            _prevActivity.OnActivityEnter(_mediator, _ftueData.ActivitiesData[index], _eventsNotifier);
        }

        private void OnEnterCombatRoom(object msg)
        {
            _eventsNotifier.RemoveListener(GameEvent.OnEnterCombatRoom, OnEnterCombatRoom);
            RunActivity(1);
        }

        private void OnEnterPVPRoom(object msg)
        {
            _eventsNotifier.RemoveListener(GameEvent.OnEnterPVPRoom, OnEnterPVPRoom);

            RunActivity(2);
        }


        private void OnCurrentTowerFloor(object msg)
        {

        }
    }
}
