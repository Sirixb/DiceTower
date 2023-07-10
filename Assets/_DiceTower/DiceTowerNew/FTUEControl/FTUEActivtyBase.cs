using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    public abstract class FTUEActivtyBase : MonoBehaviour // remove monobehavior later
    {
        public abstract event Action<FTUEActivtyBase> OnActivityEnd;
        public abstract void OnActivityEnter(FTUEMediator mediator, ActivityFTUEBaseData data, EventsNotifier eventsNotifier);
        public abstract void OnCancelActivity();
    }

    public abstract class FTUEActivtyBase<T> : FTUEActivtyBase where T : ActivityFTUEBaseData
    {
        public Func<Action, IEnumerator>[] _steps;
        private Coroutine _currentStep;
        private FTUEMediator _mediator;
        private EventsNotifier _eventsNotifier;
        public override event Action<FTUEActivtyBase> OnActivityEnd;

        public T Data { get; private set; }
        private int _stepIndex;
        protected FTUEMediator Mediator => _mediator;

        private Dictionary<GameEvent, List<Action<object>>> _listeners;
        private int _dialogeIndex = 0;

        protected abstract void Config(out Func<Action, IEnumerator>[] steps);
        // This function will be called to restart to defaults. (Doing so we could go to any step at any moment)
        // Called every time an step exits.
        // Doing this will require a delta data, so at any point, any system can have the proper data.
        //public virtual void DefaultState()
        //{
        //    //ex:
        //    // -Turn of a button.
        //    // -Move a text to x position.
        //}

        public override void OnActivityEnter(FTUEMediator mediator, ActivityFTUEBaseData data, EventsNotifier eventsNotifier)
        {
            _mediator = mediator;
            _eventsNotifier = eventsNotifier;

            Data = data as T;
            
            _dialogeIndex = 0;

            if (_listeners == null)
            {
                _listeners = new Dictionary<GameEvent, List<Action<object>>>(5);
            }
            
            Config(out _steps);
            GoNextStep();
        }

        protected void ListenToEvent(GameEvent evt, Action<object> callback)
        {
            if (_listeners.TryGetValue(evt, out var listenerList))
            {
                listenerList.Add(callback);
            }
            else
            {
                _listeners.Add(evt, new List<Action<object>>() { callback });
            }

            _eventsNotifier.AddListener(evt, callback);
        }

        protected void UnlistenEvent(GameEvent evt, Action<object> callback)
        {
            _eventsNotifier.RemoveListener(evt, callback);
        }

        protected void OnChangeStep(int stepIndex)
        {
            if (_currentStep != null)
            {
                StopCoroutine(_currentStep);
            }

            if (stepIndex < _steps.Length)
            {
                _currentStep = StartCoroutine(_steps[stepIndex](GoNextStep));
            }
            else
            {
                ClearListeners();

                Debug.Log($"End of activity: {gameObject.name}");

                OnActivityEnd(this);
            }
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

        private void GoNextStep()
        {
            OnChangeStep(_stepIndex);

            _stepIndex++;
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
