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


            _resultUI.SetLabel("You won a " + info.Label);
            _resultUI.SetAmount(info.Amount);
            _resultUI.SetIcon(info.Icon);

            _resultUI.OnContinue = onContinue;
        }
    }
}
