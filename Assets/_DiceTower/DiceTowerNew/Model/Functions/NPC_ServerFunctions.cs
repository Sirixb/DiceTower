using System;
using System.Collections.Generic;

namespace DiceTowerNew
{
    // [NPC_ServerFunctions] This partial class is used to contains every server function related to the NPC minigame
    public partial class ServerFunctions
    {
        /// <summary>Make a new NPCRoomData only with the conversation data</summary>
        private NPCRoomData MakeNPCRoomData() 
        {
            return new NPCRoomData(_db.GetRandomNPCConversation(), _db.GetPlayerData().Hero.Hero);
        }

        public S2C_ReqNPCMinigame SendNPCPlayerDecision(C2S_ReqNPCPlayerDecision msg)
        {
            var npcRoomData = _db.GetCurrentRoomData() as NPCRoomData;
            var playerRunData = _db.GetPlayerRunData();
            var currencyData = _db.GetCurrency();
            int? coinsLost = null;

            var randomMinigameData = msg.Decision is NPCDecision.Challenge ? _db.GetRandomMinigame() : null;
            npcRoomData.RegisterPlayerDecision(msg.Decision, randomMinigameData);

            RewardInfo rewardInfo = null;
            switch (msg.Decision)
            {
                // Get a random equipment reward if the NPC decides to help the player
                case NPCDecision.Help:
                    rewardInfo = GetRandomReward();
                    npcRoomData.RegisterReward(rewardInfo);
                    playerRunData.RewardsObtained.Add(rewardInfo);

                    if (rewardInfo is CurrencyReward)
                    { 
                        currencyData[CurrencyType.CO] += (rewardInfo as CurrencyReward).Amount;
                    }
                    break;

                // Lose 2-4 CO if the NPC decides to hurt the player
                case NPCDecision.Hurt:
                    var hurtValue = new Random().Next(2, 4);
                    currencyData[CurrencyType.CO] -= hurtValue;
                    coinsLost = hurtValue;
                    break;

                // Set the bet if the NPC decides to challenge the player
                case NPCDecision.Challenge:
                    playerRunData.Bet = new Bet() { InitialBet = 3 };

                    // Consume bet coins
                    currencyData[CurrencyType.CO] = currencyData[CurrencyType.CO] - playerRunData.Bet.InitialBet;
                    break;

                // Do nothing if the NPC decides to do nothing (the minigame will handle the rewards)
                case NPCDecision.None or NPCDecision.Leave:
                    break;
            }

            // Check if tha player is bankrupt after the make the initial bet
            npcRoomData.IsBankrupt = currencyData[CurrencyType.CO] < 0;

            _db.WriteCurrency(CurrencyType.CO, Math.Clamp(currencyData[CurrencyType.CO], 0, int.MaxValue));
            _db.WriteCurrentRoomData(npcRoomData);
            _db.WritePlayerRunData(playerRunData);

            return new S2C_ReqNPCMinigame() 
            { 
                Success = ErrorCode.Success ,
                MinigameData = randomMinigameData,
                RewardInfo = rewardInfo,
                IsBankrupt = npcRoomData.IsBankrupt,
                CoinsLost = coinsLost
            };
        }

        public S2C_ReqRoomResult SendNPCRoomActivityResult()
        {
            var npcRoomData = _db.GetCurrentRoomData() as NPCRoomData;
            var playerRunData = _db.GetPlayerRunData();
            var currencyData = _db.GetCurrency();

            return new S2C_ReqRoomResult()
            {
                Success = ErrorCode.Success,
                ResultInfo = new NPCRoomResult()
                {
                    MinigameResult = npcRoomData.MinigameData?.Result,
                    ActivityResultType = !npcRoomData.IsBankrupt ? ActivityResultType.PlayerVictory : ActivityResultType.PlayerLose,
                    CoinsPurse = currencyData[CurrencyType.CO],
				    CurrentLife = playerRunData.Life,
				    CoinsUpdated = currencyData[CurrencyType.CO] - playerRunData.RoomStartingCoins, // Get the real coins updated
                    PlayerMaxLife = playerRunData.RoomStartingLife,
                    RoomStartingCoins = playerRunData.RoomStartingCoins,
				    Bet = playerRunData.Bet,
                    Rewards = npcRoomData.RewardInfo is not null ? new RewardInfo[] { npcRoomData.RewardInfo } : null,
                    IsBankrupt = npcRoomData.IsBankrupt
                }
            };
        }

