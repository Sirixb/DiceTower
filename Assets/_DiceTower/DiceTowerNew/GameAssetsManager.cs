using DiceTower;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace DiceTowerNew
{
    // An wrapper class to work ease the work with asset bundles or any other type of asset.

    // Don't destroy on load
    public class GameAssetsManager
    {
        public GameAssetsManager()
        {
            _addressableContainerDictionary = new Dictionary<string, AsyncOperationHandle<ScriptableObject>>();
            _addressableDictionary = new Dictionary<string, AsyncOperationHandle<GameObject>>();
        }

        private Dictionary<string, AsyncOperationHandle<GameObject>> _addressableDictionary;
        private Dictionary<string, AsyncOperationHandle<ScriptableObject>> _addressableContainerDictionary;

        /// <summary>
        /// Loads a prefab with the given object ID.
        /// </summary>
        /// <param name="objectID">The object ID of the prefab to be loaded.</param>
        /// <typeparam name="T">The type of MonoBehaviour of the prefab.</typeparam>
        /// <returns>Returns a prefab of type T.</returns>
        public T LoadPrefab<T>(string objectID) where T : MonoBehaviour
        {
            if (!_addressableDictionary.ContainsKey(objectID))
            {
                _addressableDictionary.Add(objectID, Addressables.LoadAssetAsync<GameObject>(objectID));
            }

            _addressableDictionary[objectID].WaitForCompletion();
            if (_addressableDictionary[objectID].Status == AsyncOperationStatus.Succeeded)
            {
                return _addressableDictionary[objectID].Result.GetComponent<T>();
            }

            return null;
        }

        /// <summary>
        /// Loads a prefab with the given object ID.
        /// </summary>
        /// <param name="objectID">The object ID of the prefab to be loaded.</param>
        /// <typeparam name="T">The type of MonoBehaviour of the prefab.</typeparam>
        /// <returns>Returns a prefab of type T.</returns>
        public MonoBehaviour LoadPrefab(Type type, string objectID)
        {
            if (!_addressableDictionary.ContainsKey(objectID))
            {
                _addressableDictionary.Add(objectID, Addressables.LoadAssetAsync<GameObject>(objectID));
            }

            _addressableDictionary[objectID].WaitForCompletion();
            if (_addressableDictionary[objectID].Status == AsyncOperationStatus.Succeeded)
            {
                return _addressableDictionary[objectID].Result.GetComponent(type) as MonoBehaviour;
            }

            return null;
        }

        /// <summary>
        /// Loads a Sprite from the given container and ID.
        /// </summary>
        /// <param name="container">The object ID of the container.</param>
        /// <param name="spriteID">The sprite ID.</param>
        /// <param name="showError">If true an error will be logged if the sprite is not found.</param>
        /// <returns>Returns a Sprite.</returns>
        public Sprite LoadSprite(string container, string spriteID, bool showError = true)
        {
            SpriteContainer spriteContainer = LoadContainer<SpriteContainer>(container);
            if (spriteContainer == null)
            {
                if (showError)
                {
                    Debug.LogError($"There is no sprite container with this name {container}");
                }

                return null;
            }

            return spriteContainer.GetSprite(spriteID);

            //spriteContainer.CreateDictionary();
            //if (spriteContainer.SpriteDictionary.ContainsKey(spriteID))
            //{
            //    return spriteContainer.SpriteDictionary[spriteID];
            //}
            //else
            //{
            //    if (showError)
            //    {
            //        Debug.LogError($"There is no sprite with this id {spriteID}");
            //    }
            //}


            //return null;
        }

        public string LoadTextFile(string name)
        {
            var file = Addressables.LoadAssetAsync<TextAsset>(name).WaitForCompletion();

            return file.text;
        }

        /// <summary>
        /// Loads a container with the given object ID.
        /// </summary>
        /// <param name="objectID">The object ID of the container.</param>
        /// <typeparam name="T">The type of ScriptableObject of the container.</typeparam>
        /// <returns>Returns a container of type T.</returns>
        public T LoadContainer<T>(string objectID) where T : ScriptableObject
        {
            if (!_addressableContainerDictionary.ContainsKey(objectID))
            {
                _addressableContainerDictionary.Add(objectID, Addressables.LoadAssetAsync<ScriptableObject>(objectID));
            }

            _addressableContainerDictionary[objectID].WaitForCompletion();
            if (_addressableContainerDictionary[objectID].Status == AsyncOperationStatus.Succeeded)
            {
                return (T)_addressableContainerDictionary[objectID].Result;
            }

            return null;
        }
        /// <summary>
        /// Releases the asset associated with the given object ID.
        /// </summary>
        /// <param name="objectID">The object ID of the asset to be released.</param>
        public void Release(string objectID)
        {
            if (_addressableDictionary.ContainsKey(objectID))
            {
                Addressables.Release(_addressableDictionary[objectID]);
                _addressableDictionary.Remove(objectID);
            }
        }
        /// <summary>
        /// Checks if the service is ready to be used.
        /// </summary>
        /// <returns>Returns true.</returns>
        public bool IsReady()
        {
            return true;
        }


    }
}
