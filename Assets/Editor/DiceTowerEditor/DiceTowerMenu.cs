using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace DiceTowerEditor
{
    public class DiceTowerMenu 
    {
        [MenuItem("DiceTower/Equipment Editor")]
        private static void DataEditor()
        {
            DiceTowerDataEditor.OnOpen();
        }       
    }
}
