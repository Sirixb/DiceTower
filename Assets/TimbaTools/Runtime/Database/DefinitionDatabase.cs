using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Timba.Database
{
    [CreateAssetMenu(fileName = "DefinitionDatabase", menuName = "Timba/Database/Definition Database")]
    public class DefinitionDatabase : ScriptableObject, IService
    {
        public DefinitionTable<CharacterRigDefinition> rigs;
        public DefinitionTable<CharacterDefinition> characters;
        public DefinitionTable<PartDefinition> parts;
        public DefinitionTable<SkillDefinition> skills;

        private bool isReady = false;
        public GameObject gameObject { get; }

        public bool IsReady()
        {
            return isReady;
        }
/*
        private IEnumerator Start()
        {
            
            AsyncOperationHandle<IList<CharacterRigDefinition>> handle = Addressables.LoadAssetsAsync<CharacterRigDefinition>("Databases/CharacterRigs",
                obj =>
                {
                    //Gets called for every loaded asset
                    Debug.Log(obj.name);
                });
            AsyncOperationHandle<IList<CharacterRigDefinition>> handle = Addressables.LoadAssetsAsync<CharacterRigDefinition>("Databases/CharacterRigs",
                obj =>
                {
                    //Gets called for every loaded asset
                    Debug.Log(obj.name);
                });
            AsyncOperationHandle<IList<CharacterRigDefinition>> handle = Addressables.LoadAssetsAsync<CharacterRigDefinition>("Databases/CharacterRigs",
                obj =>
                {
                    //Gets called for every loaded asset
                    Debug.Log(obj.name);
                });
            AsyncOperationHandle<IList<CharacterRigDefinition>> handle = Addressables.LoadAssetsAsync<CharacterRigDefinition>("Databases/CharacterRigs",
                obj =>
                {
                    //Gets called for every loaded asset
                    Debug.Log(obj.name);
                });

            //if the handle is done, the yield return will still wait a frame, but we can skip that with an IsDone check
            if(!handle.IsDone)
                yield return handle;

            if (handle.Status == AsyncOperationStatus.Succeeded)
            {
                rigs.Definitions = handle.Result.ToList();
            }

            isReady = true;
        }
    */
    }
}
