using System.Collections.Generic;

public class AnalyticsObjects
{
    //loading step is completed:
    private Dictionary<string, object> loading_step = new Dictionary<string, object> {
            { "step_number", 0 },
            { "step_name", "" },
            { "step_duration", .0f }, //In seconds
            { "is_final_step", false }
        };
    public Dictionary<string, object> _loading_step { get { return loading_step; } set { loading_step = value; } }

    //tutorial step is completed:
    private Dictionary<string, object> ftue_step = new Dictionary<string, object> {
            { "step_number", 0 },
            { "step_name", "" },
            { "step_duration", .0f }, //In seconds
            { "is_final_step", false }
        };
    public Dictionary<string, object> _ftue_step { get { return ftue_step; } set { ftue_step = value; } }

    //app is opened:
    private Dictionary<string, object> app_open = new Dictionary<string, object> {
            { "is_first_open", false },
            { "loading_duration", 0 }, //In seconds //Get whent user is playfab login with Time.realtimeSinceStartup
            { "time_open_play", 0 },   //In seconds
            { "total_open_game", new KeyValuePair<string, int>() } //counter
        };
    public Dictionary<string, object> _app_open { get { return app_open; } set { app_open = value; } }

    //privacy policy is shown:
    //privacy policy is accepted:
    private Dictionary<string, object> privacy_policy_game = new Dictionary<string, object> {
            { "is_show", false },
            { "is_accepted", false }
        };
    public Dictionary<string, object> _privacy_policy_game { get { return privacy_policy_game; } set { privacy_policy_game = value; } }

    //player sinks / sources a commodity (eg. coin) (gold and keys):
    private Dictionary<string, object> commodity_transaction = new Dictionary<string, object> {
            { "commodity_id", "" },
            { "transaction_id", "" },
            { "transaction_type", "" },
            { "quantity", 0 },
            { "start_balance", 0 },
            { "end_balance", 0 },
            { "reference_id", "" },
            { "reference_name", "" }
        };
    public Dictionary<string, object> _commodity_transaction { get { return commodity_transaction; } set { commodity_transaction = value; } }

    //player starts a new tower run:
    private Dictionary<string, object> run_started = new Dictionary<string, object> {
            { "run_id", "" },
            { "tower_id", "" },
            //{ "run_start_balance", "" },
            { "run_player_start_balance", "" },
            { "run_start_lives", "" },
            { "tower_type", "" },
            { "tower_rooms", "" },
            { "hero_type", "" },
            //{ "hero_start_stats", "" }, //value = Json list ???
            { "hero_start_equipment", "" } //value = Json list ???
        };
    public Dictionary<string, object> _run_started { get { return run_started; } set { run_started = value; } }

    //player ends a tower run:
    private Dictionary<string, object> run_ended = new Dictionary<string, object> {
            { "run_id", "" },
            { "tower_id", "" },
            //{ "run_end_balance", "" },
            { "run_player_end_balance", "" },
            { "run_end_lives", "" },
            { "tower_rooms_left_quantity", "" },
            { "tower_rooms_cleared_quantity", "" },
            { "tower_rooms", "" },
            { "hero_type", "" },
            //{ "hero_end_stats", "" }, //value = Json list ???
            { "hero_end_equipment", "" }, //value = Json list ???
            { "run_outcome_type", "" },
            { "run_outcome", "" },
            { "total_rooms", 0 },
            { "total_rooms_success", 0 },
            { "total_coins_earned", 0 },
            { "total_coins_spent", 0 }
        };
    public Dictionary<string, object> _run_ended { get { return run_ended; } set { run_ended = value; } }

    //player completes a room:
    private Dictionary<string, object> room_ended = new Dictionary<string, object> {
            { "run_id", "" },
            { "tower_id", "" },
            { "room_start_balance", "" },
            { "room_end_balance", "" },
            { "room_action", "" },
            { "room_outcome", "" },
            { "room_type", "" },
            { "obstacle_id", "" },
            { "obstacle_quantity", "" },
            { "coins_spent", 0 },
            { "coins_earnt", 0 }
        };
    public Dictionary<string, object> _room_ended { get { return room_ended; } set { room_ended = value; } }

    //player upgrades equipment, hero or tower:
    private Dictionary<string, object> item_upgrade = new Dictionary<string, object> {
            { "commodity_id", "" },
            { "commodity_type", "" },
            { "coins_spent", 0 },
            { "start_level", 0 },
            { "end_level", 0 }
        };
    public Dictionary<string, object> _item_upgrade { get { return item_upgrade; } set { item_upgrade = value; } }

    #region Functions:
    public Dictionary<string, object> SetDataAndReturnObj(string objID, Dictionary<string, object> data)
    {
        Dictionary<string, object> auxObjData;

        switch (objID)
        {
            case "loading_step":
                auxObjData = loading_step;
                break;
            case "ftue_step":
                auxObjData = ftue_step;
                break;
            case "app_open":
                auxObjData = app_open;
                break;
            case "privacy_policy_game":
                auxObjData = privacy_policy_game;
                break;
            case "commodity_transaction":
                auxObjData = commodity_transaction;
                break;
            case "run_started":
                auxObjData = run_started;
                break;
            case "run_ended":
                auxObjData = run_ended;
                break;
            case "room_ended":
                auxObjData = room_ended;
                break;
            case "item_upgrade":
                auxObjData = item_upgrade;
                break;
            default:
                auxObjData = null;
                break;
        }
        foreach (KeyValuePair<string, object> elemento in data)
        {
            if(auxObjData.ContainsKey(elemento.Key))
            {
                auxObjData[elemento.Key] = elemento.Value;
            }
        }

        return auxObjData;
    }
    #endregion
}