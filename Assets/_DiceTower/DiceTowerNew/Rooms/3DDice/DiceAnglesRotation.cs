using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "DiceRotation", menuName = "ScriptableObjects/DiceAngleRotation", order = 1)]
public class DiceAnglesRotation : ScriptableObject
{
	public DiceFace[] faceDetector = new DiceFace[6];
}


[Serializable]
public class DiceFace 
{
	public string nameDice;
	public Vector3[] angles = new Vector3[6];
}