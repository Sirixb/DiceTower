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
