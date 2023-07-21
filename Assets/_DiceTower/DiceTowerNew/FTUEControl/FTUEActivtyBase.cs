using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;

namespace DiceTowerNew
{
    public abstract class FTUEActivtyBase : MonoBehaviour // remove monobehavior later
    {
        public abstract event Action<FTUEActivtyBase> OnActivityEnd;
        public abstract Task OnActivityEnter(FTUEMediator mediator, ActivityFTUEBaseData data, EventsNotifier eventsNotifier, Action onStartRecordStep, Action<string> onSendAnalytics);
        public abstract void OnCancelActivity();
    }

    public abstract class FTUEActivtyBase<T> : FTUEActivtyBase where T : ActivityFTUEBaseData
    {
        public Action OnRoomEnded;
        public Func<Task>[] _steps;
        private FTUEMediator _mediator;
        private EventsNotifier _eventsNotifier;
        public override event Action<FTUEActivtyBase> OnActivityEnd;
        public T Data { get; private set; }
        private int _stepIndex;
        protected FTUEMediator Mediator => _mediator;

        private Dictionary<GameEvent, List<Func<object, Task>>> _listeners;
        private int _dialogeIndex = 0;

        protected abstract void Config(out Func<Task>[] steps);
        // This function will be called to restart to defaults. (Doing so we could go to any step at any moment)
        // Called every time an step exits.
        // Doing this will require a delta data, so at any point, any system can have the proper data.
        //public virtual void DefaultState()
        //{
        //    //ex:
        //    // -Turn of a button.
        //    // -Move a text to x position.
        //}

        private Action _onStartRecordStep;
        private Action<string> _onSendAnalytics;

        public override async Task OnActivityEnter(FTUEMediator mediator, ActivityFTUEBaseData data, EventsNotifier eventsNotifier,
                                                   Action onStartRecordStep, Action<string> onSendAnalytics)
        {
            _mediator = mediator;
            _eventsNotifier = eventsNotifier;

            Data = data as T;

            _dialogeIndex = 0;
            _stepIndex = 0;

            _onStartRecordStep = onStartRecordStep;
            _onSendAnalytics = onSendAnalytics;

            if (_listeners == null)
            {
                _listeners = new Dictionary<GameEvent, List<Func<object, Task>>>(5);
            }

            Config(out _steps);
            await OnNextStep();
        }

        protected void RoomEndedRegister(Action callback)
        {
            OnRoomEnded += callback;
        }

        protected void ListenToEvent(GameEvent evt, Func<object, Task> callback, Action AlternativeCallback = null)
        {
            if (AlternativeCallback == null)
            {
                OnRoomEnded += AlternativeCallback;
            }
            if (_listeners.TryGetValue(evt, out var listenerList))
            {
                listenerList.Add(callback);
            }
            else
            {
                _listeners.Add(evt, new List<Func<object, Task>>() { callback });
            }

            _eventsNotifier.AddListener(evt, callback);
        }

        protected void UnlistenEvent(GameEvent evt, Func<object, Task> callback)
        {
            _eventsNotifier.RemoveListener(evt, callback);
        }

        protected async Task MoveToSpecificStep(int index, int dialogueIndex)
        {
            _stepIndex = index;
            _dialogeIndex = dialogueIndex;
            if (_stepIndex < _steps.Length)
            {
                try
                {
                    await _steps[index]();
                }
                catch (Exception e)
                {
                    Debug.LogError(e.ToString());
                }
            }
            else
            {
                ClearListeners();

                Debug.Log($"End of activity: {gameObject.name}");

                OnActivityEnd(this);
            }
        }

        protected async Task OnNextStep()
        {
            if (_stepIndex < _steps.Length)
            {
                try
                {
                    await _steps[_stepIndex++]();
                }
                catch (Exception e)
                {
                    Debug.LogError(e.ToString());
                }
            }
            else
            {
                ClearListeners();

                Debug.Log($"End of activity: {gameObject.name}");

                OnActivityEnd(this);
            }
        }

        protected void OnStartRecordStep()
        {
            _onStartRecordStep?.Invoke();
        }

        protected void OnPlayfabSendStep(string name)
        {
            _onSendAnalytics?.Invoke(name);
        }

        private void ClearListeners()
        {
            Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();

            foreach (var item in _listeners)
            {
                for (int i = 0; i < item.Value.Count; i++)
                {
                    _eventsNotifier.RemoveListener(item.Key, item.Value[i]);
                }
            }

            _listeners.Clear();
        }

        public override void OnCancelActivity()
        {
            ClearListeners();
        }

        protected void OnShowNextDialoge(MentorState mentorState, DialoguePosition framePosition, Vector2 frameOffset = default)
        {
            Mediator.DialogueControl.SetDialogueText(Data.Dialogue.Texts[_dialogeIndex++], mentorState, framePosition, frameOffset);
        }

        protected void OnShowTooltip(int texIndex, PositionConfig position, Vector2 targetPosition)
        {
            Mediator.DialogueControl.ShowToolTip(Data.Dialogue.Texts[texIndex], position, targetPosition);
        }

        protected void OnShowDialoge(int index, MentorState mentorState, DialoguePosition framePosition, Vector2 frameOffset = default)
        {
            _dialogeIndex = index;
            Mediator.DialogueControl.SetDialogueText(Data.Dialogue.Texts[_dialogeIndex++], mentorState, framePosition, frameOffset);
        }
    }
}
