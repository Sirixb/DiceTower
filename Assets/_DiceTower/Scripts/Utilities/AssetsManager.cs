using System;
using System.Collections;
using System.Collections.Generic;
using _DiceTower.Scripts.DataClasses.DataScriptables;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Events;
using UnityEngine.ResourceManagement.AsyncOperations;

public class AssetsManager : MonoBehaviour, IService
{
    public static AssetsManager Instance = null;

    private Dictionary<string, AsyncOperationHandle<GameObject>> _addressableDictionary;
    private Dictionary<string, AsyncOperationHandle<ScriptableObject>> _addressableContainerDictionary;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }

        if (Instance != this)
        {
            Destroy(gameObject);
        }

        DontDestroyOnLoad(gameObject);


        _addressableContainerDictionary = new Dictionary<string, AsyncOperationHandle<ScriptableObject>>();
        _addressableDictionary = new Dictionary<string, AsyncOperationHandle<GameObject>>();
    }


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

        spriteContainer.CreateDictionary();
        if (spriteContainer.SpriteDictionary.ContainsKey(spriteID))
        {
            return spriteContainer.SpriteDictionary[spriteID];
        }
        else
        {
            if (showError)
            {
                Debug.LogError($"There is no sprite with this id {spriteID}");
            }
        }


        return null;
    }

    private T LoadContainer<T>(string objectID) where T : ScriptableObject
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

    public void Release(string objectID)
    {
        if (_addressableDictionary.ContainsKey(objectID))
        {
            Addressables.Release(_addressableDictionary[objectID]);
            _addressableDictionary.Remove(objectID);
        }
    }

    public bool IsReady()
    {
        return true;
    }
}