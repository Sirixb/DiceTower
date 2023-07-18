using DiceTower;
using DiceTower.Minigames;
using DiceTowerNew.Analytics;
using PixelCrushers.DialogueSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using static DiceTowerNew.Consts.IDs.Analytics;
using static PixelCrushers.DialogueSystem.DialogueSystemSaver;
using TransactionType = DiceTowerNew.Analytics.TransactionType;

namespace DiceTowerNew
{
    /// <summary>
    /// Room that contains an NPC character, which presents you with various dialogues 
    /// that will affect your progress in one way or another
    /// </summary>
    public class NPCRoomController : RoomBase<NPCRoomData, NPCRoomUI> 
    {
        private NPCController _npcInstance;
        private UICharacterController _heroInstance;
        private ClientMsgSender _clientSender;
        private GameAssetsManager _assetManager;
        private DialogueSystemController _dialogueSystemController;

        /// <summary>Data of the minigame used by the controller to set the necessaries to play </summary>
        public MinigameData MinigameData { get; private set; }

        /// <summary>Controller used to play the minigame according controller rules and parameters </summary>
        MinigameController MinigameController { get; set; }

        public NPCRoomController(ClientMsgSender clientSender, GameAssetsManager assetManager, DialogueSystemController dialogueSystemController, EventsNotifier eventsNotifier) : base(eventsNotifier)
        {
            _clientSender = clientSender;
            _assetManager = assetManager;
            _dialogueSystemController = dialogueSystemController;
        }

        protected override async void OnInitialized(PlayerRunData runData, NPCRoomData data)
        {
            Debug.Log("<color=cyan>NPC Room Initialized</color>");
            await Task.Yield();

            // Register the function to be used by the Conversation like a event (referenced into a asset not gameObject)
            Lua.RegisterFunction(
                nameof(RoomUI.OnTakeDecision),
                RoomUI,
                SymbolExtensions.GetMethodInfo(() => RoomUI.OnTakeDecision(0)));
            
            // Register the function to be used by the Conversation like a event (referenced into a asset not gameObject)
            Lua.RegisterFunction(
                nameof(RoomUI.OnSetGesture),
                RoomUI,
                SymbolExtensions.GetMethodInfo(() => RoomUI.OnSetGesture(false, 0)));

            // Spawn the NPC character
            RoomUI.Configure(data, _assetManager, _clientSender, PoolManager, _dialogueSystemController, OnTakeDecision);
            _npcInstance = RoomUI.SpawnNPC(data);
            _heroInstance = RoomUI.SpawnHero(data);

            // Start the conversation when the data is received
            var conversationTitle = RoomData.ConversationsModel.Title;
            RoomUI.ShowDialogueTitle(conversationTitle);

            // Wait to show the NPC dialogue (time used to visualize well the NPC)
            await Task.Delay((int)(Consts.WaitToShowNPCDialogue * 1000));

            DialogueManager.StartConversation(conversationTitle);
        }

        /// <summary>Make an action according the decision taked</summary>
        /// <param name="_npcDecisionValue"> This is Single value represents some NPCDecision </param>
        public void OnTakeDecision(double _npcDecisionValue) 
        {
            var decisions = (NPCDecision[])Enum.GetValues(typeof(NPCDecision));
            var npcDecision = decisions.FirstOrDefault(x => (int)x == _npcDecisionValue);

            if (npcDecision != default)
            {
                Debug.Log($"<color=magenta>Choose <b>{npcDecision}</b> decision</color>");

                // Make a request to process the NPC decision
                _clientSender.ReqNPCPlayerDecision(
                    npcDecision,
                    _npcResponse =>
                    {
                        if (_npcResponse.Success == ErrorCode.Success)
                        {
                            // If the result was sent early because the player lose, then show the result
                            if (_npcResponse.IsBankrupt)
                            {
                                // Subscribe a callback when the DialogueSystem is closed
                                DialogueManager.conversationController.OnClose += () =>
                                {
                                    CheckRoomActivityStatus();
                                };
                            }
                            else
                            { 
                                // Subscribe a callback when the DialogueSystem is closed
                                DialogueManager.conversationController.OnClose += () =>
                                {
                                    switch (npcDecision)
                                    {
                                        // Only show the results
                                        case NPCDecision.Leave:
                                            CheckRoomActivityStatus();
                                            break;

                                        // If the NPC decision is a help or hurt, then show an alert
                                        case NPCDecision.Help or NPCDecision.Hurt:
                                            // Show the alert with the reward info
                                            //if (_npcResponse.RewardInfo is not null)
                                            //{
                                            //    switch (_npcResponse.RewardInfo)
                                            //    {
                                            //        case CurrencyReward currencyReward:
                                            //            DialogueManager.ShowAlert($"<b>{(currencyReward.Amount > 0 ? "+" : "-")}{currencyReward.Amount}</b> coins", 3);
                                            //            break;

                                            //        case EquipmentReward equipmentReward:
                                            //            DialogueManager.ShowAlert(equipmentReward.Name, 3);
                                            //            break;

                                            //        default:
                                            //            break;
                                            //    }
                                            //}
                                            CheckRoomActivityStatus();
                                            break;

                                        // If the NPC decision is a challenge, then show the minigame
                                        case NPCDecision.Challenge:
                                            // Send the analytics to inform that the player has spent coins with the bet.
                                            _clientSender.ReqPlayerRunData(
                                                _msg =>
                                                {
                                                    var auxQuantity = _msg.RunData.Bet.GetBet;
                                                    var auxStartKeyBalance = _msg.RunData.RoomStartingCoins;

                                                    // Send the analytics to inform that the player has spent coins with the bet.
                                                    PlayfabAnalytics._instance.UpdateCommodity(
                                                        CommodityID.Coin,
                                                        TransactionType.Spend,
                                                        auxQuantity,
                                                        ("room_initial_bet", "Coins spend for initial bet"),
                                                        startBalance: auxStartKeyBalance);
                                                });


                                            MinigameData = _npcResponse.MinigameData;
                                            MinigameController = RoomUI.SearchMinigame(MinigameData.MinigameType);

                                            MinigameController?.Configure(
                                                _assetManager, 
                                                _clientSender, 
                                                _minigameResult =>
                                                {
                                                    CheckRoomActivityStatus();
                                                },
                                                null);

                                            MinigameController.SetMinigame(MinigameData);
                                            RoomUI.ShowMinigame(MinigameData.MinigameType);

                                            StartMinigame();
                                            break;

                                        case NPCDecision.None or _:
                                            break;
                                    }
                                };
                            }
                        }
                        else
                        {
                            Debug.LogWarning(_npcResponse.ErrorMessage);
                        }
                    });
            }

            else
            { 
                Debug.LogWarning($"<color=red>Couldn't get the {nameof(NPCDecision)} enum of value {_npcDecisionValue}");
            }
        }

