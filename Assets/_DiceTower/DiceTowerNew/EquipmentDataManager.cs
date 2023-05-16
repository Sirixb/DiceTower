using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DiceTowerNew
{
    public class EquipmentDataManager
    {
        // Equipment type by upgrade level
        private Dictionary<EquipmentType, List<Equipment>> _equipments;

        public EquipmentDataManager(string json)
        {
            var helmets = new List<Equipment>()
            {
                new Equipment()
                {
                   EquipmentType = EquipmentType.Helmet,
                   EquipValue = HelmetEquipment.Default,
                   Effect = Effect.None,
                   Dices =
                   {
                       new Die() { DieValue = 1, IsCritic = false  },
                       new Die() { DieValue = 2, IsCritic = false  },
                       new Die() { DieValue = 3, IsCritic = false  },
                       new Die() { DieValue = 4, IsCritic = false  },
                       new Die() { DieValue = 5, IsCritic = false  },
                       new Die() { DieValue = 6, IsCritic = false  },
                   },
                },
                new Equipment()
                {
                   EquipmentType = EquipmentType.Helmet,
                   EquipValue = HelmetEquipment.Default,
                   Effect = Effect.None,
                   Dices =
                   {
                       new Die() { DieValue = -1, IsCritic = false  },
                       new Die() { DieValue = 2,  IsCritic = false  },
                       new Die() { DieValue = 0,  IsCritic = false  },
                       new Die() { DieValue = 4,  IsCritic = false  },
                       new Die() { DieValue = -5, IsCritic = false  },
                       new Die() { DieValue = 8,  IsCritic = false  },
                   },
                }
            };

            _equipments = new Dictionary<EquipmentType, List<Equipment>>()
            {
                { EquipmentType.Helmet, helmets },
            };
        }

        public Equipment GetEquipment(EquipmentType type, int level)
        {
            if (_equipments.TryGetValue(type, out var equipmentList) && equipmentList != null && equipmentList.Count > level)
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