        /// <summary> Handles the Rock-Paper-Scissor request. </summary>
        /// <param name="_playerSelection">The selection of the player.</param>
        /// <param name="_playerTowerProgress">The <see cref="PlayerTowerProgress"/> object.</param>
        /// <returns>A <see cref="RPSResponse"/> object with the request result, the minigame result and the rewards if exists.</returns>
        public S2C_ReqMinigameRPS SendMinigameRPSRequest(C2S_ReqMinigameRPSPlayerDecision msg)
        {
            var playerRunData = _db.GetPlayerRunData();
            var currencyData = _db.GetCurrency();
            var currentRoom = _db.GetCurrentRoomData() as NPCRoomData;
            var currentMinigame = currentRoom.MinigameData as RockPaperScissorData;

            var rpcTypes = (RockPaperScissorType[])Enum.GetValues(typeof(RockPaperScissorType));
            var random = new Random();
            var randomType = rpcTypes[random.Next(0, rpcTypes.Length)];
            var minigameResult = DetermineWinner();
            int? coinsLost = null;

            // Register into the progress the minigame result to use it in analitics in a future
            currentRoom.MinigameData.SetResult(minigameResult);
            currentMinigame.SetPlayerDecision(msg.Decision);
            currentMinigame.SetResult(minigameResult);

            var earnedCoins = 0;
            switch (minigameResult)
            {
                case MinigameResult.Win:
                    earnedCoins = playerRunData.Bet.GetBet;
                    var randomReward = GetRandomReward();

                    // If the random reward is currency, get the same quantity bet
                    if (randomReward is CurrencyReward)
                    {
                        earnedCoins += playerRunData.Bet.GetBet;
                    }
                    else
                    {
                        if (randomReward is EquipmentReward)
                        {
                            var equipment = randomReward as EquipmentReward;

                            UnityEngine.Debug.Log("Unlocks equipment!");
                            _db.WriteUnlockedEquipment(equipment.Type, equipment.Value);
                        }
                    }
                    currentMinigame.SetRewards(new RewardInfo[] { randomReward });
                    currentRoom.RegisterReward(randomReward);
                    playerRunData.RewardsObtained.Add(randomReward);
                    break;

                case MinigameResult.Tie:
                    earnedCoins += 1;
                    var rewardTied = new CurrencyReward() { Amount = earnedCoins };
                    currentRoom.RegisterReward(rewardTied);
                    playerRunData.RewardsObtained.Add(rewardTied);

                    break;

                case MinigameResult.Lose or MinigameResult.Indeterminated or _:
                    coinsLost = playerRunData.Bet.GetBet;
                    break;
            };

            // Get back the bet coins and add the earned ones
            currencyData[CurrencyType.CO] += earnedCoins;

            // Save every currency, player and room data modification
            _db.WriteCurrency(CurrencyType.CO, currencyData[CurrencyType.CO]);
            _db.WritePlayerRunData(playerRunData);
            _db.WriteCurrentRoomData(currentRoom);

            // Return the RPS response with the request result, the minigame result and the rewards if exists
            return (new S2C_ReqMinigameRPS()
            {
                Success = ErrorCode.Success,
                MinigameResult = minigameResult,
                PlayerResultType = currentMinigame.Decision,
                NPCResultType = randomType,
                Rewards = currentMinigame.Rewards,
                CoinsLost = coinsLost,
            });

            #region RPSRequest - Internal

            // Determine the winner of the RPS according the value of the NPC and the value of the Player
            MinigameResult DetermineWinner()
            { 
                return msg.Decision == randomType
                    ? MinigameResult.Tie  // If the value is equal than npc, tie.
                    : (msg.Decision, randomType) switch
                    {
                        // If the value of the player and enemy is one of these, win. 
                        (RockPaperScissorType.rock, RockPaperScissorType.scissor) or
                            (RockPaperScissorType.scissor, RockPaperScissorType.paper) or
                            (RockPaperScissorType.paper, RockPaperScissorType.rock)
                            => MinigameResult.Win,

                        // If the values is not determined up, lose.
                        _ => MinigameResult.Lose,
                    };
            }

            #endregion RPSRequest - Internal
        }
    }
}
