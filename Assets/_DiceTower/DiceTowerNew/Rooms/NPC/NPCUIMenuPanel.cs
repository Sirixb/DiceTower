using DG.Tweening;
using PixelCrushers.DialogueSystem;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew
{
    /// <summary>
    /// This wrapper class keeps references intact if you switch between the 
    /// compiled assembly and source code versions of the original class.
    /// </summary>
    [HelpURL("http://www.pixelcrushers.com/dialogue_system/manual2x/html/standard_u_i_menu_panel.html")]
    [AddComponentMenu("Pixel Crushers/Dialogue System/UI/Standard UI/Dialogue/Standard UI Menu Panel")]
    public class NPCUIMenuPanel : PixelCrushers.DialogueSystem.Wrappers.StandardUIMenuPanel
    {
        private RectTransform _buttonTemplateHolderTransform;

        public override void Awake()
        {
            base.Awake();
            _buttonTemplateHolderTransform = buttonTemplateHolder.GetComponent<RectTransform>();
        }

        /// <summary>
        /// TODO: improve or deleted this function
        /// Function used to block raycast when the buttons are created and the intial position setting is configured (if the raycast touch those before the set is done, weir behaviour occur them)
        /// </summary>
        /// <param name="subtitle"></param>
        /// <param name="responses"></param>
        /// <param name="target"></param>
        protected override async void ShowResponsesNow(Subtitle subtitle, Response[] responses, Transform target)
        {
            base.ShowResponsesNow(subtitle, responses, target);

            // To avoid press the button until their are setting, set them to ignore raycasts
            if (m_mainCanvasGroup is not null)
            {
                m_mainCanvasGroup.blocksRaycasts = false;
            }

            // If the button parent isn't null, wait a second to try to update the layout group to fix the childs
            if (_buttonTemplateHolderTransform is not null)
            {
                LayoutRebuilder.MarkLayoutForRebuild(_buttonTemplateHolderTransform);
            }

            // Once the parent layout was rebuild, set it as blocker receiver again
            if (m_mainCanvasGroup is not null)
            {
                await Task.Delay((int)(Consts.WaitToAbleDialogueButtonInteract * 1000));
                m_mainCanvasGroup.blocksRaycasts = true;
            }
        }

        /// <summary>
        /// TODO: improve or deleted this functions
        /// Function used to deleted the existent buttons to avoid weird move when the plugin positionate the created ones
        /// </summary>
        public override void DestroyInstantiatedButtons()
        {
            for (int i = 0; i < instantiatedButtons.Count; i++)
            {
                DestroyImmediate(instantiatedButtons[i].gameObject);
            }

            instantiatedButtons.Clear();
            NotifyContentChanged();
        }
    }
}
