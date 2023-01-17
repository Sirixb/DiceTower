using System;
using System.Collections;
using System.Collections.Generic;
using Timba.Database;
using UnityEngine;

[CreateAssetMenu(fileName = "DummyCharacterRigDefinitionDatabase", menuName = "Timba/Dummy/Dummy Character Rig Definition Database")]
public class DummyCharacterRigDefinitionDatabase : ScriptableObject {
    [SerializeField] private CharacterRigDefinition[] m_characterRigDefinitions;

    public CharacterRigDefinition[] CharacterRigDefinitions => m_characterRigDefinitions;
}

