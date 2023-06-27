using Doozy.Runtime.UIManager.Components;
using Doozy.Runtime.UIManager.Events;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DiceTowerNew
{
    public class HomeController : GameSystemBase
    {
        [SerializeField] private MainUI mainUI;
        [SerializeField] private HomeScreenControllerBase[] _screens;

        private HomeScreenControllerBase _currentScreen;
        [SerializeField] private List<UIToggle> _toggles;

        private void OnScreenSelected(int index)
        {
            var selectedScreen = _screens[index];
            
            if (_currentScreen != selectedScreen)
            {
                Debug.Log(index);
                AudioManager.PlaySound(Consts.IDs.Audio.SFXClip.GoblinAttack);

                _currentScreen?.OnScreenExit();
                _currentScreen = selectedScreen;
                _currentScreen?.OnScreenEnter();
            }
        }

        public override void OnInit()
        {
            for (int i = 0; i < _toggles.Count; i++)
            {
                _screens[i]?.OnInit(NetSender, AssetManager);

                _toggles[i].OnToggleOnCallback.Event.RemoveAllListeners();
                
                var index = i;

                _toggles[i].OnToggleOnCallback.Event.AddListener(() =>
                {

                    OnScreenSelected(index);
                });
            }
        }

        public void _Game() // This Method is called from the editor
        {
            var test_Remove = Utils.GetArray(Consts.IDs.Audio.VoClip.DragonBossAttack_001,
                                             Consts.IDs.Audio.VoClip.DragonBossAttack_002,
                                             Consts.IDs.Audio.VoClip.DragonBossAttack_003);

            //AudioManager.PlaySound(Consts.IDs.Audio.VoClip.);

            ScreenManager.GoTo(ScreenCategory.Gameplay);
        }

        public void _TowerSelection() // This Method is called from the editor
        {
            var test_Remove = Utils.GetArray(Consts.IDs.Audio.VoClip.DragonBossAttack_001, 
                                             Consts.IDs.Audio.VoClip.DragonBossAttack_002, 
                                             Consts.IDs.Audio.VoClip.DragonBossAttack_003);

            //AudioManager.PlaySound(Consts.IDs.Audio.VoClip.);

            ScreenManager.GoTo(ScreenCategory.TowerSelection);
        }

        public void _GoToUpgrade()// This Method is called from the editor
        {
            AudioManager.PlaySound(Consts.IDs.Audio.SFXClip.WarriorAttack);

            ScreenManager.GoTo(ScreenCategory.Upgrade);
        }

        public void _Back()
        {
            ScreenManager.GoTo(ScreenCategory.Home);
        }

        public override void OnExit()
        {

        }
    }
}