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
    }

    public abstract class ActivityResultUIControlBase<T> : MonoBehaviour, IActivityResultUIControlBase where T: ActivityResultInfo
    {
        void IActivityResultUIControlBase.ShowResult(ActivityResultInfo info, Action onContinue)
        {
            ShowResult(info as T, onContinue);
        }

        public abstract void ShowResult(T info, Action onContinue);
    }
}