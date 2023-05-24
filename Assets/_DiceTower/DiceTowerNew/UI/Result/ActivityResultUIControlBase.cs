using Doozy.Runtime.UIManager.Containers;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew {
    public interface IActivityResultUIControlBase
    {
        void ShowResult(GameAssetsManager assetManager, ActivityResult activityResult, Action onContinue);
        void HideResults();
    }

    public abstract class ActivityResultUIControlBase<T> : MonoBehaviour, IActivityResultUIControlBase, IPopUp
        where T : ActivityResult
    {
        [field: SerializeField] public UIContainer UIContainer { get; private set; }
        [field: SerializeField] public Image BlackPanel { get; private set; }
        [field: SerializeField] public GameAssetsManager AssetManager { get; private set; }
        
        void IActivityResultUIControlBase.ShowResult(GameAssetsManager assetManager, ActivityResult info, Action onContinue)
        {
            AssetManager = assetManager;
            ShowResult(assetManager, info as T, onContinue);
        }

        void IActivityResultUIControlBase.HideResults()
        {
            HideResults();
        }

        public virtual void ShowResult(GameAssetsManager assetManager, T info, Action onContinue) 
        {
            AssetManager = assetManager;

            ShowResult(info, onContinue);
        }

        protected virtual void ShowResult(T info, Action onContinue)
        {
            (this as IPopUp).Show();
        }


        public virtual void HideResults() 
        {
            (this as IPopUp).Hide();
        }
    }
}