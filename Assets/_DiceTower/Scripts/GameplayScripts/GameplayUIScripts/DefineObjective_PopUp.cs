using Doozy.Runtime.UIManager;
using Doozy.Runtime.UIManager.Components;
using System;
using TMPro;
using UnityEngine;

namespace _DiceTower.Scripts.GameplayScripts.GameplayUIScripts.Minigames.TSW {
    public class DefineObjective_PopUp : MonoBehaviour {
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_InputField quantityToDefeatInputField;
        [SerializeField] private UIButton confirmQuantiyToDefeatButton;

        private Func<byte, string> DefaultText => (_maxCount) => $"Determine how many Warriors you are going to destroy (<b>1 to {_maxCount}</b>)";

        private void Awake() => quantityToDefeatInputField.text = 1.ToString();

        public void Config(int _warriorsLenght) {
            var maxSelectableCount = (byte)(_warriorsLenght - 1 >= 0 ? _warriorsLenght - 1: 0);

            titleText.text = DefaultText?.Invoke(maxSelectableCount);
            quantityToDefeatInputField.text = 1.ToString();

            quantityToDefeatInputField.onValueChanged.AddListener(_text => {
                byte quantityDefine = 1;
                byte.TryParse(quantityToDefeatInputField.text, out quantityDefine);

                if (string.IsNullOrEmpty(_text) || quantityDefine == 0)
                    quantityToDefeatInputField.text = 1.ToString();

                else if (quantityDefine > maxSelectableCount)  
                    quantityToDefeatInputField.text = maxSelectableCount.ToString();
            });
        }

        public byte GetInputfieldValue() => Convert.ToByte(quantityToDefeatInputField.text);
        public void SubscribeOnPressConfirmButton(Action _onPressConfirm) => confirmQuantiyToDefeatButton.onClickEvent.AddListener(() => _onPressConfirm());

        public void DisableButton() {
            confirmQuantiyToDefeatButton.SetState(UISelectionState.Disabled);
            confirmQuantiyToDefeatButton.onClickEvent.RemoveAllListeners();
        }
    }
}