using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DiceTowerNew
{
    public partial class Consts
    {
        public partial class IDs
        {
            public class FTUE
            {
                public const string UpgradeStepName = "upgrade_step";
                public const string SurpriseLevel = "surprise_level_step";
                public const string TreasureStepName = "treasure_step";

                public class IntroSteps 
                {
                    public const string TutorialStart = "tutorial_start_step";
                    public const string SelectTower = "select_tower_step";
                    public const string SelectLevel = "select_level_step";
                }

                public class CombatSteps 
                {
                    public const string Intro = "combat_intro_step";
                    public const string DiceThrow = "combat_first_dice_throw_step";
                    public const string BadStart = "combat_bad_start_step";
                    public const string AskDoubleBet = "combat_ask_double_bet_step";
                    public const string OnBetDoubled = "combat_bet_doubled_step";
                    public const string OnWin = "combat_first_win_step";
                    public const string OnExit = "combat_exit_step";
                
                }
                
                public class TreasureSteps
                {
                    public const string Intro = "treasure_intro_step";
                    public const string OnExit = "treasure_exit_step";
                }

                public class PvpSteps
                {
                    public const string Intro = "pvp_intro_step";
                    //public const string Step = "";
                }
            }
        }
    }
}
