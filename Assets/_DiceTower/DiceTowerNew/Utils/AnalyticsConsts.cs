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
                
                public static partial class HeroType
                {
                    public const string Warrior = "warrior";
                    public const string Wizard = "wizard";
                    public const string Thief = "thief";
                }

                public static partial class PlayerPrefs
                {
                    public const string Transaction = "transaction_id";
                    public const string Run = "run_id";
                }
            }
        }
    }
}
