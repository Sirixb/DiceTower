using _DiceTower.Scripts.DataClasses.SharedModels;
using _DiceTower.Scripts.GameplayScripts;
using Doozy.Runtime.UIManager.Components;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static _DiceTower.Scripts.DataClasses.MinigameDatabase;
using static _DiceTower.Scripts.DataClasses.MinigameDatabase.MinigameData;


public class the_straw_warriors_Controller : MonoBehaviour
{
    [SerializeField] private the_straw_warriorsUI m_the_straw_warriorsUI;
    private the_straw_warriorsModel The_Straw_WarriorsModel;
    
    public bool[] warriors;
    public int burst;
    public UIButton[] OptionButton;
    public void Update()
    {
      
        for (int i = 0; i < warriors.Length; i++)
        {
            OptionButton[i].onClickEvent.AddListener(Burst);
           
        }
    }

    public void Warriors()
    {
       
        burst = Random.Range(0, 9);
        if (warriors[burst] == true)
        {          
                Debug.Log("f");   
        }
        else Debug.Log("g");
    }

    public void Burst()
    {
       
            warriors[1] = true;
        
        //warriors[OptionButton.Length] = true;
        
    }
   
}
