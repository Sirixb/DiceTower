using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CombatUI : MonoBehaviour
{
    public event Action OnRollDiceButton;

    public void RollDices()
    {
        OnRollDiceButton?.Invoke();
    }
}