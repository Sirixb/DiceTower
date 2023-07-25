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
        public static string CombatMusic { get; set; } // Delete this plz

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
                            CombatMusic = Consts.IDs.Audio.MusicClip.M_Combat;
                            break;
                        case 1:
                            CombatMusic = Consts.IDs.Audio.MusicClip.M_Combat_Tower2;
                            break;
                        case 2:
                            CombatMusic = Consts.IDs.Audio.MusicClip.M_Combat_Tower3;
                            break;
                        default:
                            CombatMusic = Consts.IDs.Audio.MusicClip.M_Combat;
                            break;
                    }

                    AudioManager.PlayMusic(CombatMusic);

                    PlayerPrefs.SetInt("Dungeon", towerId);
                };
            }
        }
    }
}