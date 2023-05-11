using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    public interface IActivityResultUIControlBase
    {
        void ShowResult(ActivityResult activityResult, Action onContinue);
        void HideResults();
    }

    public abstract class ActivityResultUIControlBase<T> : MonoBehaviour, IActivityResultUIControlBase where T : ActivityResult
    {
        void IActivityResultUIControlBase.ShowResult(ActivityResult info, Action onContinue)
        {
            ShowResult(info as T, onContinue);
        }

        void IActivityResultUIControlBase.HideResults()
        {
            HideResults();
        }

        public abstract void ShowResult(T info, Action onContinue);
        public virtual void HideResults() 
        {
            gameObject.SetActive(false);
        }
    }
}