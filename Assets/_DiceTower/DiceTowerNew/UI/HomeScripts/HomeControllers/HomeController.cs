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


        public void GoToUpgradeScreen()
        {
            OnScreenSelected(1);
        }

        private void OnScreenSelected(int index)
        {
            var selectedScreen = _screens[index];
            
            if (_currentScreen != selectedScreen)
            {
                Debug.Log(index);
                AudioManager.PlaySound(Consts.IDs.Audio.UIClip.SwapScreen);

                _currentScreen?.OnScreenExit();
                _currentScreen = selectedScreen;
                _currentScreen?.OnScreenEnter();
            }
        }

        public override void OnInit()
        {
            //PlayerPrefs.SetInt("Keys", 100);
            PlayerPrefs.SetInt("Dungeon", 0);
            // This should be home menu.
            AudioManager.PlayMusic(Consts.IDs.Audio.MusicClip.M_DailyMenu);
            //AudioManager.PlaySound(Consts.IDs.Audio.SFXClip.SFX_VFX_GoldenAura_01);  //Fix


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
            //AudioManager.PlaySound(Consts.IDs.Audio.VoClip.);

            ScreenManager.GoTo(ScreenCategory.Gameplay, NetSender);
        }

        public void _TowerSelection() // This Method is called from the editor
        {
            
            AudioManager.PlaySound(Consts.IDs.Audio.UIClip.Homepage_PlayButton);
            AudioManager.PlayMusic(Consts.IDs.Audio.MusicClip.M_BattleMenu);

            ScreenManager.GoTo(ScreenCategory.TowerSelection, NetSender);
        }

        public void _GoToUpgrade()// This Method is called from the editor
        {
            ScreenManager.GoTo(ScreenCategory.Upgrade, NetSender);
        }

        public void _Back()
        {
            ScreenManager.GoTo(ScreenCategory.Home, NetSender);
            AudioManager.PlayMusic(Consts.IDs.Audio.MusicClip.M_DailyMenu);

        }

        public override void OnExit()
        {

        }
    }
}