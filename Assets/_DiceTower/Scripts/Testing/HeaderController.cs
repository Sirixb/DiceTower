using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeaderController : MonoBehaviour
{
    public GameObject LifeContainer, KeysContainer;

    public void ShowLife()
    {
        KeysContainer.SetActive(false);
        LifeContainer.SetActive(true);
    }

    public void ShowKeys()
    {
        KeysContainer.SetActive(true);
        LifeContainer.SetActive(false);
    }
}
