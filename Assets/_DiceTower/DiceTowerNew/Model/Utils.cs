using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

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

        public static Color32 GetDieEffectColor(Effect effect)
        {
            switch (effect)
            {
                case Effect.None:
                    return Color.white;
                case Effect.Poison:
                    return new Color32(40, 158, 13, 255);
                case Effect.Electricity:
                    return new Color32(16 + 60, 34 + 60, 122 + 60, 255);
                case Effect.Curse:
                    return new Color32(97, 38, 200, 255);
                case Effect.Ice:
                    return new Color32(38, 145, 200, 255);
                case Effect.Fire:
                    return new Color32(200, 38, 28, 255);

            }

            return Color.black;
        }

        public static string[] GetCombinedAudioClips(params string[] clips)
        {
            return clips;
        }
    }
}
