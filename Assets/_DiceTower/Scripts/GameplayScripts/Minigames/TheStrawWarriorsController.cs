using _DiceTower.Scripts.DataClasses;
using _DiceTower.Scripts.DataClasses.SharedModels;
using _DiceTower.Scripts.GameplayScripts.GameplayUIScripts.Minigames;
using _DiceTower.Scripts.GameplayScripts.GameplayUIScripts.Minigames.TSW;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static _DiceTower.Scripts.DataClasses.MinigameDatabase;
using static _DiceTower.Scripts.DataClasses.MinigameDatabase.MinigameData;

namespace _DiceTower.Scripts.GameplayScripts.Minigames {
    public class TheStrawWarriorsController : MinigameController
    {
        [SerializeField] private TheStrawWarriorsUI theStrawWarriorsUI;
        private TheStrawWarriorsModel theStrawWarriorsModel;

        private Coroutine m_displayRewardCoroutine;

        public override MinigameType MinigameType => MinigameType.TheStrawWarriors;
        protected override string MinigameUIView => "TheStrawWarriors";


        /// <summary> Initializes the minigame with a given <see cref="MinigameData"/> </summary>
        /// <param name="_minigameData">the minigame's data</param>
        public override void SetMinigame(MinigameData _minigameData)
        {
            base.SetMinigame(_minigameData);

            theStrawWarriorsModel = _minigameData.theStrawWarriorsModel;
            theStrawWarriorsUI.SetMinigameInteractable(false);

            // Send a request to configure and get the necessary data to this minigame
            m_requestHandler.SendRequest<TSWResponse>(
                   "TSWRequest",
                   null,
                    _tswResponse => {
                       if (_tswResponse.responseState == Response.ResponseState.Success)
                           theStrawWarriorsUI.Config(this, _tswResponse, SetQuantityToDefeatRequest, CheckStrawWarrior);
                       else {
                            // TODO: show a popUp with the option of try send the request again
                            Debug.LogWarning(_tswResponse.message);
                            FinalizeMinigame(MinigameResult.Indeterminated);
                       }
                   });

            #region SetMinigame - Internal

            // Set the necesary warriors quantity to defeat defined by the user in frontend
            void SetQuantityToDefeatRequest(byte _quantityToDefeat, Action _onSuccessRequest) {
                m_requestHandler.SendRequest<TSWResponse>(
                    "TSWRequest", 
                    new Dictionary<string, object>() { ["warriorsCount"] = _quantityToDefeat },
                    _tswResponse => {
                        if (_tswResponse.responseState == Response.ResponseState.Success)
                            _onSuccessRequest?.Invoke();
                        else {
                            // TODO: show a popUp with the option of try send the request again
                            Debug.LogWarning(_tswResponse.message);
                            FinalizeMinigame(MinigameResult.Indeterminated);
                        }
                    });
            }

            // Event invoked when a player select a StrawWarrior in the Gameplay scene
            void CheckStrawWarrior(byte index) {
                theStrawWarriorsUI.SetMinigameInteractable(false);

                var playerOption = theStrawWarriorsUI.GetTSWWarriorOption(index);
                theStrawWarriorsUI.BlockTSWWarriorOption(playerOption);
                theStrawWarriorsUI.ChangeWarriorSprite(playerOption, true);

                m_requestHandler.SendRequest<TSWResponse>(
                    "TSWRequest",
                    new Dictionary<string, object>() { ["warriorIndex"] = index },
                    _tswResponse => {
                        if (_tswResponse.responseState == Response.ResponseState.Success) {

                            // Validate if the PlayerOption searched exists
                            if (playerOption == null) {
                                Debug.LogWarning($"<color=red>The {nameof(TSWWarriorOption)} searched with the index {index} couldn't found into the UI models array</color>");
                                return;
                            }

                            if (_tswResponse.isMinigameFinished)
                                theStrawWarriorsUI.BlockAllTSWWarriorOptions();

                            if (m_displayRewardCoroutine != null)
                                StopCoroutine(m_displayRewardCoroutine);

                            m_displayRewardCoroutine = StartCoroutine(DetermineWarriorStatus());

                            #region Lambda - Internal

                            IEnumerator DetermineWarriorStatus() {
                                switch (_tswResponse.MinigameResult) {
                                    case MinigameResult.Win:
                                        if (!_tswResponse.isMinigameFinished) {
                                            theStrawWarriorsUI.SetMinigameInteractable(true);
                                            yield return theStrawWarriorsUI.DisplayReward(_tswResponse);
                                        }
                                        else yield return theStrawWarriorsUI.DisplayReward(_tswResponse, () => FinalizeMinigame(_tswResponse.MinigameResult));
                                        break;

                                    case MinigameResult.Lose:
                                        theStrawWarriorsUI.BurstWarriorSprite(playerOption);
                                        yield return theStrawWarriorsUI.DisplayReward(_tswResponse, () => FinalizeMinigame(_tswResponse.MinigameResult));
                                        break;

                                    case MinigameResult.Indeterminated: Debug.LogWarning(_tswResponse.message); break;
                                    default: break;
                                }
                                m_displayRewardCoroutine = null;
                            }
                            #endregion Lambda - Internal
                        } 
                        else {
                            // TODO: show a popUp with the option of try send the request again
                            Debug.LogWarning(_tswResponse.message);
                            FinalizeMinigame(MinigameResult.Indeterminated);
                        }
                    });
            }

            #endregion SetMinigame - Internal
        }

        public override void PlayMinigame() { }
    }
}
