using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace DiceTowerNew
{
    public class TreasureActivityResultUIControl : ActivityResultUIControlBase<TreasureRoomActivityResult>
    {
        [SerializeField] private TreasureRoomResultUI _resultUI;

        public override void ShowResult(TreasureRoomActivityResult info, Action onContinue)
        {
            gameObject.SetActive(true);

            // _resultUI.SetIcon(info.icon);
            _resultUI.SetLabel(info.Label);
            // _resultUI.SetAmount(info.amount);
            // _resultUI.SetCoinPurseTotal(info.TotalCoins);
            // _resultUI.SetHealthValue(info.TotalLife, info.PlayerMaxLife);
            // _resultUI.SetLostCoins(info.LostCoins);


            _resultUI.OnContinue = onContinue;
        }
    }
}
