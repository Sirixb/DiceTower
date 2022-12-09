using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Events;
using UnityEngine.ResourceManagement.AsyncOperations;

public class AssetsManager : MonoBehaviour, IService
{
    public static AssetsManager Instance = null;

    private Dictionary<string, AsyncOperationHandle<GameObject>> _addressableDictionary;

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


        _addressableDictionary = new Dictionary<string, AsyncOperationHandle<GameObject>>();
    }


    public GameObject LoadPrefab(string objectID)
    {
        if (!_addressableDictionary.ContainsKey(objectID))
        {
            _addressableDictionary.Add(objectID, Addressables.LoadAssetAsync<GameObject>(objectID));
        }

        _addressableDictionary[objectID].WaitForCompletion();
        if (_addressableDictionary[objectID].Status == AsyncOperationStatus.Succeeded)
        {
            return _addressableDictionary[objectID].Result;
        }

        return null;
    }

    // public T LoadPrefab<T>(string objectID) where T : MonoBehaviour
    // {
    //     if (!_addressableDictionary.ContainsKey(objectID))
    //     {
    //         _addressableDictionary.Add(objectID, Addressables.LoadAssetAsync<MonoBehaviour>(objectID));
    //     }
    //
    //     _addressableDictionary[objectID].WaitForCompletion();
    //     if (_addressableDictionary[objectID].Status == AsyncOperationStatus.Succeeded)
    //     {
    //         return (T)_addressableDictionary[objectID].Result;
    //     }
    //
    //     return null;
    // }

    // public void LoadPrefabAddresableAsync<T>(string objectID, Action<T> callback) where T : MonoBehaviour
    // {
    //     StartCoroutine(LoadPrefabAddresableAsyncC(objectID, callback));
    // }
    //
    // private IEnumerator LoadPrefabAddresableAsyncC<T>(string objectID, Action<T> callback) where T : MonoBehaviour
    // {
    //     if (!_addressableDictionary.ContainsKey(objectID))
    //     {
    //         _addressableDictionary.Add(objectID, Addressables.LoadAssetAsync<MonoBehaviour>(objectID));
    //     }
    //
    //     yield return _addressableDictionary[objectID];
    //
    //     if (_addressableDictionary[objectID].Status == AsyncOperationStatus.Succeeded)
    //     {
    //         callback.Invoke((T)_addressableDictionary[objectID].Result);
    //     }
    //
    //     callback(null);
    // }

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