        /// <summary> Funtion used to start the minigame </summary>
        private async void StartMinigame(Dictionary<string, object> _roomVariables = null)
        {
            MinigameController?.SetRoomVaribles(_roomVariables);
            MinigameController?.SetActiveView(true);

            await Task.Yield();
            MinigameController?.PlayMinigame();
        }

        private void CheckRoomActivityStatus()
        {
            _clientSender.ReqNPCRoomActivityResult(msg =>
            {
                if (msg.ResultInfo.ActivityResultType is not ActivityResultType.None and not ActivityResultType.InProccess)
                {
                    var npcRoomResult = msg.ResultInfo as NPCRoomResult;
                    if (msg.ResultInfo.ActivityResultType is ActivityResultType.PlayerVictory || npcRoomResult?.MinigameResult is not null and MinigameResult.Win or MinigameResult.Tie)
                    {
                        var equipmentsReward = msg.ResultInfo.Rewards
                            ?.Where(x => x is EquipmentReward)
                            ?.Select(x => x as EquipmentReward)
                            ?.ToArray();

                        var coinsReward = msg.ResultInfo.Rewards
                            ?.Where(x => x is CurrencyReward)
                            ?.Select(x => x as CurrencyReward)
                            ?.ToArray();

                        var isTransactioStacking = true;

                        // If there is an equipment reward, it will send the analytics
                        if (equipmentsReward is not null and { Length: >= 1 } && equipmentsReward.Any(x => x.WasUnlockedRecently))
                        {
                            _clientSender.ReqUnlockedEquipments(req =>
                            {
                                isTransactioStacking = false;

                                var auxQuantity = equipmentsReward.Where(x => x.WasUnlockedRecently).Count();
                                var auxEndKeyBalance = req.UnlockedEquipment.Length;

                                // Send the analytics
                                PlayfabAnalytics._instance.UpdateCommodity(
                                    CommodityID.Equipment,
                                    TransactionType.Receive,
                                    auxQuantity,
							        ("room_reward_equipment", "Equipment won once a room was completed"),
                                    endBalance: auxEndKeyBalance);
                            });
                        }

                        // If threre is a coin reward, it will send the analytics
                        if (coinsReward is not null and { Length: >= 1 })
                        {
                            _clientSender.ReqPlayerRunData(req =>
                            {
                                var auxQuantity = coinsReward.Sum(x => x.Amount);
                                var auxStartKeyBalance = req.RunData.RoomStartingCoins;

                                // Send the analytics
                                PlayfabAnalytics._instance.UpdateCommodity(
                                    CommodityID.Coin,
                                    TransactionType.Receive,
                                    auxQuantity,
							        ("room_reward_coins", "Coins won once a room was completed"),
                                    isTransactioStacking,
                                    startBalance: auxStartKeyBalance);
                            });
                        }
                    }

                    OnRoomActivityFinished.Invoke(msg.ResultInfo);
                }
            });
        }


        protected override void OnClosed()
        {
            Lua.UnregisterFunction(nameof(RoomUI.OnTakeDecision));
            Lua.UnregisterFunction(nameof(RoomUI.OnSetGesture));
        }
    }
}