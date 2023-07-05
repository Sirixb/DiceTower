using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DiceTowerNew
{
    public class FTUEGameplayManager : MonoBehaviour
    {
        public void OnInit()
        {

        }

        public void OnExit()
        {

        }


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

        // Mockup ---------------------

        public class ActivityBaseData
        {
        }

        public interface IActivtyBaseFTUE
        {

        }

        public abstract class ActivtyBaseFTUE<T> : MonoBehaviour, IActivtyBaseFTUE where T : ActivityBaseData
        {
            public event Action<IActivtyBaseFTUE> OnActivityEnd;
            public Func<Action, IEnumerator>[] _steps;
            private Coroutine _currentStep;

            public T Data { get; private set; }
            public int StepIndex { get; protected set; }

            protected abstract void Config(out Func<Action, IEnumerator>[] steps);
            // This function will be called to restart to defaults. (Doing so we could go to any step at any moment)
            // Called every time an step exits.
            // Doing this will require a delta data, so at any point, any system can have the proper data.
            public virtual void DefaultState()
            {
                //ex:
                // -Turn of a button.
                // -Move a text to x position.
            }

            public virtual void OnActivityEnter()
            {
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


            public virtual void OnActivityExit()
            {

            }
        }

        public class TestBeginingsActivityDataFTUE : ActivityBaseData
        {
            public DialogeLine[] DialogeLines { get; set; }
        }

        // The activity has the power to put the entire game in an state, it doesn't take into account the previous state.
        public class TestBeginingsActivityFTUE : ActivtyBaseFTUE<TestBeginingsActivityDataFTUE>
        {
            [SerializeField] private CartelUI _cartelUI;

            private Button _button;
            private EventSystem _eventSystem;
            protected override void Config(out Func<Action, IEnumerator>[] steps)
            {
                steps = new Func<Action, IEnumerator>[]
                {
                   ShowFirstTexStep,
                   MoveHandToButtonXStep
                };
            }

            private IEnumerator ShowFirstTexStep(Action onExitStep)
            {
                // disable input.
                _eventSystem.enabled = false;

                _cartelUI.SetDialogeLine(Data.DialogeLines[0]);

                // Random button will trigger exit of this step.
                _button.onClick.AddListener(TriggerExit);

                void TriggerExit()
                {
                    _eventSystem.enabled = true;

                    onExitStep();
                    _button.onClick.RemoveListener(TriggerExit);
                }

                onExitStep?.Invoke();

                var whileRunning = true;

                while (whileRunning)
                {
                    yield return null;

                    // enable input next frame.
                    _eventSystem.enabled = true;
                }

                yield return null;
            }

            private IEnumerator MoveHandToButtonXStep(Action onExitStep)
            {
                yield return 0;
            }

           
            public override void OnActivityExit()
            {

            }
        }

        // ------- Server side data?
        public class StateBaseFTUE
        {
        }

        // This will jump to the combat room.
        public class CombatRoomStateFTUE : StateBaseFTUE
        {
            public bool IsStartNewCombat { get; set; } = false;
            public EnemyRaceType[] Enemies { get; set; }

        }

        // This will jump to the treasure room.
        public class TreasureRoomStateFTUE : StateBaseFTUE
        {
            public PrizeData MyProperty { get; set; }
        }

        // ------- UI stuff
        public class CartelUI : MonoBehaviour
        {
            public void SetDialogeLine(DialogeLine line)
            {

            }
        }

        public class DialogeLine
        {
            public string Text { get; set; }
            public string TalkerAnimation { get; set; }
        }

    }
}
