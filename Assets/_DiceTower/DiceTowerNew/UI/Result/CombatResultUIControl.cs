using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace DiceTowerNew
{
    public class CombatResultUIControl : RoomResultUIControlBase
    {
        [SerializeField] private CombatRoomResultUI _resultUI;

        public override void ShowResult(RoomResultInfo info, Action onContinue)
        {
            gameObject.SetActive(true);

            var result = info as CombatRoomResultInfo;

            _resultUI.SetWin(result.IsPlayerWin);
            _resultUI.SetCoinPurseTotal(result.TotalCoins);
            _resultUI.SetHealthValue(result.TotalLife, Consts.MaxPlayerLife);
            _resultUI.SetLostCoins(result.LostCoins);


            _resultUI.OnContinue = onContinue;
        }
    }
}
