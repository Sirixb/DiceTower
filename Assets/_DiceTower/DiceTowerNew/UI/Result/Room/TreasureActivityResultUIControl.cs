using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace DiceTowerNew
{
    public class TreasureActivityResultUIControl : ActivityResultUIControlBase<TreasureRoomResultInfo>
    {
        [SerializeField] private TreasureRoomResultUI resultUI;

        public override void ShowResult(TreasureRoomResultInfo info, Action onContinue)
        {
            gameObject.SetActive(true);

            // _resultUI.SetWin(info.IsPlayerWin);
            // _resultUI.SetCoinPurseTotal(info.TotalCoins);
            // _resultUI.SetHealthValue(info.TotalLife, info.PlayerMaxLife);
            // _resultUI.SetLostCoins(info.LostCoins);


            // _resultUI.OnContinue = onContinue;
        }
    }
}
