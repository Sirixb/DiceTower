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

        public PlayerStatsUI StatsUI => _statsUI;
        public PlayerDiceUIControl DiceUI => _diceUI;
    }
}
