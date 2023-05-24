using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DiceTowerNew
{
    public static class Utils
    {
        public static AbstractEnum GetEquipmentValue(EquipmentType type, int index)
        {
            var value = default(AbstractEnum);

            switch (type)
            {
                case EquipmentType.Sword:
                    value = (SwordEquipment)index;
                    break;
                case EquipmentType.Helmet:
                    value = (HelmetEquipment)index;
                    break;
                case EquipmentType.Armor:
                    value = (ArmorEquipment)index;
                    break;
                case EquipmentType.Gloves:
                    value = (GlovesEquipment)index;
                    break;
                case EquipmentType.Belt:
                    value = (BeltEquipment)index;
                    break;
                case EquipmentType.Boots:
                    value = (BootsEquipment)index;
                    break;
            }

            return value;
        }
    }
}
