using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class BetUI : MonoBehaviour
{
    public event Action<bool> OnAcceptButtonPressed;

    public void Accept()
    {
        OnAcceptButtonPressed?.Invoke(true);
    }

    public void Reject()
    {
        OnAcceptButtonPressed?.Invoke(false);
    }
}