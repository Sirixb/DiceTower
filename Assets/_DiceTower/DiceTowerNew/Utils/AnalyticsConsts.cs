using System;
using static DiceTowerNew.Consts.IDs.Analytics;

namespace DiceTowerNew
{
    public static partial class Consts 
    {
        public static partial class IDs
        {
            public static partial class Analytics
            {
                public const string LoadingStep = "loading_step";
                public const string FTUEStep = "ftue_step";
                public const string AppOpen = "app_open";
                public const string PrivacyPolicyGame = "privacy_policy_game";
                public const string CommodityTransaction = "commodity_transaction";
                public const string RunStarted = "run_started";
                public const string RunEnded = "run_ended";
                public const string RoomEnded = "room_ended";
                public const string ItemUpgrade = "item_upgrade";

                public static partial class TransactionType
                {
                    public const string Buy = "buy";
                    public const string Spend = "spend";
                    public const string Receive = "receive";
                }

                public static partial class Commodity
                {
                    public const string Coin = "coins";
                    public const string Key = "keys";
                    public const string Equipment = "equipments";
                }

                public static partial class RunEnd
                {
                    public static partial class OutcomeType
                    {
                        public const string Win = "win";
                        public const string Loss = "loss";
                    }
                    
                    public static partial class Outcome
                    {
                        public const string BossDefeated = "boss_defeated";
                        public const string OutOfCoins = "out_of_coins";
                        public const string OutOfLives = "out_of_lives";
                        public const string Quit = "quit";
                    }
                }

                public static partial class TowerType
                {
                    public const string Garden = "garden";
                    public const string Ice = "ice";
                    public const string RockAndFire = "rockAndFire";
                }
                
                public static partial class HeroType
                {
                    public const string Warrior = "warrior";
                    public const string Wizard = "wizard";
                    public const string Thief = "thief";
                }

                public static partial class PlayerPrefs
                {
                    public const string Transaction = "transaction_id";
                    public const string PlayerID = "player_id";
                    public const string Run = "run_id";
                }
            }
        }
    }
}
