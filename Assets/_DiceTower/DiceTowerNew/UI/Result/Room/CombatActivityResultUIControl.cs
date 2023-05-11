using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace DiceTowerNew
{
    public class CombatActivityResultUIControl : ActivityResultUIControlBase<CombatRoomResultInfo>
    {
        [SerializeField] private CombatRoomResultUI _resultUI;

        public override void ShowResult(CombatRoomResultInfo info, Action onContinue)
        {
            gameObject.SetActive(true);

            _resultUI.SetWin(info.IsPlayerWin);
            _resultUI.SetCoinPurseTotal(info.TotalCoins);
            _resultUI.SetHealthValue(info.TotalLife, info.PlayerMaxLife);
            _resultUI.SetLostCoins(info.LostCoins);


            _resultUI.OnContinue = () =>
            {
                HideResults();
                onContinue();
            };
        }
    }
}
