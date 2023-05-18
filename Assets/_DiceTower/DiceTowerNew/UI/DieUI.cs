using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Doozy.Runtime.UIManager.Components;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace DiceTowerNew {
    public class DieUI : PoolManagedBehavior, IPointerDownHandler, IPointerUpHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [SerializeField] private TextMeshProUGUI _text;
        [SerializeField] private UIButton _button;
        [SerializeField] private float _diceDragTime = 0.15f;
        [SerializeField] private float _diceDragReturnTime = 0.5f;

        private RectTransform _rectTransform;
        private Canvas _canvas;
        private TweenerCore<Vector3, Vector3, VectorOptions> _onDragTweener;
        private Vector3 _startPosition;
        private bool _isEndingDrag;
        private float _downClickTime;

        public Action OnDieCliked;

        private const float clickDeltaTime = 0.2f;

        private void Start() 
        {
            _rectTransform = GetComponent<RectTransform>();
        }

        public void Configure(Canvas canvas) 
        {
            _canvas = canvas;
        }

        public void SetNumber(int value)
        {
            _text.text = value.ToString();
        }

        public void EnabledButton(bool enabled)
        {
            _button.interactable = enabled;
        }

        public void OnPointerDown(PointerEventData eventData) 
        {
            if (!_button.IsInteractable() || _isEndingDrag) return;

            _downClickTime = Time.time;
        }

        public void OnPointerUp(PointerEventData eventData) {
            if (!_button.IsInteractable() || _isEndingDrag) return;

            if (Time.time - _downClickTime <= clickDeltaTime)
                OnDieCliked?.Invoke();
        }

        public void OnBeginDrag(PointerEventData eventData) 
        {
            if (!_button.IsInteractable() || _isEndingDrag) return;

            _startPosition = _rectTransform.position;
        }

        public void OnDrag(PointerEventData eventData) 
        {
            if (!_button.IsInteractable() || _isEndingDrag) return;

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                (RectTransform)_canvas.transform, 
                eventData.position,
                _canvas.worldCamera, 
                out Vector2 localPoint);

            _onDragTweener?.Kill();
            _onDragTweener = _rectTransform.DOMove(_canvas.transform.TransformPoint(localPoint), _diceDragTime);
            //_rectTransform.position = _canvas.transform.TransformPoint(localPoint);
        }

        public void OnEndDrag(PointerEventData eventData) 
        {
            if (!_button.IsInteractable() || _isEndingDrag) return;

            _isEndingDrag = true;

            var results = new List<RaycastResult>();
            EventSystem.current.RaycastAll(eventData, results);

            var enemy = results
                ?.Select(x => x.module?.gameObject.GetComponent<EnemyUIControl>())
                ?.FirstOrDefault(x => x is not null);

            if (enemy is not null and { IsSelected: true }) 
            {
                enemy.OnPairingAction?.Invoke();
                OnDieCliked?.Invoke();
            } 
            else 
            {
                MoveTo(_startPosition);
            }
        }

        public void MoveTo(Vector3 destinyPosition) 
        {
            StartCoroutine(WaitToKill());

            IEnumerator WaitToKill()
            { 
                _onDragTweener?.Complete();
                if (_onDragTweener is not null)
                    yield return _onDragTweener.WaitForCompletion();

                var isComplete = _onDragTweener?.IsComplete();
                _onDragTweener = transform.DOMove(destinyPosition, _diceDragReturnTime).OnComplete(() =>
                {
                    _isEndingDrag = false;
                });
            }
        }
    }
}
