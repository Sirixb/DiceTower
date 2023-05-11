using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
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
            public GameSystemBase Obj;
            public ScreenCategory Screen;
        }

        [SerializeField] private int _startFromIndex;

        [SerializeField] private GameSystemBase _currentScreen;
        [SerializeField] private List<ScreenInfo> _screenList;

        private Action<ScreenCategory> _onBeforeChange;

        public void Init(Action<ScreenCategory> onBeforeScreenChanged)
        {
            _onBeforeChange = onBeforeScreenChanged;

            for (int i = 0; i < _screenList.Count; i++)
            {
                _screenList[i].Obj.gameObject.SetActive(false);
            }
        }

        public void GoTo(ScreenCategory screen)
        {
            UnloadPrevScreen();
             
            if(_screenList.Count > 0 && _screenList.Exists(x => x.Screen == screen))
            {
                var target = _screenList.First(x => x.Screen == screen);
                _onBeforeChange?.Invoke(target.Screen);
                
                target.Obj.gameObject.SetActive(true);
                target.Obj.OnInit();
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
                _currentScreen.OnExit();
                _currentScreen.gameObject.SetActive(false);
            }
        }

    }
}
