// Copyright (c) 2015 - 2022 Doozy Entertainment. All Rights Reserved.
// This code can only be used under the standard Unity Asset Store End User License Agreement
// A Copy of the EULA APPENDIX 1 is available at http://unity3d.com/company/legal/as_terms

//.........................
//.....Generated Class.....
//.........................
//.......Do not edit.......
//.........................

using System.Collections.Generic;
// ReSharper disable All
namespace Doozy.Runtime.UIManager.Containers
{
    public partial class UIView
    {
        public static IEnumerable<UIView> GetViews(UIViewId.Gameplay id) => GetViews(nameof(UIViewId.Gameplay), id.ToString());
        public static void Show(UIViewId.Gameplay id, bool instant = false) => Show(nameof(UIViewId.Gameplay), id.ToString(), instant);
        public static void Hide(UIViewId.Gameplay id, bool instant = false) => Hide(nameof(UIViewId.Gameplay), id.ToString(), instant);

        public static IEnumerable<UIView> GetViews(UIViewId.Home id) => GetViews(nameof(UIViewId.Home), id.ToString());
        public static void Show(UIViewId.Home id, bool instant = false) => Show(nameof(UIViewId.Home), id.ToString(), instant);
        public static void Hide(UIViewId.Home id, bool instant = false) => Hide(nameof(UIViewId.Home), id.ToString(), instant);

        public static IEnumerable<UIView> GetViews(UIViewId.Login id) => GetViews(nameof(UIViewId.Login), id.ToString());
        public static void Show(UIViewId.Login id, bool instant = false) => Show(nameof(UIViewId.Login), id.ToString(), instant);
        public static void Hide(UIViewId.Login id, bool instant = false) => Hide(nameof(UIViewId.Login), id.ToString(), instant);

        public static IEnumerable<UIView> GetViews(UIViewId.Minigames id) => GetViews(nameof(UIViewId.Minigames), id.ToString());
        public static void Show(UIViewId.Minigames id, bool instant = false) => Show(nameof(UIViewId.Minigames), id.ToString(), instant);
        public static void Hide(UIViewId.Minigames id, bool instant = false) => Hide(nameof(UIViewId.Minigames), id.ToString(), instant);
    }
}

namespace Doozy.Runtime.UIManager
{
    public partial class UIViewId
    {
        public enum Gameplay
        {
            Bet,
            Combat,
            Map,
            NPC,
            Purchase,
            PvP,
            Rewards,
            Trap,
            Treasure,
            WeaponSelection
        }

        public enum Home
        {
            Achievements,
            Battle,
            BattlePass,
            Dailies,
            Equipement,
            Events,
            IdleRewards,
            LimitedOffers,
            Lootboxes,
            Main,
            Notifications,
            Profile,
            Settings,
            Store,
            Upgrades
        }

        public enum Login
        {
            Login,
            Recovery,
            Register
        }

        public enum Minigames
        {
            RockPaperScissorView,
            TheStrawWarriors
        }    
    }
}