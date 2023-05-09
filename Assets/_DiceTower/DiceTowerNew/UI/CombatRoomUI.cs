using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    public class CombatRoomUI : RoomUIBase
    {
        [SerializeField] private PlayerStatsUI _statsUI;
        [SerializeField] private PlayerDiceUIControl _diceUI;
        [SerializeField] private BetUIControl _betController;
        [SerializeField] private CombatResultUIControl _combatResult;

        public PlayerStatsUI StatsUI => _statsUI;
        public PlayerDiceUIControl DiceUI => _diceUI;
        public BetUIControl BetUIControl => _betController;
        public override RoomResultUIControlBase ResultControl => _combatResult;

        public override void OnInitialize()
        {
            _combatResult.gameObject.SetActive(false);
        }
    }
}
