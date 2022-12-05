using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class DiceRoomController : MonoBehaviour
{
    public event Action OnVictory;
    public event Action OnDefeated;
    
    
    protected virtual void SetRoom()
    {
        
    }
    
    protected virtual void Victory()
    {
        
    }
    protected virtual void Defeated()
    {
        
    }
}
