using DiceTower;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DiceTowerNew
{
    // this has to be in a dll
    public class ServerFunctions
    {
        public static object RollDices(C2S_DiceRoll msg)
        {
            var diceResponse = new S2C_DiceRoll();

            var random = new Random();

            for (int i = 0; i < msg.DiceCount; i++)
            {
                var enhancements = GetEnhancements(msg.Equipment.GetEquipment(i));

                var dieValue = enhancements.DieValues[random.Next(0, 6)];

                diceResponse.Dice.Add(new Die() 
                {
                    DieValue = dieValue, 
                    IsCritic = 0 > random.Next(0, 100),
                    Status = enhancements.Status
                    
                });
            }
            diceResponse.Success = ErrorCode.Success;

            return diceResponse;
        }

        // This function contains design data.
        private static EquipmentEnhancements GetEnhancements(Equipment equipment)
        {
            switch (equipment.EquipmentType)
            {
                case EquipmentType.Default:
                    return new EquipmentEnhancements() 
                    {
                        DieValues = { 1, 2, 3, 4, 5, 6 },
                        Life = 0,
                        Intuition = 0,
                        Status = Status.None
                    };
                case EquipmentType.PoisonusHelmet:
                    return new EquipmentEnhancements()
                    {
                        DieValues = { -1, 2, 0, 4, -5, 8 },
                        Life = 0,
                        Intuition = 0,
                        Status = Status.Poison
                    };
                default:
                    return null;
            }
        }
    }
}
