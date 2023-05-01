using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DiceTowerNew
{
    [Serializable]
    public class PlayerData
    {
        public PlayerRunData RunData { get; set; }
    }

    public class PlayerRunData
    {
        public int Coins { get; set; }
        public int Life { get; set; }
        public int Intuition { get; set; }
        public PlayerEquipment Equipment { get; set; }
    }

    
    // this enum should be splited between body parts instead.
    public enum EquipmentType
    {
        Default,

        // Armor

        // Boots

        // Head
        PoisonusHelmet
        // 
    }

    public enum HeadEquipment 
    {
    
    }
    public enum FeetEquipment
    {

    }


    public enum BodyPart
    {
        Head,
        Shoulders,
        Hips,
        Hands,
        Legs,
        Feets
    }

    public struct Equipment
    {
        public EquipmentType EquipmentType { get; }
        public int Level { get; }

        public Equipment(EquipmentType type, int level)
        {
            EquipmentType = type;
            Level = level;
        }
    }

    public class EquipmentEnhancements 
    {
        public int Life { get; set; }
        public int Intuition { get; set; }
        public List<int> DieValues { get;  }
        public Status Status { get; set; } // The effect that contains this equipment

        public EquipmentEnhancements()
        {
            DieValues = new List<int>();
        }

    }

    public class PlayerEquipment
    {
        private Dictionary<BodyPart, Equipment> _bodyEquipment;

        public PlayerEquipment()
        {
            var defaultEquipment = new Equipment(type: EquipmentType.Default, level: 1);

            _bodyEquipment = new Dictionary<BodyPart, Equipment>()
            {
                { BodyPart.Head, defaultEquipment},
                { BodyPart.Shoulders, defaultEquipment },
                { BodyPart.Hips, defaultEquipment },
                { BodyPart.Hands, defaultEquipment },
                { BodyPart.Legs, defaultEquipment },
                { BodyPart.Feets, defaultEquipment},
            };
        }

        public void SetEquipment(BodyPart bodyPart, EquipmentType type, int level)
        {
            var equipment = new Equipment(type, level);

            if (!_bodyEquipment.ContainsKey(bodyPart))
            {
                _bodyEquipment.Add(bodyPart, equipment);
            }
            else
            {
                _bodyEquipment[bodyPart] = equipment;
            }
        }

        public void UpgradeEquipment(BodyPart bodyPart, int amount)
        {
            var equipment = _bodyEquipment[bodyPart];

            _bodyEquipment[bodyPart] = new Equipment(equipment.EquipmentType, equipment.Level + amount);
        }

        public Equipment GetEquipment(BodyPart bodyPart)
        {
            return _bodyEquipment[bodyPart];
        }

        public Equipment GetEquipment(int index)
        {
            return _bodyEquipment.Values.ElementAt(index);
        }
    }

    public class EnemyRuntimeData
    {
        private readonly EnemyBaseData _enemyBaseData;
        public EnemyBaseData EnemyBaseData => _enemyBaseData;

        public int CurrentLife { get; set; }

        public EnemyRuntimeData(EnemyBaseData enemyData)
        {
            _enemyBaseData = enemyData;

            CurrentLife = _enemyBaseData.Life;
        }
    }

    [Serializable]
    public class TowerData
    {
        public int RoomCount { get; set; }
        public string TowerNameID { get; set; } // localization

        public List<EnemyBaseData> Enemies { get; private set; }// contain enemies of diferent types.

        public TowerData()
        {
            Enemies = new List<EnemyBaseData>();
        }
    }


}
