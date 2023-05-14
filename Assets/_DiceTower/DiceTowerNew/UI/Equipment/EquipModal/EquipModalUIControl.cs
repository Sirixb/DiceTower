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

        public void Show(ClientMsgSender sender, RewardInfo[] rewards, Action onContinue)
        {
            _modalUI.gameObject.SetActive(true);

            var equipmentRewards = rewards.Select(x => x.Type == RewardType.Equipment);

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
