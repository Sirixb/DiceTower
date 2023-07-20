using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DiceTowerNew {
	public enum ErrorCode
	{
		Fail,
		Success
	}

	// S2C = "Server to client"
	public class S2C_ResponseBase
	{
		public ErrorCode Success { get; set; }
		public string ErrorMessage { get; set; } = null;
	}

	[Serializable]
	public class S2C_ReqDiceRoll : S2C_ResponseBase
	{
		public (Die, Effect)[] Dice { get; set; }
		public SetType Set { get; set; }
		public Equipment3D[] DicesInfo { get; set; }
		public Equipment[] Equipment { get; set; }
		public EnemyBaseData[] Enemies { get; set; }
		public CombatBaseData CombatBaseData { get; set; }
		public bool IsFirstRoll { get; set; }
		public List<int> WeaknessAdventageValue { get; set; }
		public int discountDiceIndex { get; set; }
		public int mergeDiceIndex {get; set;}
    }

    [Serializable]
	public class S2C_ReqCurrentRunEquipment : S2C_ResponseBase
    {
		public List<Equipment> equipment;
    }

	[Serializable]
	public class S2C_ReqTower : S2C_ResponseBase
	{
		/// <summary>Rooms per row, sequential, index 0 is the first row</summary>
		public TowerInfo TowerInfo { get; set; }
		public FloorInfo FloorInfo { get; set; }

		public S2C_ReqTower()
		{
		}
	}

	[Serializable]
	public class S2C_ReqPairsComparison : S2C_ResponseBase
	{
		public PairCompareResult[] Results { get; protected set; }
        public int PlayerLife { get; set; }
        public EnemyBaseData[] EnemiesDiceAntThreshold { get; set; }

		// A deserializer might need this
		protected S2C_ReqPairsComparison() { }

		public S2C_ReqPairsComparison(int arraySize)
		{
			if (arraySize > 0)
			{
				Results = new PairCompareResult[arraySize];
			}
		}
	}

	[Serializable]
	public class S2C_ReqGeneratedRoom : S2C_ResponseBase
	{
		public IRoomBaseData Room { get; set; }
	}
	
	[Serializable]
	public class S2C_ReqPVPBet : S2C_ResponseBase
	{
		public bool IsBet { get; set; }
		public Bet Bet { get; set; }
	}
	
	[Serializable]
	public class S2C_ReqTowerNextFloor : S2C_ResponseBase
	{
		public int FloorIndex { get; set; }

		public bool IsTowerComplete { get; set; }
	}

	[Serializable]
	public class S2C_ReqCurrency : S2C_ResponseBase
	{
		public Dictionary<CurrencyType, int> Currency { get; set; }
		public int Life { get; set; }
	}

	[Serializable]
	public class S2C_ReqRewards : S2C_ResponseBase
	{
		public List<RewardInfo> Rewards { get; set; }

		public S2C_ReqRewards()
		{
			Rewards = new List<RewardInfo>();
		}
	}

	[Serializable]
	public class S2C_PlayerData : S2C_ResponseBase
	{
		public PlayerData Data { get; set; }
	}

	[Serializable]
	public class S2C_PlayerRunData : S2C_ResponseBase
	{
		public PlayerRunData RunData { get; set; }
	}

	[Serializable]
	public class S2C_RunSummary : S2C_ResponseBase
	{
		public RunResult Result { get; set; }
	}

	[Serializable]
	public class S2C_ReqRoomResult : S2C_ResponseBase
	{
		public ActivityResult ResultInfo { get; set; }
	}

	[Serializable]
	public class S2C_ReqUnlockedEquipments : S2C_ResponseBase
	{
		public Equipment[] UnlockedEquipment { get; set; }
		public Dictionary<EquipmentType, int> AllEquipmentCount { get; set; }

		public S2C_ReqUnlockedEquipments()
		{
			AllEquipmentCount = new Dictionary<EquipmentType, int>();
		}
	}

    [Serializable]
    public class S2C_ReqUpgradeEquipment : S2C_ResponseBase
    {
        public EquipmentUpgradeCost Cost { get; set; }
        public int InitialLevel { get; set; }
        public int CurrenLevel { get; set; }

    }

    [Serializable]
	public class S2C_ReqEquipmentCost : S2C_ResponseBase
	{
		public EquipmentType EquipmentType { get; set; }
		public AbstractEnum Value { get; set; }
		public EquipmentUpgradeCost Cost { get; set; }
		public int PlayerCoins { get; set; }
	}
   
	[Serializable]
	public class S2C_ReqEquipment : S2C_ResponseBase
	{
		public EquipmentReward EquipmentReward{get;set;}
		public Equipment CurrentEquipment{get;set;}
		public List<Equipment> CurrentPlayerEquipment{get;set;}
		
		public S2C_ReqEquipment()
		{
			CurrentPlayerEquipment = new List<Equipment>();
		}
	}
	
	[Serializable]
	public class S2C_ReqPVPStealRollDie : S2C_ResponseBase
	{
		public PVPStealResultType StealResultType { get; set; }
		public int DieValue { get; set; }
		public int AmountStolen { get; set; }
		public HumanEnemyData NemesisData { get; set; }
		public PlayerRunData RunData { get; set; }
		
		public Equipment Equipment{ get; private set; }
		
		public S2C_ReqPVPStealRollDie()
		{
			Equipment = new Equipment();
			Equipment.Dices = new Die[]
			{
				new Die(){DieValue = 1},
				new Die(){DieValue = 2},
				new Die(){DieValue = 3},
				new Die(){DieValue = 4},
				new Die(){DieValue = 5},
				new Die(){DieValue = 6}
			};
		}
		
	}

	[Serializable]
	public class S2C_ReqDoubleBet : S2C_ResponseBase
	{
		public Bet Bet { get; set; }
		public EnemyBaseData[] Enemies { get; set; }
	}
	
	[Serializable]
	public class S2C_ReqNPCMinigame : S2C_ResponseBase
	{
		public MinigameData MinigameData { get; set; }
		public RewardInfo RewardInfo { get; set; }
		public bool IsBankrupt{ get; set; }
		public int? CoinsLost { get; set; }
	}

	[Serializable]
	public class S2C_ReqNPCChallengeBet : S2C_ResponseBase
	{
		public Bet Bet { get; set; }
	}

    [Serializable]
    public class S2C_ReqMinigameRPS : S2C_ResponseBase
    {
        public RockPaperScissorType PlayerResultType { get; set; }
        public RockPaperScissorType NPCResultType { get; set; }
        public MinigameResult MinigameResult { get; set; }
        public RewardInfo[] Rewards { get; set; }
		public int? CoinsLost { get; set; }
    }

    [Serializable]
    public class S2C_ReqRandomReward : S2C_ResponseBase
    {
		public RewardInfo Reward { get; set; }
    }

    [Serializable]
    public class S2C_ReqTreasureWheelPieces : S2C_ResponseBase
    {
		public WheelPieceData[] Pieces { get; set; }
	}

    [Serializable]
    public class S2C_ReqAbortRoom : S2C_ResponseBase
    {
        public bool WasSuccessfullyAborted { get; set; }
    }

    [Serializable]
    public class S2C_ReqGameLaunchData : S2C_ResponseBase
    {
		public bool IsFTUE { get; set; }
		public FTUEData FTUEData { get; set; }

	}
}