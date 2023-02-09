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

    public enum NPCDecision
    {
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

    public enum TrapOptions
    {
        None = 0,
        Trap = 1,
        Reward = 2
    }
}