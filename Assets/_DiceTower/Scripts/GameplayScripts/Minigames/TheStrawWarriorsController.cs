using _DiceTower.Scripts.DataClasses.SharedModels;
using _DiceTower.Scripts.GameplayScripts;
using _DiceTower.Scripts.GameplayScripts.GameplayUIScripts;
using _DiceTower.Scripts.GameplayScripts.Minigames;
using Doozy.Runtime.UIManager.Components;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static _DiceTower.Scripts.DataClasses.MinigameDatabase;
using static _DiceTower.Scripts.DataClasses.MinigameDatabase.MinigameData;
using static _DiceTower.Scripts.GameplayScripts.GameplayUIScripts.TheStrawWarriorsUI;
using Random = UnityEngine.Random;

namespace _DiceTower.Scripts.GameplayScripts
{
    public class TheStrawWarriorsController : MinigameController
    {
        [SerializeField] private TheStrawWarriorsUI m_the_straw_warriorsUI;
        private TheStrawWarriorsModel The_Straw_WarriorsModel;

        public int burst;
        private List<PlayerOption> m_selecterWarriors;
        public override MinigameType MinigameType => MinigameType.TheStrawWarriors;

        protected override string MinigameUIView => "TheStrawWarriors";

        private void Awake()
        {
            m_selecterWarriors = new List<PlayerOption>();
        }
        /// <summary>
        /// Initializes the minigame with a given <paramref name="_minigameData"/>
        /// </summary>
        /// <param name="_minigameData">the minigame's data</param>
        public override void SetMinigame(MinigameData _minigameData)
        {
            base.SetMinigame(_minigameData);

            The_Straw_WarriorsModel = _minigameData.The_straw_warriorsModel;
            m_the_straw_warriorsUI.Config(m_assetManager, CheckStrawWarrior, ConfirmStrawWarriorsSelection);

            #region SetMinigame - Internal
            void CheckStrawWarrior(int index)
            {
                var playerOption = m_the_straw_warriorsUI.GetPlayerOption(index);
                if (playerOption!=null)
                {
                    if (!m_selecterWarriors.Contains(playerOption))
                    {
                        m_selecterWarriors.Add(playerOption);
                        m_the_straw_warriorsUI.ChangeWarriorSprite(playerOption, true);
                        
                    }
                    else
                    {
                        m_selecterWarriors.Remove(playerOption);
                        m_the_straw_warriorsUI.ChangeWarriorSprite(playerOption, false);

                    }
                }

            }
            void ConfirmStrawWarriorsSelection() 
            {
                m_the_straw_warriorsUI.BurstWarriorSprite(m_selecterWarriors.ToArray());
            }
            #endregion SetMinigame - Internal
        }

        public void Warriors()
        {

            //burst = Random.Range(0, 9);
            /*  if (warriors[burst] == true)
              {
                  Debug.Log("f");
              }
              else Debug.Log("g");*/
        }

        public override void PlayMinigame() { }
    }
}
