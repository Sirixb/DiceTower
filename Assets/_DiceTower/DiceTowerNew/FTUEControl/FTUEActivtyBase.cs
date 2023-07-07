using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    public abstract class FTUEActivtyBase : MonoBehaviour
    {
        public abstract void OnActivityEnter(FTUEMediator mediator, ActivityFTUEBaseData data);
        public abstract void OnFTUEActivityExit();
    }

    public abstract class FTUEActivtyBase<T> : FTUEActivtyBase where T : ActivityFTUEBaseData
    {
        public event Action<FTUEActivtyBase> OnActivityEnd;
        public Func<Action, IEnumerator>[] _steps;
        private Coroutine _currentStep;
        private FTUEMediator _mediator;

        public T Data { get; private set; }
        public int StepIndex { get; protected set; }
        protected FTUEMediator Mediator => _mediator;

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

        public override void OnActivityEnter(FTUEMediator mediator, ActivityFTUEBaseData data)
        {
            _mediator = mediator;
            
            Data = data as T;

            Config(out _steps);
            OnChangeStep(0);
        }

        protected void OnChangeStep(int stepIndex)
        {
            if (_currentStep != null)
            {
                StopCoroutine(_currentStep);
            }

            if (stepIndex < _steps.Length)
            {
                _currentStep = StartCoroutine(_steps[stepIndex](OnStepFinished));
            }
            else
            {
                OnActivityEnd(this);
            }
        }

        protected void OnStepFinished()
        {
            var triggerToGoNextStep = false;

            if (triggerToGoNextStep)
            {
                StepIndex++;

                OnChangeStep(StepIndex);
            }
        }
    }
}
