using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew
{
    public class RunActivityResultUI : MonoBehaviour
    {
        [SerializeField] private RectTransform _rewardsContainer;
        [SerializeField] TextMeshProUGUI _totalCoinsCountText;
        [SerializeField] TextMeshProUGUI _enemiesBeatenCountText;

        [SerializeField] private RectTransform _background1;
        [SerializeField] private RectTransform _background2;

        [SerializeField] private RunItemCollectedListUI _rewardsListUI;

        public Action OnContinue { get; set; }

        // remove this
        private void Update()
        {
            _background1.position = _background2.position;
            _background1.sizeDelta = _background2.sizeDelta;
        }

        public void Init()
        {
            _rewardsContainer.gameObject.SetActive(false);
        }

        public void Configure(Action onContinue)
        {
            OnContinue += onContinue;
        }

        public void _OnContinue()
        {
            OnContinue.Invoke();
        }

        public void SetTotalCoinsObtained(int totalCoinsCollected)
        {
            _totalCoinsCountText.text = totalCoinsCollected.ToString();
        }

        public void SetTotalEnemiesBeaten(int totalEnemiesBeaten)
        {
            _enemiesBeatenCountText.text = totalEnemiesBeaten.ToString();
        }

        public void SetTotalEquipmentFound(GameAssetsManager assetManager, RewardInfo[] data)
        {
            if (data != null)
            {
                Debug.Log("Rewards amount: " + data.Length);
            }
            var itemInfo = new RewardUIInfo[data.Length];

            for (int i = 0; i < itemInfo.Length; i++)
            {
                var sprite = assetManager.LoadSprite(Consts.IDs.Sprite.UpgradeIconsContainer, Consts.IDs.Sprite.GetRewardSpriteID(data[i]));

                itemInfo[i] = new RewardUIInfo() { Sprite = sprite, Info = data[i] };
            }

            var validItems = data != null && data.Length > 0;

            if (validItems)
            {
                // Fix this
                StartCoroutine(_rewardsListUI.SetItems(itemInfo));
            }

            _rewardsContainer.gameObject.SetActive(validItems);
        }

        public void Clear()
        {
            _rewardsListUI.Clear();
        }
    }
}
