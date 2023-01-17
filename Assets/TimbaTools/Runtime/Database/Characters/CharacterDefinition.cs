using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Timba.Database
{
	/// <summary>
	/// Represents a character in the Characters Database. Contains the attributes common to all instances
	/// of the character and all the necessary information to create an instance
	/// </summary>
	[CreateAssetMenu(fileName = "CharacterDefinition", menuName = "Timba/Database/Character Definition")]
	public class CharacterDefinition : ItemDefinition
	{
		public static new string FOLDER_NAME = "Characters";

		public Tier characterTier;
		public CharacterRigDefinition characterRigDefinition;

		public Color32[] colors;

		public Species characterSpecie;

		/// <summary>
		///  The order is as in the enum PartType: head, chest, pelvis, leftArm, rightArm, leftLeg, rightLeg
		/// </summary>
		//[ListDrawerSettings(ShowIndexLabels = true, ListElementLabelName = "Species")]
		[Title("Part Types"), InfoBox("The order is as in the enum PartType: head, chest, pelvis, leftArm, rightArm, leftLeg, rightLeg")]
		[Space(10)]
		public Species[] dominant;
		public Species[] recessive;
		public Species[] weak;

		[Space(10)]
		public PartDefinition[] parts;

		public int bravery { get { return SummationSpecificStat(Stats.Bravery); } }
		public int fitness { get { return SummationSpecificStat(Stats.Fitness); } }
		public int temper { get { return SummationSpecificStat(Stats.Temper); } }
		public int wit { get { return SummationSpecificStat(Stats.Wit); } }
		public int charisma { get { return SummationSpecificStat(Stats.Charisma); } }

		private int SummationSpecificStat(Stats _stats) {
			int total = default;
			for (int i = 0; i < dominant.Length; i++) {
				total += parts[i].GetSpecificStat(_stats);
			}
			return total;
		}

		public void SetCharacterSpecie() {
			List<Species> allGens = new List<Species>();
			allGens.AddRange(dominant);
			allGens.AddRange(recessive);
			allGens.AddRange(weak);
			characterSpecie = allGens[UnityEngine.Random.Range(0, allGens.Count)];
		}

		/// <summary>
		/// Set the part definitions to this characterDefinition in runtime
		/// </summary>
		/// <param name="_dominantParts"></param>
		/// <param name="_recessiveParts"></param>
		/// <param name="_weakParts"></param>
		public void SetPartsDefinitions(Species[] _dominantParts = null, Species[] _recessiveParts = null, Species[] _weakParts = null){
			int partTypeLength = Enum.GetValues(typeof(PartType)).Length;
            if (_dominantParts != null && _dominantParts.Length == partTypeLength) {
	            dominant = new Species[partTypeLength];
				_dominantParts.CopyTo(dominant, 0);
			}
            else {
				Debug.LogWarning($"The dominant parts don't containt all part types.\nParts count: {partTypeLength}");
            }
			//====================================================================================================================
			
			if (_recessiveParts != null && _recessiveParts.Length == partTypeLength) {
				recessive = new Species[partTypeLength];
				_recessiveParts.CopyTo(recessive, 0);
			}
            else {
				Debug.LogWarning($"The recessive parts don't containt all part types.\nParts count: {partTypeLength}");
            }
			//====================================================================================================================

			if (_weakParts != null && _weakParts.Length == partTypeLength) {
				weak = new Species[partTypeLength];
				_weakParts.CopyTo(weak, 0);
			}
            else {
				Debug.LogWarning($"The weak parts don't containt all part types.\nParts count: {partTypeLength}");
            }
        }

		//TODO: move this to an editor script
		/*
#if UNITY_EDITOR
		[Button, GUIColor(0.4f, 0.8f, 0.8f)]
		public void UseDefaultParts()
		{
			DatabaseEditorSettings settings = AssetDatabase.LoadAssetAtPath<DatabaseEditorSettings>(
				AssetDatabase.GUIDToAssetPath(
					AssetDatabase.FindAssets("DatabaseEditorSettings")[0]));
			parts = settings.defaultCharacterParts.Clone() as PartDefinition[];
		}
#endif
*/
	}

	public enum Proportions
	{
		Giant, Bulky, Slim, Tiny
	}

	public enum Gender
	{
		Male, Female
	}
	public enum Stats
	{
		Bravery, Fitness, Temper, Wit, Charisma
	}
	public enum Tier
	{
		Common, Uncommon, Rare, Epic, Legendary
	}
}