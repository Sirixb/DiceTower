using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    public interface IActivityResultUIControlBase
    {
        void ShowResult(ActivityResultInfo activityResult, Action onContinue);
        void HideResults();
    }

    public abstract class ActivityResultUIControlBase<T> : MonoBehaviour, IActivityResultUIControlBase where T : ActivityResultInfo
    {
        void IActivityResultUIControlBase.ShowResult(ActivityResultInfo info, Action onContinue)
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