using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DiceTowerNew
{
    public class EquipmentDataManager
    {
        // Equipment type by upgrade level
        private Dictionary<EquipmentType, List<Equipment>> _equipment;

        public EquipmentDataManager(string json)
        {
            // All this is placeholder, the json should be parsed instead.

            var defaultEquipment = new Equipment()
            {
                EquipmentType = EquipmentType.Default,
                Status = Status.None,
                Dices =
                {
                    new Die() { DieValue = 1, IsCritic = false, Status = Status.None },
                    new Die() { DieValue = 2, IsCritic = false, Status = Status.None },
                    new Die() { DieValue = 3, IsCritic = false, Status = Status.None },
                    new Die() { DieValue = 4, IsCritic = false, Status = Status.None },
                    new Die() { DieValue = 5, IsCritic = false, Status = Status.None },
                    new Die() { DieValue = 6, IsCritic = false, Status = Status.None },
                },
            };

            var poisonusHelmet = new Equipment()
            {
                EquipmentType = EquipmentType.Default,
                Status = Status.None,
                Dices =
                {
                    new Die() { DieValue = -1, IsCritic = false, Status = Status.None },
                    new Die() { DieValue = 2,  IsCritic = false, Status = Status.None },
                    new Die() { DieValue = 0,  IsCritic = false, Status = Status.None },
                    new Die() { DieValue = 4,  IsCritic = false, Status = Status.None },
                    new Die() { DieValue = -5, IsCritic = false, Status = Status.None },
                    new Die() { DieValue = 8,  IsCritic = false, Status = Status.None },
                },
            };

            _equipment = new Dictionary<EquipmentType, List<Equipment>>()
            {
                { EquipmentType.Default, new List<Equipment>() { defaultEquipment } },
                { EquipmentType.PoisonusHelmet, new List<Equipment>() { poisonusHelmet } }
            };
            //_equipment
        }

        public Equipment GetEquipment(EquipmentType type, int level)
        {
            if (_equipment.TryGetValue(type, out var equipmentList) && equipmentList != null && equipmentList.Count > level)
            {
                var equipment = equipmentList[level];
                equipment.Level = level;

                return equipment;
            }
            else
            {
                throw new Exception("Equipment not found");

                //return null;
            }
        }
    }
}
