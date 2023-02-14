using System;
using _DiceTower.Scripts.DataClasses;
using TMPro;
using UnityEngine;

namespace _DiceTower.Scripts.GameplayScripts.GameplayUIScripts
{
    public class WeaponCardUI : MonoBehaviour
    {
        private Dice _dice;
        [SerializeField] private TMP_Text weaponName;
        [SerializeField] private TMP_Text[] diceValues;

        public event Action<Dice> OnCardSelected;
        /// <summary>
        /// Sets the given Dice object to the corresponding UI elements.
        /// </summary>
        /// <param name="dice">The Dice object to be set.</param>
        public void Set(Dice dice)
        {
            _dice = dice;
            weaponName.text = dice.id;

            for (int i = 0; i < dice.values.Length; i++)
            {
                diceValues[i].text = dice.values[i].ToString();
            }
        }
        /// <summary>
        /// Invokes the OnCardSelected event with the current Dice object.
        /// </summary>
        public void SelectWeapon()
        {
            OnCardSelected?.Invoke(_dice);
        }
    }
}