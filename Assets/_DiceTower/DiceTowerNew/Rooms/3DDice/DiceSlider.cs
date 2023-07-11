using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Doozy.Runtime.UIManager.Components;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace DiceTowerNew
{
    public class DiceSlider : MonoBehaviour
    {
        [SerializeField] private UISlider uISlider;
        public float threshold = 0.8f;
        public float transitionSpeed = 0.5f;
        private bool isDragging = false;
        private bool isTransitioning = false;

        public UnityEvent onThresholdReached;
        public UnityAction OnSlide;


        private void OnEnable()
        {
            uISlider.OnValueChanged.AddListener(OnSliderValueChanged);
            uISlider.OnValueIncremented.AddListener(OnBeginDrag);
            onThresholdReached.AddListener(Slider);
        }
        
        private void OnDisable()
        {
            uISlider.OnValueChanged.RemoveListener(OnSliderValueChanged);
            uISlider.OnValueIncremented.RemoveListener(OnBeginDrag);
            onThresholdReached.RemoveListener(Slider);
        }

        private void Update()
        {
            // Debug.Log(uISlider.value);
            if (!isDragging && isTransitioning)
            {
                float currentValue = uISlider.value;
                float newValue = Mathf.Lerp(currentValue, 0f, transitionSpeed * Time.deltaTime);
                uISlider.value = newValue;

                if (Mathf.Approximately(newValue, 0f))
                {
                    isTransitioning = false;
                }
            }
        }
        public void Slider()
        {
            Debug.Log("Dice Roll");
        }
        private void OnSliderValueChanged(float value)
        {
            if (value > threshold && !isDragging)
            {
                onThresholdReached.Invoke();
                // this.gameObject.SetActive(false);
            }
        }

        public void OnBeginDrag(float value)
        {
            isDragging = true;
        }

        public void OnEndDrag()
        {
            isDragging = false;

            isTransitioning = true;
        }
    }
}