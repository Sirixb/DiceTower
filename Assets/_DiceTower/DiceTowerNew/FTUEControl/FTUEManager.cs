using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
        private int _stepIndex;

        private FTUEData _ftueData;

        private FTUEActivtyBase _currentActivity;

        private DateTime _startActivityTime;

        public void Init(FTUEData ftueData, ClientMsgSender clientSender, EventsNotifier eventsNotifier)
        {
            _ftueData = ftueData;

            gameObject.SetActive(true);

            _netSender = clientSender;
            _eventsNotifier = eventsNotifier;

            _activitiesByTypeData = new Dictionary<Type, FTUEActivtyBase>()
            {
                { typeof(IntroFTUEData), _activities[0] },
                { typeof(CombatFTUEData), _activities[1] },
                { typeof(TreasureFTUEData), _activities[2] },
                { typeof(PVPFTUEData), _activities[3] },
                { typeof(BossFTUEData), _activities[4] },
                { typeof(RandomEncounterFTUEData), _activities[5] },
                { typeof(UpgradeFTUEData), _activities[6] },
            };

            for (int i = 0; i < _activitiesByTypeData.Count; i++)
            {
                var activity = _activitiesByTypeData.ElementAt(i).Value;

                activity.gameObject.SetActive(false);
                activity.OnActivityEnd += OnActivityFinished;
            }

            _eventsNotifier.AddListener(GameEvent.OnEnterCombatRoom, OnEnterCombatRoom);
            _eventsNotifier.AddListener(GameEvent.OnEnterTreasureRoom, OnEnterTreasureRoom);
            _eventsNotifier.AddListener(GameEvent.OnLevelSelected, OnCurrentTowerFloor); // TODO
            _eventsNotifier.AddListener(GameEvent.OnEnterPVPRoom, OnEnterPVPRoom);
            _eventsNotifier.AddListener(GameEvent.OnEnterBossRoom, OnEnterBossRoom);
            _eventsNotifier.AddListener(GameEvent.OnTowerEnd, OnTowerEnd);

            RunActivity(0);

            _mediator.Init();
        }

        public void OnActivityFinished(FTUEActivtyBase activity)
        {
            if (_activityIndex + 1 == _activities.Length)
            {
                OnSendAnalytics("ftue_completed_step");

                gameObject.SetActive(false);
                Destroy(gameObject);
            }
        }

        public async Task RunActivity(int index)
        {
            _activityIndex = index;

            if (_currentActivity != null)
            {
                _currentActivity.gameObject.SetActive(false);

                // TODO: call exit activity instead.
                _currentActivity.OnCancelActivity();
            }

            if (_activities.Length > index)
            {

                _currentActivity = _activities[index];

                _currentActivity.gameObject.SetActive(true);

                await _currentActivity.OnActivityEnter(_mediator, _ftueData.ActivitiesData[index], _eventsNotifier, OnStartRecordStep, OnSendAnalytics);
            }
        }

        int combatCounter = 0;
        private async Task OnEnterCombatRoom(object msg)
        {
            combatCounter++;
            if (combatCounter > 3)
                _eventsNotifier.RemoveListener(GameEvent.OnEnterCombatRoom, OnEnterCombatRoom);
            await RunActivity(1);
        }

        private async Task OnEnterTreasureRoom(object msg)
        {
            _eventsNotifier.RemoveListener(GameEvent.OnEnterTreasureRoom, OnEnterTreasureRoom);
            await RunActivity(2);
        }

        private async Task OnEnterPVPRoom(object msg)
        {
            _eventsNotifier.RemoveListener(GameEvent.OnEnterPVPRoom, OnEnterPVPRoom);

            await RunActivity(3);
        }

        private async Task OnEnterBossRoom(object msg)
        {
            _eventsNotifier.RemoveListener(GameEvent.OnEnterPVPRoom, OnEnterBossRoom);

            await RunActivity(4);
        }

        private async Task OnTowerEnd(object msg)
        {
            _eventsNotifier.RemoveListener(GameEvent.OnTowerEnd, OnTowerEnd);

            await RunActivity(6);
        }

        private async Task OnCurrentTowerFloor(object msg)
        {
            if (PlayerPrefs.GetInt("CombatCounter") == 2)
            {
                _eventsNotifier.RemoveListener(GameEvent.OnLevelSelected, OnCurrentTowerFloor);

                await RunActivity(5);
            }
        }

        private void OnStartRecordStep()
        {
            _startActivityTime = DateTime.Now;
        }

        private void OnSendAnalytics(string stepName)
        {
            try
            {
                _stepIndex++;

                var isFinalStep = (_activities.Length + 1 == _activities.Length);
                var stepDuration = (float)(DateTime.Now - _startActivityTime).TotalSeconds;

                PlayfabAnalytics._instance.SendPlayerEventUnified(Consts.IDs.Analytics.FTUEStep, new Dictionary<string, object>()
                {
                   { "step_number", _stepIndex },
                   { "step_name", stepName },
                   { "is_final_step", isFinalStep },
                   { "step_duration", stepDuration }
                });
            }
            catch (Exception e)
            {
                Debug.LogError(e.ToString());

                throw new Exception(e.ToString());
            }

        }

        public void OnExit()
        {

        }
    }
}
