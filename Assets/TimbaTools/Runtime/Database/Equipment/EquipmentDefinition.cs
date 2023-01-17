using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEditor;
using UnityEngine;

namespace Timba.Database
{
	[CreateAssetMenu(fileName = "EquipmentDefinition", menuName = "Timba/Database/Equipment Definition")]
	public class EquipmentDefinition : ItemDefinition
	{
		public string[] validSlotTags;

	
	}
}