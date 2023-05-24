using Doozy.Runtime.UIManager.Components;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTower.Minigames.TSW {
    public class TSWWarriorOption : MonoBehaviour {
        [field: SerializeField] public Image OptionImage { get; private set; }
        [field: SerializeField] public UIButton OptionButton { get; private set; }
    }
}
