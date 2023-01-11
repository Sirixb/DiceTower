using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEditor;
using UnityEngine;

namespace Timba.Database
{
	[CreateAssetMenu(fileName = "ItemDefinition", menuName = "Timba/Database/Item Definition")]
	public class ItemDefinition : Definition
	{
		public static string FOLDER_NAME = "Items";
		
		[PreviewField(100), HorizontalGroup("Prefabs/Row1"), BoxGroup("Prefabs"), LabelWidth(-50)]
		public Sprite icon;
		[PreviewField(100), HorizontalGroup("Prefabs/Row1"), BoxGroup("Prefabs")]
		public GameObject gameplayPrefab;
		public Dictionary<string, GameObject> prefabs;

		public int maximumStack = 1;
		public bool IsStackable => maximumStack > 1;

		[Header("Class specific info")]
		public ItemType itemType;
		
		/*
		[FoldoutGroup("Sounds"), PropertyOrder(99)] 
		public AudioClip equippedSound;
		[FoldoutGroup("Sounds"), PropertyOrder(99)] 
		public AudioClip usedSound;
		[FoldoutGroup("Sounds"), PropertyOrder(99)] 
		public AudioClip movedSound;
		[FoldoutGroup("Sounds"), PropertyOrder(99)] 
		public AudioClip droppedSound;

		/// if this is set to false, default sounds won't be used and no sound will be played
		[FoldoutGroup("Sounds"), PropertyOrder(99)]
		public bool UseDefaultSoundsIfNull = true;
		*/
		
		public GameObject GetPrefab(string tag)
		{
			if (!prefabs.ContainsKey(tag))
			{
				Debug.LogErrorFormat("Item Definition {0} with id {1} doesnt have a prefab with tag {2}", displayName,
					definitionId, tag);
			}

			return prefabs[tag];
		}
	}
}