using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    public class EquipModalUIControl : MonoBehaviour
    {
        [SerializeField] private EquipModalUI _modalUI;

        private void Awake()
        {
            _modalUI.gameObject.SetActive(false);
        }

        public void Show(ClientMsgSender sender, EquipmentReward[] rewards, Action onContinue)
        {
            _modalUI.gameObject.SetActive(true);

            _modalUI.OnContinue = (isEquiped) =>
            {
                if (isEquiped)
                {
                    //sender.ReqSetEquipment(() =>
                    //{
                    //    _modalUI.gameObject.SetActive(false);

                    //    onContinue();
                    //});
                }
                else
                {

                }
                _modalUI.gameObject.SetActive(false);

                onContinue();
            };

        }
    }
}
