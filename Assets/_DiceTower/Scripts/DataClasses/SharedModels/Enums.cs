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

    public enum NPCType
    {
        Princess,
        GodOfChance,
        Beggar,
        Assassin,
        Nerd
    }

    public enum NPCDecision { 
        Leave = 0,
        HelpNPC = 1,
        HurtNPC = 2,
        ChallengeNPC = 3
    }

    public enum EnemyType
    {
        Normal,
        Special
    }
    
}