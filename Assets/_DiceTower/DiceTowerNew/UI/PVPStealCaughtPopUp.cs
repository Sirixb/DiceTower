using Doozy.Runtime.UIManager.Components;
using Doozy.Runtime.UIManager.Containers;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew
{
    public class PVPStealCaughtPopUp : MonoBehaviour, IPopUp
    {
        [field: SerializeField] public UIContainer UIContainer { get; private set; }
        [field: SerializeField] public Image BlackPanel { get; private set; }

        [SerializeField] protected UIButton _caughtAcceptButton;

        public void Show()
        {
            _caughtAcceptButton?.onClickEvent.RemoveAllListeners();
            _caughtAcceptButton?.onClickEvent.AddListener(() => (this as IPopUp)?.Hide());

            (this as IPopUp)?.Show();
        }
    }
}
