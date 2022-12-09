using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Doozy;
using Doozy.Runtime.Nody;
using UnityEngine.Serialization;

public class GameplayUIHandler : MonoBehaviour, IService
{
    [SerializeField] private FlowController flowController;

    public void ShowView(string node)
    {
        flowController.SetActiveNodeByName(node);
    }

    public bool IsReady()
    {
        return true;
    }
}