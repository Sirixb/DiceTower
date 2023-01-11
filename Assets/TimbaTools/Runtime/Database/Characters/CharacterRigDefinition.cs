using System;
using System.Linq;
using UnityEngine;

namespace Timba.Database
{
    [CreateAssetMenu(fileName = "CharacterRigDefinition", menuName = "Timba/Database/Character Rig Definition")]
    public class CharacterRigDefinition : Definition
    {
        public static string FOLDER_NAME = "CharacterRigs";
        public Proportions proportions;
        public Gender gender;
        public GameObject prefab;

        public Skin[] skins;

        public PartDefinition GetPart(PartType partType, Species species)
        {
            return skins.First(x => x.species == species).parts[(int) partType];
        }

        public Sprite GetBackground(Species _species) {
            return skins.First(x => x.species == _species).background;
        }
    }

    [Serializable]
    public class Skin
    {
        public Species species;
        public Sprite background;
        public PartDefinition[] parts;
    }
}