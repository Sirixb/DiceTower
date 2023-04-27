using PixelCrushers.DialogueSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTower
{
    public enum ScreenCategory
    {
        Home,
        Gameplay
    }

    public abstract class GameScreenBase
    {
        public abstract void OnScreenEnter();
        public abstract void OnScreenExit();
    }

    public class ScreenManager : MonoBehaviour
    {
        [Serializable]
        private class ScreenInfo 
        {
            public GameObject Obj;
            public ScreenCategory Screen;
        }

        [SerializeField] private int _startFromIndex;

        [SerializeField] private GameObject _currentScreen;
        [SerializeField] private List<ScreenInfo> _screenList;

        private void Awake()
        {
            GoTo(_screenList[_startFromIndex].Screen);
        }

        public void GoTo(ScreenCategory screen)
        {
            UnloadPrevScreen();
             
            if(_screenList.Count > 0 && _screenList.Exists(x => x.Screen == screen))
            {
                var target = _screenList.First(x => x.Screen == screen);

                target.Obj.SetActive(true);

                _currentScreen = target.Obj;
            }
            else 
            {
                Debug.LogError("This screen has't been implemented");
            }
        }

        private void UnloadPrevScreen()
        {
            if (_currentScreen)
            {
                _currentScreen.SetActive(false);
            }
        }

    }
}
