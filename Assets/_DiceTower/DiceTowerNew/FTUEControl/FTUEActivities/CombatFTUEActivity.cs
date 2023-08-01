using Doozy.Runtime.UIManager.Components;
using PlayFab.EconomyModels;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew
{
    public class CombatFTUEActivity : FTUEActivtyBase<CombatFTUEData>
    {
        [SerializeField] private RectTransform _swipeUpToolTip;
        [SerializeField] private RectTransform _doubleYourBetToolTip;

        private GameObject _combatRoomRootObj;
        private GameObject _doubleBetSliderObj;


        protected override void Config(out Func<Task>[] steps)
        {
            steps = new Func<Task>[]
            {
                Intro,
                Second,
                ShowAskToSwipe,
                ShowBadStart,
                ShowDoubleTip,
                ShowDoubleYourBet,
                ShowOnWinBattle,
            };

            _combatRoomRootObj = GameObject.Find("CombatRoomUI(Clone)");
            _doubleBetSliderObj = _combatRoomRootObj.transform.Find("DoubleBet_Button").gameObject;
        }
        int combatCounter = 0;
        private async Task Intro()
        {
            combatCounter = PlayerPrefs.GetInt("CombatCounter", 0);
            switch (combatCounter)
            {
                case 0:
                    //Do nothing :D
                    break;
                case 1:
                        await MoveToSpecificStep(4,4);
                        return;
                    break;
                case 2:
                        await MoveToSpecificStep(6,7);
                        return;
                    break;
                default:
                    break;
            }

            OnStartRecordStep();

            _doubleBetSliderObj.SetActive(false);

            OnShowNextDialoge(MentorState.Neutral, DialoguePosition.Center);

            await Task.Yield();

            Mediator.BackButtonEnable(false);
            Mediator.ScreenBlockerEnable(true);

            Mediator.DialogueControl.DialogueButton.onClick.AddListener(async () =>
            {
                OnPlayfabSendStep(Consts.IDs.FTUE.CombatSteps.Intro);
                await OnNextStep();
            });


            PlayerPrefs.SetInt("CombatCounter", 1);
        }

        private async Task Second()
        {

            Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();

            OnShowNextDialoge(MentorState.Happy, DialoguePosition.Center);

            //yield return null;
            Mediator.ScreenBlockerEnable(true);

            Mediator.DialogueControl.DialogueButton.onClick.AddListener(async () =>
            {
                await OnNextStep();
            });
        }

        private async Task ShowAskToSwipe()
        {
            OnStartRecordStep();

            _swipeUpToolTip.gameObject.SetActive(true);
            Mediator.ScreenBlockerEnable(false);

            Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();
            Mediator.DialogueControl.Hide();

            _doubleBetSliderObj.gameObject.SetActive(false);

            ListenToEvent(GameEvent.OnPlayerDiceThrown, OnDiceThrown);

            async Task OnDiceThrown(object _)
            {
                _swipeUpToolTip.gameObject.SetActive(false);
                await OnNextStep();



                OnPlayfabSendStep(Consts.IDs.FTUE.CombatSteps.DiceThrow);

                UnlistenEvent(GameEvent.OnPlayerDiceThrown, OnDiceThrown);
            }

            //while (true)
            //{
            //    if (Input.GetMouseButtonDown(0))
            //    {
            //        _swipeUpToolTip.gameObject.SetActive(false);

            //        await OnNextStep();

            //        break;
            //    }

            //    await Task.Yield();
            //}
        }

        private async Task ShowBadStart()
        {
            ListenToEvent(GameEvent.OnDicePairingEnd, ShowBad);

            Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();

            async Task ShowBad(object msg)
            {
                OnStartRecordStep();

                //_doubleBetSliderObj.gameObject.SetActive(true);

                Mediator.ScreenBlockerEnable(true);
                OnShowNextDialoge(MentorState.Neutral, DialoguePosition.Center);

                UnlistenEvent(GameEvent.OnDicePairingEnd, ShowBad);

                Mediator.DialogueControl.DialogueButton.onClick.AddListener(async () =>
                {
                    //OnPlayfabSendStep(Consts.IDs.FTUE.CombatSteps.Intro);
                    Mediator.DialogueControl.Hide();
                    Mediator.ScreenBlockerEnable(false);
                    Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();

                    ListenToEvent(GameEvent.OnCombatWin, Act);

                    async Task Act(object msg)
                    {
                        OnStartRecordStep();

                        OnShowNextDialoge(MentorState.Cocky, DialoguePosition.Bottom);
                        //--OnShowNextDialoge(MentorState.Cocky, DialoguePosition.Bottom); // remove this one
                        Mediator.ScreenBlockerEnable(true);

                        Mediator.DialogueControl.DialogueButton.onClick.AddListener(async () =>
                        {
                            UnlistenEvent(GameEvent.OnCombatWin, Act);

                            Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();
                            //Mediator.DialogueControl.DialogueButton.onClick.AddListener(FinalTex);

                            Mediator.DialogueControl.Hide();
                            Mediator.ScreenBlockerEnable(false);

                            Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();
                            OnPlayfabSendStep(Consts.IDs.FTUE.CombatSteps.OnWin);

                        });
                    }
                });
            }
        }

        //First combat tutorial end here 

        private async Task ShowDoubleTip()
        {
            Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();

            await ShowBad();

            async Task ShowBad()
            {
                OnStartRecordStep();

                _doubleBetSliderObj.gameObject.SetActive(true);

                Mediator.ScreenBlockerEnable(true);
                OnShowNextDialoge(MentorState.Neutral, DialoguePosition.Center);

                Mediator.DialogueControl.DialogueButton.onClick.AddListener(async () =>
                {
                    //OnPlayfabSendStep(Consts.IDs.FTUE.CombatSteps.Intro);
                    //await OnNextStep();
                    await MoveToSpecificStep(5, 5);
                });
            }
        }

        private async Task ShowDoubleYourBet()
        {
            OnStartRecordStep();

            PlayerPrefs.SetInt("CombatCounter", 2);

            Mediator.ScreenBlockerEnable(false);
            Mediator.DialogueControl.Hide();

            var swipeUpObj = _combatRoomRootObj.transform.Find("Player_Dice_Container").gameObject;

            swipeUpObj.SetActive(false);

            Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();

            //--OnShowTooltip(4, new PositionConfig(), default);
            _doubleYourBetToolTip.gameObject.SetActive(true);

            ListenToEvent(GameEvent.OnDoubleBet, Act);

            async Task Act(object msg)
            {
                Debug.Log("On double bet");
                _doubleYourBetToolTip.gameObject.SetActive(false);

                OnPlayfabSendStep(Consts.IDs.FTUE.CombatSteps.OnBetDoubled);

                Mediator.DialogueControl.Hide();
                _doubleYourBetToolTip.gameObject.SetActive(false);

                //OnShowNextDialoge(MentorState.Severe, DialoguePosition.Center);

                async void ActTwo()
                {
                    await Task.Delay(2500);

                    OnPlayfabSendStep(Consts.IDs.FTUE.CombatSteps.BadStart);

                    Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();

                    OnShowNextDialoge(MentorState.Severe, DialoguePosition.Center);
                    Mediator.ScreenBlockerEnable(true);

                    Mediator.DialogueControl.DialogueButton.onClick.AddListener(async () =>
                    {
                        Mediator.ScreenBlockerEnable(false);
                        Mediator.DialogueControl.Hide();
                    });
                }

                ActTwo();

                UnlistenEvent(GameEvent.OnDoubleBet, Act);
                swipeUpObj.SetActive(true);
            }


            //while (true)
            //{
            //    if (Input.GetMouseButtonDown(0))
            //    {
            //        _doubleYourBetToolTip.gameObject.SetActive(false);
            //        break;
            //    }

            //    await Task.Yield();
            //}
        }

        private GameObject _equipNewEquipmentPopup;

        private async Task ShowOnWinBattle()
        {
            Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();

            ListenToEvent(GameEvent.OnCombatWin, Acti);

            _equipNewEquipmentPopup = FindObjectOfType<NewEquipmentUI>(true).gameObject;

            var cancelButton = _equipNewEquipmentPopup.transform.GetChild(1).GetChild(0).GetChild(2).Find("Button_Medium_Ppl").GetComponent<UIButton>();

            cancelButton.interactable = false;

            var aceptButton = _equipNewEquipmentPopup.transform.GetChild(1).GetChild(0).GetChild(2).Find("Button_Medium_Ppl (1)").GetComponent<UIButton>();

            aceptButton.onClickEvent.AddListener(() => LastMessage());

            async Task Acti(object a)
            {
                Mediator.ScreenBlockerEnable(true);
                OnShowNextDialoge(MentorState.Cocky, DialoguePosition.Bottom);

                Mediator.DialogueControl.DialogueButton.onClick.AddListener(async () =>
                {
                    Mediator.DialogueControl.Hide();
                    Mediator.ScreenBlockerEnable(false);

                    await OnNextStep();
                });

                UnlistenEvent(GameEvent.OnCombatWin, Acti);
            }

            async Task LastMessage()
            {
                OnShowNextDialoge(MentorState.Severe, DialoguePosition.Bottom);
                Mediator.ScreenBlockerEnable(true);

                Mediator.DialogueControl.DialogueButton.onClick.AddListener(async () =>
                {
                    Mediator.DialogueControl.Hide();
                    Mediator.ScreenBlockerEnable(false);
                });
            }
        }

        public override void OnCancelActivity()
        {
            base.OnCancelActivity();

        }
    }
}