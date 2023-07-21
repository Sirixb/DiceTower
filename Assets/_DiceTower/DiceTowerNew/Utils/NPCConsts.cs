using System.Linq;

namespace DiceTowerNew
{
    /// <summary>Contains all the constants used in Dice Tower.</summary>
    public partial class Consts
    {
        public partial class IDs
        {
            public partial class NPC 
            {
                public partial class LUAVariables
                {
                    public const string IsPausingOnTriggerChallenge = "IsPausingOnTriggerChallenge";
                }

                public partial class DialoguesEntriesOnChallenge
                {
                    public static int GetDialogueEntryID(NPCType NPCType, MinigameResult minigameResult, int extraID) 
                    {
                        var npcDialogues = NPCType switch
                        {
                            NPCType.Monk => (NPC_Dialogues)new Monk_Dialogues(),
                            NPCType.Princess => new Monk_Dialogues(),
                            NPCType.None or _ => null,
                        };

                        var dialogueEntry = npcDialogues?.GetDialogueEntry(extraID);

                        return minigameResult switch
                        {
                            MinigameResult.Win => dialogueEntry?.OnWinDecisionID ?? -1,
                            MinigameResult.Tie => dialogueEntry?.OnTieDecisionID ?? -1,
                            MinigameResult.Lose => dialogueEntry?.OnLoseDecisionID ?? -1,
                            MinigameResult.Indeterminated or _ => -1,
                        };
                    }

                    public class Monk_Dialogues : NPC_Dialogues
                    {
                        public Monk_Dialogues()
                        {
                            _dialogues = new DialogueEntryResultIDs[]
                            {
                                new DialogueEntryResultIDs(1, 30, -1, 31),
                                new DialogueEntryResultIDs(2, 15, -1, 16),
                            };
                        }
                    }

                    public abstract class NPC_Dialogues
                    {
                        protected DialogueEntryResultIDs[] _dialogues;

                        public DialogueEntryResultIDs GetDialogueEntry(int id)
                        {
                            return _dialogues?.FirstOrDefault(x => x.ExtraID == id);
                        }
                    }


                    public class DialogueEntryResultIDs
                    {
                        public readonly int ExtraID;
                        public readonly int OnWinDecisionID;
                        public readonly int OnTieDecisionID;
                        public readonly int OnLoseDecisionID;

                        public DialogueEntryResultIDs(int extraID, int onWinDecisionID, int onTieDecisionID, int onLoseDecisionID)
                        {
                            ExtraID = extraID;
                            OnWinDecisionID = onWinDecisionID;
                            OnTieDecisionID = onTieDecisionID;
                            OnLoseDecisionID = onLoseDecisionID;
                        }
                    }
                }
            }
        }
    }
}
