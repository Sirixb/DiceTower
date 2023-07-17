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
                ShowDoubleYourBet,
                ShowOnWinBattle,
                ShowWinBattleNextText,
                ShowWinBattleFinalText
            };

            _combatRoomRootObj = GameObject.Find("CombatRoomUI(Clone)");
            _doubleBetSliderObj = _combatRoomRootObj.transform.Find("DoubleBet_Button").gameObject;
        }

        private async Task Intro()
        {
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
                OnPlayfabSendStep(Consts.IDs.FTUE.CombatSteps.DiceThrow);

                UnlistenEvent(GameEvent.OnPlayerDiceThrown, OnDiceThrown);
            }

            while (true)
            {
                if (Input.GetMouseButtonDown(0))
                {
                    _swipeUpToolTip.gameObject.SetActive(false);

                    await OnNextStep();

                    break;
                }

                await Task.Yield();
            }
        }

        private async Task ShowBadStart()
        {
            ListenToEvent(GameEvent.OnDicePairingEnd, ShowBad);

            Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();

            async Task ShowBad(object msg)
            {
                OnStartRecordStep();

                _doubleBetSliderObj.gameObject.SetActive(true);

                Mediator.ScreenBlockerEnable(true);
                OnShowNextDialoge(MentorState.Neutral, DialoguePosition.Center);

                Mediator.DialogueControl.DialogueButton.onClick.AddListener(Act);

                async void Act()
                {
                    OnPlayfabSendStep(Consts.IDs.FTUE.CombatSteps.BadStart);

                    Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();

                    OnShowNextDialoge(MentorState.Severe, DialoguePosition.Center);

                    Mediator.DialogueControl.DialogueButton.onClick.AddListener(async () =>
                    {
                        Mediator.ScreenBlockerEnable(false);
                        Mediator.DialogueControl.Hide();

                        await OnNextStep();
                    });
                }

                UnlistenEvent(GameEvent.OnDicePairingEnd, ShowBad);
            }
        }

        private async Task ShowDoubleYourBet()
        {
            OnStartRecordStep();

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

                OnPlayfabSendStep(Consts.IDs.FTUE.CombatSteps.OnBetDoubled);

                Mediator.DialogueControl.Hide();
                _doubleYourBetToolTip.gameObject.SetActive(false);

                //OnShowNextDialoge(MentorState.Severe, DialoguePosition.Center);


                UnlistenEvent(GameEvent.OnDoubleBet, Act);
                swipeUpObj.SetActive(true);

                await OnNextStep();
            }


            while (true)
            {
                if (Input.GetMouseButtonDown(0))
                {
                    _doubleYourBetToolTip.gameObject.SetActive(false);
                    break;
                }

                await Task.Yield();
            }
        }

        private async Task ShowOnWinBattle()
        {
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


                    await OnNextStep();
                });
            }

        }

        private async Task ShowWinBattleNextText()
        {
            Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();

            OnShowNextDialoge(MentorState.Happy, DialoguePosition.Bottom);

            Mediator.DialogueControl.DialogueButton.onClick.AddListener(async () =>
            {
                await OnNextStep();
            });

            //--yield return null;
        }

        private async Task ShowWinBattleFinalText()
        {
            Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();
            //Mediator.DialogueControl.DialogueButton.onClick.AddListener(FinalTex);

            Mediator.DialogueControl.Hide();
            Mediator.ScreenBlockerEnable(false);

            Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();
            OnPlayfabSendStep(Consts.IDs.FTUE.CombatSteps.OnWin);

            await OnNextStep();

            //async void FinalTex()
            //{
            //    Mediator.DialogueControl.Hide();
            //    Mediator.ScreenBlockerEnable(false);

            //    Mediator.DialogueControl.DialogueButton.onClick.RemoveAllListeners();
            //    await OnNextStep();
            //}

            //yield return null;
        }

        public override void OnCancelActivity()
        {
            base.OnCancelActivity();

        }
    }
}