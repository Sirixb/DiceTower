using System;
using System.Collections.Generic;
using _DiceTower.Scripts.DataClasses;
using UnityEngine;

namespace _DiceTower.Scripts.GameplayScripts.GameplayUIScripts
{
    public class WeaponSelectionUI : MonoBehaviour
    {
        [SerializeField] private WeaponCardUI[] _weaponCard;
        public event Action<Dice> OnWeaponSelected;

        public void ShowWeaponCards(Dice[] dices)
        {
            for (int i = 0; i < _weaponCard.Length; i++)
            {
                if (i < dices.Length)
                {
                    _weaponCard[i].Set(dices[i]);
                    _weaponCard[i].OnCardSelected -= OnWeaponSelected;
                    _weaponCard[i].OnCardSelected += OnWeaponSelected;
                    _weaponCard[i].gameObject.SetActive(true);
                }
                else
                {
                    _weaponCard[i].gameObject.SetActive(false);
                }
            }
        }
    }
}