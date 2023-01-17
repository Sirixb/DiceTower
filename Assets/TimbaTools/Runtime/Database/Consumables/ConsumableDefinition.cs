using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEditor;
using UnityEngine;

namespace Timba.Database
{
	[CreateAssetMenu(fileName = "ConsumableDefinition", menuName = "Timba/Database/Consumable Definition")]
	public class ConsumableDefinition : ItemDefinition
	{
		[Header("Stats")]
		public int bravery, fitness, temper, wit, charisma;
	
	}
}