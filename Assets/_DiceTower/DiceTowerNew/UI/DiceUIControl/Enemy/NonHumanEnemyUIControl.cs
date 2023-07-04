using DG.Tweening;
using System;
using UnityEngine;

namespace DiceTowerNew
{
    public abstract class NonHumanEnemyUIControl : EnemyUIControl
    {
        [SerializeField, Range(0, 1)] protected float _increaseScalePercentageNormalized = 0.2f;

        private Vector3 _enemyDefaultScale;

        //public override void Configure(IEnemyBase enemy, PoolManager pool, Action<EnemyDieUI, int, DiePairInfo> OnSelectDie) 
        //{
        //    base.Configure(enemy, pool, OnSelectDie);
        //    _enemyDefaultScale = Enemy.gameObject.transform.localScale;
        //}
        
        public override void Configure(IEnemyBase enemy, PoolManager pool, Action<Dice3D, int, DiePairInfo> OnSelectDie) 
        {
            base.Configure(enemy, pool, OnSelectDie);
            _enemyDefaultScale = Enemy.gameObject.transform.localScale;
        }

        /// <summary>Register the enemy scale once was instantiated and set its parent and position</summary>
        public void SetStartingScale() 
        {
            _enemyDefaultScale = transform.localScale;
        }

        /// <summary>Modify the enemy transform scale using DoTween. Its default scale is multiplied by increase percentage</summary>
        /// <param name="isIncreasing">If is increasing or setting as default</param>
        public void ModifyScale(bool isIncreasing) 
        {
            Enemy.gameObject.transform.DOScale(isIncreasing ? _enemyDefaultScale * (1 + _increaseScalePercentageNormalized) : _enemyDefaultScale, 0.1f);
        }
    }
}
