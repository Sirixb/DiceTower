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
        [SerializeField] private Image dangerColor;

        [SerializeField] private TMP_Text armor;
        [SerializeField] private TMP_Text speed;
        [SerializeField] private TMP_Text intuition;
        [SerializeField] private TMP_Text health;
        [SerializeField] private Image healthBar;
        private int cardIndex;
        public event Action<int> OnEnemyCardSelected;

        public void SetEnemyCard(int index, EnemyData enemyData, bool isShowingValue)
        {
            cardIndex = index;
            UpdateStats(enemyData);
            enemyName.text = enemyData.enemyID;
            ShowEnemyValue(isShowingValue);

            //enemyImage = AssetsManager.Instance.LoadSprite(enemyData.enemyID,"EnemySprites");
        }

        public void UpdateStats(EnemyData enemyData)
        {
            _enemyData = enemyData;
            armor.text = enemyData.stats.armor.ToString();
            speed.text = enemyData.stats.speed.ToString();
            intuition.text = enemyData.stats.intuition.ToString();

            if (enemyData.stats.health != 0)
            {
                health.text = enemyData.stats.health.ToString();
                healthBar.fillAmount = enemyData.stats.health / 10f;
            }
            else
            {
                health.text = "";
                healthBar.fillAmount = 0;
            }
        }

        public void ShowEnemyValue(bool isShowing)
        {
            if (isShowing)
            {
                string result = "";
                for (int i = 0; i < _enemyData.dices.Count - 1; i++)
                {
                    result += $"{_enemyData.diceResults[i]} ";
                }

                result += _enemyData.diceResults[^1];


                diceValue.text = result;
            }
            else
            {
                diceValue.text = "?";
            }
        }

        public void SelectCard()
        {
            OnEnemyCardSelected?.Invoke(cardIndex);
        }

        public void SetDangerColor(Color color)
        {
            dangerColor.color = color;
        }
    }
}