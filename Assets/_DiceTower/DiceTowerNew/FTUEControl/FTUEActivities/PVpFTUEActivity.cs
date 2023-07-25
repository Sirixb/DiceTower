using Doozy.Runtime.UIManager.Components;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace DiceTowerNew
{
    public class PVpFTUEActivity : FTUEActivtyBase<PVPFTUEData>
    {
        [SerializeField] private RectTransform _stealFrameRect;

        private GameObject _increaseDifficultyPopup;
        private GameObject _equipNewEquipmentPopup;
        protected override void Config(out Func<Task>[] steps)
        {
            steps = new Func<Task>[]
            {
                Intro,
                ShowClickStealButton,
                ShowStealCaught,
                OnPVPWin
            };

            _increaseDifficultyPopup = GameObject.Find("PopUp_IncreaseDifficulty");

            //ListenToEvent(GameEvent.OnPvpCombatWins, Acti);

            //async Task Acti(object a)
            //{
            //    Mediator.ScreenBlockerEnable(true);
            //    OnShowNextDialoge(MentorState.Cocky, DialoguePosition.Bottom);

            //    Mediator.DialogueControl.DialogueButton.onClick.AddListener(() =>
            //    {
            //        Mediator.DialogueControl.Hide();
            //        Mediator.ScreenBlockerEnable(false);

            //        OnPlayfabSendStep(Consts.IDs.FTUE.PvpSteps.OnExit);

            //        UnlistenEvent(GameEvent.OnPvpCombatWins, Acti);
            //    });
            //}
        }


        private async Task Intro()
        {
            OnStartRecordStep();
            Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();
            OnPlayfabSendStep(Consts.IDs.FTUE.PvpSteps.Intro);
            Mediator.ScreenBlockerEnable(true);

            await Task.Delay(1300);
            Debug.Log("Enter PVP tutorial");
            //Time.timeScale = 0;
            OnShowNextDialoge(MentorState.Cocky, DialoguePosition.Center);

            var cont = false;

            Mediator.DialogueControl.DialogueButton.onClick.AddListener(async () =>
            {
                Mediator.ScreenBlockerEnable(false);
                Mediator.DialogueControl.Hide();

                cont = true;

                await OnNextStep();
            });

            while (!cont)
            {
                await Task.Yield();
            }

        }

        private async Task ShowClickStealButton()
        {
            OnStartRecordStep();

            Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();
            var fightButton = GameObject.Find("Button_Medium_Grn_Fight").GetComponent<UIButton>();
            fightButton.interactable = false;

            var stealButton = GameObject.Find("Button_Medium_Ppl_Steal").GetComponent<UIButton>();
            stealButton.interactable = false;

            await Task.Delay(650);
            stealButton.interactable = true;

            Mediator.ShowHandCursor(new Vector2(-79, -744));
            var cont = false;

            ListenToEvent(GameEvent.OnPVpPlayerIntentions, Act);

            async Task Act(object msg)
            {
                OnPlayfabSendStep(Consts.IDs.FTUE.PvpSteps.Steal);

                Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();

                var intentions = (PVPPlayerDecision)msg;

                Mediator.HideHandCursor();
                UnlistenEvent(GameEvent.OnPVpPlayerIntentions, Act);

                if (intentions == PVPPlayerDecision.Steal)
                {
                    Mediator.ScreenBlockerEnable(true);

                    OnStartRecordStep();

                    await Task.Delay(700);

                    _stealFrameRect.gameObject.SetActive(true);
                    Mediator.DialogueControl.ShowMentor(MentorState.Neutral, DialoguePosition.Center);

                    while (true)
                    {
                        if (Input.GetMouseButton(0))
                        {
                            OnPlayfabSendStep(Consts.IDs.FTUE.PvpSteps.StealExplanation);

                            cont = true;
                            Mediator.DialogueControl.Hide();
                            Mediator.ScreenBlockerEnable(false);
                            _stealFrameRect.gameObject.SetActive(false);
                            break;


                        }

                        await Task.Yield();
                    }

                    await OnNextStep();
                }
                else
                {
                    Debug.LogError("Wrong tutorial election, fix");
                }
            }


            while (!cont)
            {
                await Task.Yield();
            }

        }

        private async Task ShowStealCaught()
        {
            OnStartRecordStep();

            Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();
            var continueButton = _increaseDifficultyPopup.transform.GetChild(0).Find("Button_Medium_Ppl").GetComponent<UIButton>();

            continueButton.interactable = false;

            ListenToEvent(GameEvent.OnStealResult, Act);

            async Task Act(object msg)
            {

                Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();

                var stealResult = (PVPStealResultType)msg;

                if (stealResult == PVPStealResultType.FailAndFight)
                {
                    OnPlayfabSendStep(Consts.IDs.FTUE.PvpSteps.StealCaught);

                    Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();

                    _equipNewEquipmentPopup = FindObjectOfType<NewEquipmentUI>(true).gameObject;

                    var cancelButton = _equipNewEquipmentPopup.transform.GetChild(1).GetChild(0).GetChild(2).Find("Button_Medium_Ppl").GetComponent<UIButton>();

                    cancelButton.interactable = false;

                    Mediator.ScreenBlockerEnable(true);

                    OnShowNextDialoge(MentorState.Severe, DialoguePosition.Bottom);

                    var cont = false;

                    Mediator.DialogueControl.DialogueButton.onClick.AddListener(async () =>
                    {
                        Mediator.DialogueControl.Hide();
                        Mediator.ScreenBlockerEnable(false);
                        continueButton.interactable = true;

                        cont = true;

                        await OnNextStep();
                    });

                    while (!cont)
                    {
                        await Task.Yield();
                    }

                }
            }

        }

        private async Task OnPVPWin()
        {
            //OnStartRecordStep();

            //Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();

            //_equipNewEquipmentPopup = FindObjectOfType<NewEquipmentUI>(true).gameObject;

            //var cancelButton = _equipNewEquipmentPopup.transform.GetChild(1).GetChild(0).GetChild(2).Find("Button_Medium_Ppl").GetComponent<UIButton>();

            //cancelButton.interactable = false;

            OnPlayfabSendStep(Consts.IDs.FTUE.PvpSteps.OnExit);
        }

        public override void OnCancelActivity()
        {
            base.OnCancelActivity();


        }

    }
}
