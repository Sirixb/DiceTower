using Doozy.Runtime.UIManager.Containers;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew
{
    public class BetIncreasedUIControl : MonoBehaviour, IPopUp
    {
        [field: SerializeField] public UIContainer UIContainer { get; private set; }
        [field: SerializeField] public Image BlackPanel { get; private set; }

        public void ShowTimeredPopUp()
        { 
            (this as IPopUp)?.Show();
            StartCoroutine(HIdeIncreasedView());

            IEnumerator HIdeIncreasedView()
            {
                yield return new WaitForSeconds(Consts.WaitToHideIncreaseBetScreen);
                (this as IPopUp)?.Hide(isTurningOnUIContainer: false);
            }
        }
    }
}