using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    public class TowerListUIControl : MonoBehaviour
    {
        [SerializeField] private TowerUI[] _towersButtons;

        public void Init(Action<int> callback)
        {
            for (int i = 0; i < _towersButtons.Length; i++)
            {
                var index = i;

                var towerUI = _towersButtons[i];

                towerUI.Init(null);

                int towerId = i;
                towerUI.OnClick = () =>
                {
                    callback(index);
                    switch (towerId)
                    {
                        case 0:
                            AudioManager.PlayMusic(Consts.IDs.Audio.MusicClip.M_Combat);
                            break;
                        case 1:
                            AudioManager.PlayMusic(Consts.IDs.Audio.MusicClip.M_Combat_Tower2);
                            break;
                        case 2:
                            AudioManager.PlayMusic(Consts.IDs.Audio.MusicClip.M_Combat_Tower3);
                            break;
                        default:
                            AudioManager.PlayMusic(Consts.IDs.Audio.MusicClip.M_Combat);
                            break;
                    }
                    PlayerPrefs.SetInt("Dungeon", towerId);
                };
            }
        }
    }
}