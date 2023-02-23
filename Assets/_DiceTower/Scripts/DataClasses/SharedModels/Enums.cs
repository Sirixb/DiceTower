namespace _DiceTower.Scripts.DataClasses.SharedModels
{
    public enum RoomType
    {
        Combat,
        NPC,
        Trap,
        Treasure,
        Pvp,
        Boss
    }

    public enum ItemType { 
        None = 0,
        Weapon = 1,
        Armor = 2,
        Gloves = 3,
        Helmet = 4
    }

    public enum RewardType { 
        None = 0,
        Currency = 1,
        Item = 10
    }

    public enum NPCType
    {
        Princess,
        GodOfChance,
        Beggar,
        Assassin,
        Nerd
    }

    public enum NPCDecision { 
        None = 0,
        Leave = 1,
        HelpNPC = 2,
        HurtNPC = 3,
        ChallengeNPC = 4
    }

    public enum EnemyType
    {
        Normal,
        Special
    }

    #region Minigame
    public enum MinigameResult { 
        Indeterminated = 0, 
        Win = 1, 
        Tie = 2,
        Lose = 3 
    }

    public enum RockPaperScissorType {
        rock = 0,
        paper = 1,
        scissor = 2,
    }
   
    public enum TrapOptions
    {
        None,
        Trap,
        Reward,
    }
    #endregion
}