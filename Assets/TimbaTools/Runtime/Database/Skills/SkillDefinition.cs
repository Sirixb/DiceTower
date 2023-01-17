using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using Timba.Database;
using UnityEditor;
using UnityEngine;

namespace Timba.Database
{
	/// <summary>
	/// Represents a skill in the Skills Database. Contains the attributes common to all instances
	/// of the skill and all the necessary information to create an instance
	/// </summary>
	[CreateAssetMenu(fileName = "SkillDefinition", menuName = "Timba/Database/Skill Definition")]
	public class SkillDefinition : Definition
	{
		public static new string FOLDER_NAME = "Skills";
		public PartType partType;
	}
}