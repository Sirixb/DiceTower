using System;
using _DiceTower.Scripts.DataClasses;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _DiceTower.Scripts.GameplayScripts.GameplayUIScripts
{
    public class EnemyCard : MonoBehaviour
    {
        private EnemyData _enemyData;
        [SerializeField] private TMP_Text diceValue;
        [SerializeField] private TMP_Text enemyName;
        [SerializeField] private Image enemyImage;
        private int cardIndex;
        public event Action<int> OnEnemyCardSelected;

        public void SetEnemyCard(int index, EnemyData enemyData,bool isShowingValue)
        {
            cardIndex = index;
            this._enemyData = enemyData;
            enemyName.text = enemyData.enemyID;
            ShowEnemyValue(isShowingValue);

            //enemyImage = AssetsManager.Instance.LoadSprite(enemyData.enemyID,"EnemySprites");
        }

        public void ShowEnemyValue(bool isShowing)
        {
            diceValue.text = isShowing ? _enemyData.diceResult.ToString() : "?";
        }

        public void SelectCard()
        {
            OnEnemyCardSelected?.Invoke(cardIndex);
        }
    }
}