using PixelCrushers.DialogueSystem;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew
{
    /// <summary>
    /// This wrapper class keeps references intact if you switch between the 
    /// compiled assembly and source code versions of the original class.
    /// </summary>
    [AddComponentMenu("Pixel Crushers/Dialogue System/UI/Standard UI/Dialogue/Standard UI Response Button")]
    public class NPCUIResponseButton : PixelCrushers.DialogueSystem.Wrappers.StandardUIResponseButton
    {
        private RectTransform _labelRectTransform;

        public override void Awake()
        {
            base.Awake();
            _labelRectTransform = label.gameObject.GetComponent<RectTransform>();
        }

        /// <summary>
        /// Gets or sets the response text element.
        /// </summary>
        public override string text
        {
            get
            {
                return label.text;
            }
            set
            {
                label.text = UITools.StripRPGMakerCodes(value);
                UITools.SendTextChangeMessage(label);
                if (_labelRectTransform is not null)
                { 
                    LayoutRebuilder.ForceRebuildLayoutImmediate(_labelRectTransform);
                }
            }
        }
    }
}
