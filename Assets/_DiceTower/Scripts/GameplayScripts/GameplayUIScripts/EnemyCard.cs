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

        public void SetEnemyCard(EnemyData enemyData)
        {
            this._enemyData = enemyData;
            enemyName.text = enemyData.enemyID;
            diceValue.text = enemyData.diceResult.ToString();
            //enemyImage = AssetsManager.Instance.LoadSprite(enemyData.enemyID,"EnemySprites");
        }
    }
}