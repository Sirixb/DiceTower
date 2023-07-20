using System;
using UnityEngine;

namespace DiceTowerNew
{
    /// <summary>[PlayerData] Class that contains the information store by the player in each decision</summary>
    [Serializable]
    public class NPCRoomData : IRoomBaseData
    {
        /// <summary>The decision taken by the player in the conversation </summary>
        public NPCDecision PlayerDecision { get; private set; }

        /// <summary> The title of the conversation. Tihs is used like an id to search in DialogueDatabase </summary>
        public ConversationData ConversationsModel { get; private set; }

        /// <summary>The minigames directly associated with tihs NPCData </summary>
        public MinigameData MinigameData { get; private set; }

        /// <summary>The reward obtained according the decision taken by the player in the conversation </summary>
        public RewardInfo RewardInfo { get; private set; }

        public HeroType HeroType { get; private set; }
        public bool IsBankrupt { get; set; }

        public NPCRoomData(ConversationData conversationsModel, HeroType heroType)
        {
            ConversationsModel = conversationsModel;
            HeroType = heroType;
        }
        
        /// <summary>
        /// Register the decision taken by the player in the conversation and the minigame data if the decision is ChallengeNPC
        /// </summary>
        /// <param name="playerDecision">The decision taken by the player in the conversation</param>
        /// <param name="minigameData">The minigame data if the decision is ChallengeNPC</param>
        public void RegisterPlayerDecision(NPCDecision playerDecision, MinigameData minigameData = null)
        {
            PlayerDecision = playerDecision;

            if (PlayerDecision is NPCDecision.Challenge)
            { 
                MinigameData = minigameData;
            }
        }

        /// <summary>
        /// Register the reward obtained according the decision taken by the player in the conversation
        /// </summary>
        /// <param name="rewardInfo"></param>
        public void RegisterReward(RewardInfo rewardInfo)
        {
            RewardInfo = rewardInfo;
        }
    }

    [Serializable]
    public class NPCRoomResult : ActivityResult
    {
        public MinigameResult? MinigameResult{ get; set; }
        public int RoomStartingCoins { get; set; }
        public int CoinsPurse { get; set; }
        public int CoinsUpdated { get; set; }
        public int CurrentLife { get; set; }
        public int PlayerMaxLife { get; set; }
        public bool IsBankrupt { get; set; }
        public Bet Bet { get; set; }
    }
    
    /// <summary> [TitleData] Class that contains all info about the minigames of DiceTower </summary>
    [Serializable]
    public class NPCRoomTitleData
    {
        public ConversationData[] conversationModels;
        public MinigameData[] minigameDatas;
    }

    /// <summary>  Contains the necessaries conversation variables in each dialogue route </summary>
    [Serializable]
    public class ConversationData
    {
        public string Title { get; private set; }
        public string ExtraID { get; private set; }
        public NPCType NPCType { get; private set; }

        public string TitleID => $"{Title}_{ExtraID}";

        public ConversationData(string title, string extraID, NPCType npcType)
        {
            Title = title;
            ExtraID = extraID;
            NPCType = npcType;
        }
    }

    /// <summary> Contains the basic and the specific data information about one minigame </summary>
    [Serializable]
    public abstract class MinigameData
    {
        public abstract MinigameType MinigameType { get; }
        public abstract string MinigameName { get; }
        public RewardInfo[] Rewards { get; private set; }
        public MinigameResult Result { get; private set; }

        public void SetRewards(RewardInfo[] rewards)
        {
            Rewards = rewards;
        }
        
        public void SetResult(MinigameResult result)
        {
            Result = result;
        }
    }

    #region Minigames Models

    [Serializable]
    public class RockPaperScissorData : MinigameData
    {
        public override MinigameType MinigameType => MinigameType.RockPaperScissor;
        public override string MinigameName => "Rock, Paper & Scissor";

        public RockPaperScissorType Decision { get; private set; }

        public void SetPlayerDecision(RockPaperScissorType decision)
        {
            Decision = decision;
        }
    }

    [Serializable]
    public class TheStrawWarriorsData : MinigameData
    {
        public override MinigameType MinigameType => MinigameType.TheStrawWarriors;
        public override string MinigameName => "The Straw Warriors";

        public byte bombWarriors = 1;
        public WarriorsGrid warriorsGrid;
        public WarriorsDefeatedPrizeModel[] warriorsDefeatedPrizeModels;
    }

    #endregion Minigames Datas

    #region Models
    
    [Serializable]
    public class WarriorsDefeatedPrizeModel
    {
        public byte defeatRequiredQuantity;
        public int coinsPrize;
    }
    #endregion Models

    #region Structs
    [Serializable]
    public struct WarriorsGrid
    {
        public byte widthCount, heightCount;

        public byte WarriorsCount() => (byte)(widthCount * heightCount);
        public void SetWarriorsGrid(Vector2 _dimension)
        {
            // Set the X axies the dimensioon that could be minimum 2 and the Y axies could be 1 as normally
            widthCount = (byte)(_dimension.x >= 2 ? _dimension.x : 2);
            heightCount = (byte)(_dimension.y >= 1 ? _dimension.y : 1);
        }
    }
    #endregion Structs
}
