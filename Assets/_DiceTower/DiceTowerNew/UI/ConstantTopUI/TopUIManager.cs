using DiceTower.Shared;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew {
    /// <summary>This object shows the information of the player in all moment and changes when the scene require it</summary>
    public class TopUIManager : MonoBehaviour {
        [SerializeField] private TopUIView topUIView;

        //Dummy test
        [Header("Testing")]
        [SerializeField] private Button updateCurrencyDummyTestButton;
        [SerializeField] private string viewDummyTestText;
        [SerializeField] private bool isUsingCurrencyTestBool;
        [SerializeField] private CurrencyType currencyToShowTestBool;
        //Dummy test

        private ClientMsgSender m_clientMsgSender;

        /// <summary>
        /// Static event use to update the currancy according the playerData.<br></br>
        /// string => It's use for determine the current view<br></br><br></br>
        /// Tuple<br></br>
        /// bool => It's use for determine if some currency is used or if the health is use instead. True is equal to use Gem<br></br>
        /// CurrencyType? => It's use only if the bool is true. Determine the currency to use
        /// </summary>
        public static event Action<string, (bool, CurrencyType?)> OnUpdateTopUI;

        public void Configure(ClientMsgSender _clientMsgSender) {
            m_clientMsgSender = _clientMsgSender;

            OnUpdateTopUI = null;
            OnUpdateTopUI += UpdateUI;

            //Dummy test
            updateCurrencyDummyTestButton.onClick.AddListener(() => OnUpdateTopUI?.Invoke(viewDummyTestText, (isUsingCurrencyTestBool, currencyToShowTestBool)));
            //Dummy test

            void UpdateUI(string _currentViewName, (bool _isUsingCurrency, CurrencyType? _currencyType) _firstContainer) {
                m_clientMsgSender.ReqGetCurrency(
                    _response => {
                        var firstContainerQuantity = 0;

                        // If the currency result is not null and have the currencies searched, used them to update the top ui
                        if (_response is not null and { Currencies: not null } && _response.Currencies.TryGetValue(CurrencyType.CO, out int _coins) &&
                            (_firstContainer._isUsingCurrency ? _response.Currencies.TryGetValue(_firstContainer._currencyType ?? CurrencyType.None, out firstContainerQuantity) : true)) 
                        {
                            if (!_firstContainer._isUsingCurrency) {
                                //TODO: call request to get playerdata helth and set firstContainerQuantity with this value
                            }

                            topUIView.UpdateTopUI(_currentViewName, (_firstContainer._isUsingCurrency, firstContainerQuantity, _firstContainer._currencyType), _coins);
                        } 
                        
                        else if (_response.ErrorMessage is not null)
                            Debug.LogWarning(_response.ErrorMessage);
                    });

            }
        }
    }
}
