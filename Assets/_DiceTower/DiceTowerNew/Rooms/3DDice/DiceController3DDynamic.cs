using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DiceTowerNew
{
    //--[Obsolete]
    public partial class DiceController3D : MonoBehaviour
    {
        private (Die, Effect)[] _diceNumbers;

        public void RollDiceDynamic(int dicesCount, (Die, Effect)[] diceNumber)
        {
            requiredDice = dicesCount;
            _diceNumbers = diceNumber;

            IsDiceRolling = true;
            CreateDiceDynamic();
            SimulatePhysics();
        }

        private void CreateDiceDynamic()
        {
            //for (int i = 0; i < requiredDice; i++)
            //{
            //    Rotation diceRotation = Instantiate(dicePrefab, spawn[i].position, Quaternion.identity).GetComponent<Rotation>();
            //    var dynamicFace = diceRotation.GetComponent<DiceDynamicFace>();

            //    dynamicFace.SetIncognito();

            //    diceRotation.name += (i + 1).ToString();
            //    dices.Add(diceRotation);
            //}
        }
    }
}