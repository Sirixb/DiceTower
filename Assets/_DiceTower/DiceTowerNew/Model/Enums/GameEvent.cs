using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DiceTowerNew
{
    public enum GameEvent
    {
        OnPlayerDiceThrown,
        OnDicePairingEnd,
        OnDoubleBet,
        OnCombatWin,
        OnLevelSelected,
        OnEnterPVPRoom,
        OnEnterCombatRoom,
        OnEnterHomeScreen,
        OnEnterEquipmentUpgradeScreen,
        OnPVpPlayerIntentions,
        OnStealResult
    }
}
