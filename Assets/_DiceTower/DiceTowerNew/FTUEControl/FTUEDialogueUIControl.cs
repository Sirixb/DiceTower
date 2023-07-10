using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew
{
    public enum DialoguePosition
    {
        Top,
        TopSmallWithTutor,
        TopSmallWithNoTutor,
        Center,
        Right,
    }

    public enum MentorState
    {
        Cocky,
        Happy,
        Neutral,
        Severe,
    }

    public class FTUEDialogueUIControl : MonoBehaviour
    {
        [SerializeField] private RectTransform _frameRect;
        [SerializeField] private Image _mentorImage;

        [SerializeField] private Sprite[] _mentorStatesSprite;

        private void Awake()
        {
            _mentorImage.rectTransform.anchorMax = new Vector2(0.5902877f, 0.615f);
            _mentorImage.rectTransform.sizeDelta = new Vector2(2.599487f, 3.051758e-05f);
        }

        public void SetText(string text, DialoguePosition position, MentorState mentorState)
        {

        }


        private void SetDialoguePosition(Vector2 position)
        {
            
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

    }
}
