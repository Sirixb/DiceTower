using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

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

        // 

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
        Arms,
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

    // This values could be either posive or negative and will be added to the player original values
    // named as these below.
    public struct EquipmentEnhancements 
    {
        public int Life { get; set; }
        public int Intuition { get; set; }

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
                { BodyPart.Arms, defaultEquipment },
                { BodyPart.Hands, defaultEquipment },
                { BodyPart.Legs, defaultEquipment },
                { BodyPart.Feets, defaultEquipment},
            };
        }

        public void SetEquipment<T>(BodyPart bodyPart, EquipmentType type, int level)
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

        public EquipmentEnhancements GetEnhancements()
        {
            Debug.LogError("TODO");
            return default;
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
