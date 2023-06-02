using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Doozy.Runtime.UIManager.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace DiceTowerNew {
    public class PlayerDieUI : DieUI, IPointerDownHandler, IPointerUpHandler, IDragHandler, IEndDragHandler
    {
        [SerializeField] private bool _isUsingDragNDrop;
        [SerializeField] private float _diceDragTime = 0.15f;
        [SerializeField] private float _diceDragReturnTime = 0.5f;

        private RectTransform _rectTransform;
        private Canvas _mainCanvas;
        private TweenerCore<Vector3, Vector3, VectorOptions> _moveTweener;
        private Vector3 _startPosition;
        private bool _isEndingDrag;
        private float _downClickTime;

        private const float clickDeltaTime = 0.2f;

        private void Start() 
        {
            _rectTransform = GetComponent<RectTransform>();
        }

        public void Configure(Canvas canvas) 
        {
            _mainCanvas = canvas;
            transform.localScale = Vector3.one;
        }

        /// <summary>Register the starting position of the die to return to this one when it's necessary</summary>
        public void SetStartingPosition() 
        { 
            _startPosition = _rectTransform.position;
        }

        /// <summary>Function that displace the die to the defined <paramref name="destinyPosition"/></summary>
        /// <param name="destinyPosition">The die destiny defined in Vector3</param>
        /// <param name="onCompleteMovement">[Optional] Event invoked when the die reaches the destiny</param>
        public void MoveTo(DieUI dieUI, Action onCompleteMovement = null) 
        {

            var enemyWorldSizeDelta = dieUI.transform.TransformVector((dieUI.transform as RectTransform).sizeDelta);
            var enemyLocalSizeDelta = _rectTransform.InverseTransformVector(enemyWorldSizeDelta);

            _rectTransform?.DOSizeDelta(enemyLocalSizeDelta, _diceDragReturnTime);
            _moveTweener = _rectTransform?.DOMove(dieUI.DicePosition, _diceDragReturnTime);

            _moveTweener.onComplete += () => 
            { 
                _isEndingDrag = false;
                onCompleteMovement?.Invoke();
            };
        }
        
        /// <summary>Function that displace the die to the defined <paramref name="destinyPosition"/></summary>
        /// <param name="destinyPosition">The die destiny defined in Vector3</param>
        /// <param name="onCompleteMovement">[Optional] Event invoked when the die reaches the destiny</param>
        public void MoveTo(Vector3 position, Action onCompleteMovement = null) 
        {
            _rectTransform?.DOScale(1, _diceDragReturnTime);
            _moveTweener = _rectTransform?.DOMove(position, _diceDragReturnTime);

            _moveTweener.onComplete += () => 
            { 
                _isEndingDrag = false;
                onCompleteMovement?.Invoke();
            };
        }

        #region OnPointer Events
        /// <summary>Called when the player start clicking the dice.Register the time when it's pressed</summary>
        /// <param name="eventData">The data of the pointer</param>
        public void OnPointerDown(PointerEventData eventData) 
        {
            if (IsPaired || !_dieButton.IsInteractable() || _isEndingDrag) return;

            _downClickTime = Time.time;
        }

        /// <summary>
        /// Called when the player release its click on the die. Invoked the die selected event only if the time is still considered click time.<br></br> 
        /// This is to avoid call twice the function. One by drag call and the second by button click subscription
        /// </summary>
        /// <param name="eventData">The data of the pointer</param>
        public void OnPointerUp(PointerEventData eventData) {
            if (IsPaired || !_dieButton.IsInteractable() || _isEndingDrag) return;

            if (Time.time - _downClickTime <= clickDeltaTime)
                OnDieCliked?.Invoke();
        }
        #endregion OnPointer Events

        #region OnDrag Events
        /// <summary>
        /// Called every frame that the player holds on the die. According the mouse position, displace the die to follow it
        /// </summary>
        /// <param name="eventData">The data of the pointer</param>
        public void OnDrag(PointerEventData eventData) 
        {
            if (!_isUsingDragNDrop || IsPaired || !_dieButton.IsInteractable() || _isEndingDrag) return;

            // Get the position of the mouse cursor in local space
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                (RectTransform)_mainCanvas.transform, 
                eventData.position,
                _mainCanvas.worldCamera, 
                out Vector2 localPoint);

            // Transform the local position of point in canvas on world position and assign this to die
            _moveTweener = _rectTransform.DOMove(_mainCanvas.transform.TransformPoint(localPoint), _diceDragTime);
        }

        /// <summary>
        /// Called when drag finished. This function don't use current field values (like <see cref="_rectTransform"/>);<br></br>
        /// according this, it's necessary to update those values in this function
        /// </summary>
        /// <param name="eventData">The data of the pointer</param>
        public void OnEndDrag(PointerEventData eventData) 
        {
            if (!_isUsingDragNDrop || IsPaired || !_dieButton.IsInteractable() || _isEndingDrag) return;

            _isEndingDrag = true;

            // Get the position of the mouse cursor in local space
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                   (RectTransform)_mainCanvas.transform,
                   eventData.position,
                   _mainCanvas.worldCamera,
                   out Vector2 localPoint);

            // Transform the local position of point in canvas on world position and assign this to die
            _rectTransform.position = _mainCanvas.transform.TransformPoint(localPoint);

            // Get every canvas hovered by mouse (not only the main canvas) to recognize the enemy dice
            var results = new List<RaycastResult>();
            EventSystem.current.RaycastAll(eventData, results);

            var enemy = results
                ?.Select(x => x.module?.gameObject.GetComponent<EnemyDieUI>())
                ?.FirstOrDefault(x => x is not null);

            // If the enemy has value and it's not paired, invoke the event to pair the dice. Otherwise, return the die to the start position
            if (enemy is not null and { IsPaired: false }) 
            {
                enemy.OnDieCliked?.Invoke();
                OnDieCliked?.Invoke();
            } 
            else 
            {
                MoveTo(_startPosition);
            }
        }
        #endregion OnDrag Events
    }
}
