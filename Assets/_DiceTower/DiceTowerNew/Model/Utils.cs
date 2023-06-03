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

        public static Enum GetEquipmentEnum(EquipmentType type)
        {
            var value = default(Enum);

            switch (type)
            {
                case EquipmentType.Sword:
                    value = default(SwordEquipment);
                    break;
                case EquipmentType.Helmet:
                    value = default(HelmetEquipment);
                    break;
                case EquipmentType.Armor:
                    value = default(ArmorEquipment);
                    break;
                case EquipmentType.Gloves:
                    value = default(GlovesEquipment);
                    break;
                case EquipmentType.Belt:
                    value = default(BeltEquipment);
                    break;
                case EquipmentType.Boots:
                    value = default(BootsEquipment);
                    break;
            }

            return value;
        }

        public static string GetEquipmentIconName(EquipmentType equipmentType, AbstractEnum value)
        {
            return $"{equipmentType}_{value.Name}";
        }

        public static string GetEquipmentIconName(this Equipment equipment)
        {
            return GetEquipmentIconName(equipment.EquipmentType, equipment.EquipValue);
        }

        public static string GetEquipmentIconName(this EquipmentReward equipment)
        {
            return GetEquipmentIconName(equipment.Type, equipment.Value);
        }
    }
}
