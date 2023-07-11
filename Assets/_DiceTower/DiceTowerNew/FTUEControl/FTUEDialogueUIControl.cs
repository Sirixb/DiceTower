using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew
{
 
    public class FTUEDialogueUIControl : MonoBehaviour
    {
        [SerializeField] private RectTransform _frameRect;
        [SerializeField] private RectTransform _tooltipframeRect;
        [SerializeField] private Image _mentorImage;
        [SerializeField] private TextMeshProUGUI _dialogueText;
        [SerializeField] private TextMeshProUGUI _tooltipText;
        [SerializeField] private Button _dialogueButton;

        [SerializeField] private RectTransform _arrowLeft;
        [SerializeField] private RectTransform _arrowDown;

        [SerializeField] private Sprite[] _mentorStatesSprite;
        public Button DialogueButton => _dialogueButton;

        private Dictionary<DialoguePosition, RectConfigs> _dialoguePos;

        private enum ArrowDirection
        {
            Bottom,
            Left
        }

        private struct RectConfigs
        {
            public PositionConfig MentorRectConfig { get; set; }
            public PositionConfig DialogueFrameRectConfig { get; set; }

            public Vector2 ArrowAnchorMin { get; set; }
            public Vector2 ArrowAnchorMax { get; set; }
        }

       

        public void Init()
        {
            #region CenterConfig
            var mentorCenterConfig = new PositionConfig()
            {
                Left = -250.1144f,
                Right = 2.599487f,
                Top = -3.036346f,
                Bottom = 3.051758e-05f,
                AnchorMax = new Vector2(0.5902877f, 0.615f),
                AnchorMin = new Vector2(0f, 0f),
            };

            var dialogueFramecenterConfig = new PositionConfig()
            {
                Left = 0f,
                Right = 0f,
                Top = 0f,
                Bottom = 0f,
                AnchorMax = new Vector2(0.9101852f, 0.8767472f),
                AnchorMin = new Vector2(0.08981481f, 0.6522081f),
            };


            var centerConfigs = new RectConfigs()
            {
                MentorRectConfig = mentorCenterConfig,
                DialogueFrameRectConfig = dialogueFramecenterConfig,
                ArrowAnchorMax = default,
                ArrowAnchorMin = default
            };
            #endregion

            #region BottomConfig
            var mentorBottomConfig = new PositionConfig()
            {
                Left = 0f,
                Right = 0f,
                Top = 0f,
                Bottom = 0f,
                AnchorMin = new Vector2(-0.3197267f, -0.2317259f),
                AnchorMax = new Vector2(0.5235914f, 0.3852987f),
            };

            var dialogueFrameBottomConfig = new PositionConfig()
            {
                Left = 0f,
                Right = 0f,
                Top = 0f,
                Bottom = 0f,
                AnchorMin = new Vector2(0.3498422f, 0.01007731f),
                AnchorMax = new Vector2(0.9950346f, 0.2346164f),
            };


            var bottomConfigs = new RectConfigs()
            {
                MentorRectConfig = mentorBottomConfig,
                DialogueFrameRectConfig = dialogueFrameBottomConfig,
                ArrowAnchorMax = default,
                ArrowAnchorMin = default
            };
            #endregion

            _dialoguePos = new Dictionary<DialoguePosition, RectConfigs>()
            {
                { DialoguePosition.Center, centerConfigs },
                { DialoguePosition.Bottom, bottomConfigs }
            };

            SetDialogueText("asd", MentorState.Cocky, DialoguePosition.Center, default);
        }

        private void Awake()
        {
            _dialoguePos = new Dictionary<DialoguePosition, RectConfigs>();
        }

        public void SetDialogueText(string text, MentorState mentorState, DialoguePosition position, Vector2 frameOffset)
        {
            gameObject.SetActive(true);
            _frameRect.gameObject.SetActive(true);

            _dialogueText.text = text;
            
            ShowMentor(mentorState, position);

            switch (position)
            {
                case DialoguePosition.Center:
                    _arrowLeft.gameObject.SetActive(false);
                    _arrowDown.gameObject.SetActive(true);
                    break;
                case DialoguePosition.Bottom:
                    _arrowLeft.gameObject.SetActive(true);
                    _arrowDown.gameObject.SetActive(false);
                    break;
                default:
                    break;
            }

            UtilsUI.SetPositionConfig(_frameRect, _dialoguePos[position].DialogueFrameRectConfig);
        }

        public void ShowToolTip(string text, PositionConfig toolTipPosition, Vector2 TargetAnchoredPos)
        {
            gameObject.SetActive(true);
            _tooltipText.text = text;

            UtilsUI.SetPositionConfig(_tooltipframeRect, toolTipPosition);
        }

        public void Hide()
        {
            _frameRect.gameObject.SetActive(false);
            _mentorImage.gameObject.SetActive(false);
        }

        public void SetMentorReaction(MentorState reaction)
        {
            switch (reaction)
            {
                case MentorState.Cocky:
                    _mentorImage.sprite = _mentorStatesSprite[0];
                    break;
                case MentorState.Happy:
                    _mentorImage.sprite = _mentorStatesSprite[1];
                    break;
                case MentorState.Neutral:
                    _mentorImage.sprite = _mentorStatesSprite[2];
                    break;
                case MentorState.Severe:
                    _mentorImage.sprite = _mentorStatesSprite[3];
                    break;
            }
        }

        public void ShowMentor(MentorState state, DialoguePosition position)
        {
            SetMentorReaction(state);
            _mentorImage.gameObject.SetActive(true);

            UtilsUI.SetPositionConfig(_mentorImage.rectTransform, _dialoguePos[position].MentorRectConfig);
        }
    }

    public enum DialoguePosition
    {
        Center,
        Bottom,
    }

    public enum MentorState
    {
        Cocky,
        Happy,
        Neutral,
        Severe,
    }

    public struct PositionConfig
    {
        public float Right { get; set; }
        public float Left { get; set; }
        public float Top { get; set; }
        public float Bottom { get; set; }


        public Vector2 AnchorMin { get; set; }
        public Vector2 AnchorMax { get; set; }
    }

}
