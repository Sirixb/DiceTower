using _DiceTower.Scripts.DataClasses;
using _DiceTower.Scripts.DataClasses.SharedModels;
using _DiceTower.Scripts.GameplayScripts.GameplayUIScripts.Minigames.TSW;
using _DiceTower.Scripts.GameplayScripts.Minigames;
using Doozy.Runtime.UIManager;
using PixelCrushers.DialogueSystem;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace _DiceTower.Scripts.GameplayScripts.GameplayUIScripts.Minigames {
    public class TheStrawWarriorsUI : MinigameUI
    {
        public TSWWarriorOption warriorOptionPrefab;
        public GameObject verticalGridPrefab;
        public Transform horizontalGrid;
        
        private List<TSWWarriorOption> m_warriorOptions;
        private Sprite normalWarriorSprite, pressedWarriorSprite, burstWarriorSprite;

        protected override string SPRITE_CONTAINER_ADDRESSABLE_KEY => "TheStrawWarriorsSprites";
        private const string DEFEAT_POPUP_KEY = "TWSDefineObjectivePopUp";

        public void Config(MinigameController minigameController, TSWResponse _response, Action<byte, Action> _onRequestConfigure, Action<byte> _setTSWWarriorOption) {
            base.Config(minigameController);

            horizontalGrid.DestroyChildren();
            m_warriorOptions = new List<TSWWarriorOption>();

            var popUp = minigameController.UIHandler.GetPopUpView(DEFEAT_POPUP_KEY, false);
            minigameController.OnOpenView += () => popUp.Show();
            
            var definedPopUp = popUp.GetComponent<DefineObjective_PopUp>();

            definedPopUp?.Config(_response.warriorsGrid.WarriorsCount());
            definedPopUp?.SubscribeOnPressConfirmButton(() => {
                definedPopUp.DisableButton();

                normalWarriorSprite = m_assetsManager.LoadSprite(SPRITE_CONTAINER_ADDRESSABLE_KEY, "StrawWarrior_Normal");
                pressedWarriorSprite = m_assetsManager.LoadSprite(SPRITE_CONTAINER_ADDRESSABLE_KEY, "StrawWarrior_Pressed");
                burstWarriorSprite = m_assetsManager.LoadSprite(SPRITE_CONTAINER_ADDRESSABLE_KEY, "StrawWarrior_Burst");

                _onRequestConfigure?.Invoke(
                    definedPopUp.GetInputfieldValue(),
                    () => {
                        titleText.LinealFade(minigameController.MinigameName);

                        for (int i = 0, k = 0; i < _response.warriorsGrid.widthCount; i++) {
                            var gridEntry = Instantiate(verticalGridPrefab, horizontalGrid);

                            for (int j = 0; j < _response.warriorsGrid.heightCount; j++) {
                                var index = k;
                                k++;

                                var warriorEntry = Instantiate(warriorOptionPrefab, gridEntry.transform);
                                m_warriorOptions.Add(warriorEntry);

                                warriorEntry.OptionImage.sprite = normalWarriorSprite;
                                warriorEntry.OptionButton.onClickEvent.AddListener(() => _setTSWWarriorOption?.Invoke((byte)index));
                            }
                        }
                        m_warriorOptions.ForEach(x => x.OptionButton.SetState(UISelectionState.Normal));
                });

            });

            
        }

        public TSWWarriorOption GetTSWWarriorOption(int _index )
        {
            if (m_warriorOptions == null || m_warriorOptions.Count == 0)
            {
                Debug.LogWarning("The TSWWarriorOptions array is null or empty");
                return null;
            }
            else if (_index>=m_warriorOptions.Count)
            {
                Debug.LogWarning($"The playerChoiseButton array exceed the length{_index}");
                return null;
            }
            return m_warriorOptions[_index];
        }

        public void BlockTSWWarriorOption(TSWWarriorOption _TSWWarriorOption) => _TSWWarriorOption.OptionButton.SetState(UISelectionState.Disabled);
        public void BlockAllTSWWarriorOptions() => m_warriorOptions.ForEach(x => x.OptionButton.SetState(UISelectionState.Disabled));

        public void ChangeWarriorSprite(TSWWarriorOption _TSWWarriorOption, bool _isPressed) => _TSWWarriorOption.OptionImage.sprite = _isPressed ? pressedWarriorSprite : normalWarriorSprite;
        public void BurstWarriorSprite(TSWWarriorOption _bombOption) => _bombOption.OptionImage.sprite = burstWarriorSprite;

        public IEnumerator DisplayReward(TSWResponse _response = null, Action _onFinish = null) {
            var message = SetColorByResult($"<b>{m_colorsResult[_response.MinigameResult]._result}</b>", _response.MinigameResult) +
                $"{(_response.MinigameResult == MinigameResult.Win ? $"\nDefeated: <b>{_response.playedWarriors.Count}/{_response.quantityDefinedToDefeat}</b>" : "")}";
            
            Debug.LogWarning(message);

            if (_response != null && _response.isMinigameFinished && _response.MinigameResult == MinigameResult.Win) {
                DialogueManager.HideAlert();
                DialogueManager.ShowAlert(_response.warriorsDefeatedPrizeModel.coinsPrize == 0 ?
                    $"You get your bet back" :
                    $"Coins:\n<b>+{_response.warriorsDefeatedPrizeModel.coinsPrize}</b>", rewardWaitTime);
            }

            titleText.LinealFade(message, !_response.isMinigameFinished ? rewardWaitTime : timeToWaitToFinishGame);
            yield return new WaitForSeconds(!_response.isMinigameFinished ? rewardWaitTime : timeToWaitToFinishGame);

            _onFinish?.Invoke();
        }
    }
}
