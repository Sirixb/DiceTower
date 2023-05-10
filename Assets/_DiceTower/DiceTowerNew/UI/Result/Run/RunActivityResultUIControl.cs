using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    public class RunActivityResultUIControl : ActivityResultUIControlBase<RunActivityResultInfo>
    {
        [SerializeField] private RunActivityResultUI _ui;

        public override void ShowResult(RunActivityResultInfo result, Action onContinue)
        {
            gameObject.SetActive(true);

            _ui.OnContinue = () =>
            {
                gameObject.SetActive(false);
                onContinue();
            };
        }
    }
}
