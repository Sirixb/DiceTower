using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew
{
    public class CombatResultUIControl : MonoBehaviour
    {
        [SerializeField] private Button _button;

        private void Awake()
        {
            _button.onClick.AddListener(OnContinue);
        }

        public void ShowResults(CombatRoomActivityResult result)
        {

        }

        private void OnContinue()
        {

        }
    }
}
