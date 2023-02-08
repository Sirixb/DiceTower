using _DiceTower.Scripts.DataClasses;
using UnityEngine;

namespace _DiceTower.Scripts.GameplayScripts {
    /// <summary> Controller abstract class that contains all minigames main data of the minigame to play </summary>
    public abstract class MinigameController : MonoBehaviour {
        protected MinigameData m_minigameData;
        protected string m_name;

        /// <summary> Set the main data of the controller class to use in their sub-classes </summary>
        /// <param name="_minigameData"></param>
        public virtual void SetMinigame(MinigameData _minigameData) {
            m_name = _minigameData.minigameName;
            m_minigameData = _minigameData;
        }
    }
}