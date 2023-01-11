using Sirenix.OdinInspector;
using UnityEngine;

namespace Timba.Database
{
    /// <summary>
    /// Represents a character in the Characters Database. Contains the attributes common to all instances
    /// of the character and all the necessary information to create an instance
    /// </summary>
    [CreateAssetMenu(fileName = "PartDefinition", menuName = "Timba/Database/Part Definition")]
    public class PartDefinition : Definition
    {
        public static new string FOLDER_NAME = "Parts";

        public PartType partType;
        
        [PreviewField(100)]
        public Sprite icon;
        [PreviewField(100)]
        public GameObject gameplayPrefab;

        [Space(10), BoxGroup("Stats")]
        public int bravery, fitness, temper, wit, charisma;

        public int GetSpecificStat(Stats _stats) {
	        switch (_stats) {
		        case Stats.Bravery: return bravery;
		        case Stats.Fitness: return fitness;
		        case Stats.Temper: return temper;
		        case Stats.Wit: return wit;
		        case Stats.Charisma: return charisma;
		        default:
			        Debug.LogWarningFormat("Doesn't exist stat {0}", _stats);
			        return default;
	        }
        }
    }
}