using UnityEngine;

namespace _DiceTower.Scripts.GameplayScripts.GameplayUIScripts
{
    public class EnemyCard : MonoBehaviour
    {
        private EnemyData _enemyData;

        public void SetEnemyCard(EnemyData enemyData)
        {
            this._enemyData = enemyData;
        }
    }
}