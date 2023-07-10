using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    public class WarlockBossEnemyUIControl : NonHumanEnemyUIControl
    {
        [SerializeField] private Texture2D[] _blackTexs;
        [SerializeField] private Texture2D[] _redTexs;
        [SerializeField] private Material[] _materials;
        [SerializeField] private Material _missAttackMaterial, _defaultMaterial;

        //public override void Configure(IEnemyBase enemy, PoolManager pool, Action<EnemyDieUI, int, DiePairInfo> OnSelectDie)
        //{
        //    base.Configure(enemy, pool, OnSelectDie);

        //    var data = Enemy.EnemyData as WarlockBossEnemyData;

        //    for (int i = 0; i < data.GetDiceAndThresholdBaseCount(); i++)
        //    {
        //        SpawnDieAndThreshold(OnSelectDie, 0, new DiePairInfo(i, data.EquipmentsToUse?[i]?.CurrentValue));
        //    }
        //}
        
        public override void Configure(IEnemyBase enemy, PoolManager pool, Action<Dice3D, int, DiePairInfo> OnSelectDie)
        {
            base.Configure(enemy, pool, OnSelectDie);

            //var data = Enemy.EnemyData as WarlockBossEnemyData;

            //for (int i = 0; i < data.GetDiceAndThresholdBaseCount(); i++)
            //{
            //    SpawnDieAndThreshold(OnSelectDie, 0, new DiePairInfo(i, data.EquipmentsToUse?[i]?.CurrentValue));
            //}
        }

        public void ChangeEnemyColor(ComparisonType compType)
        {
            var targetMat = compType == ComparisonType.Even ? _redTexs : _blackTexs;

            for (int i = 0; i < _materials.Length; i++)
            {
                _materials[i].mainTexture = targetMat[i];
            }
        }

        public override void OnBetIncreased()
        {
            var warlockData = Enemy.EnemyData as IDiceEnemyData;
            foreach (var item in warlockData.EquipmentsToUse)
            {
                var valuesText = warlockData?.GetDiceAndThresholdValue(item.DiceAndThresholdIndex)?.ToString() ?? "?";
                Dice3DInstances
                    ?.FirstOrDefault(x => x.DieIndex == item.DiceAndThresholdIndex)
                    ?.UpdateDesireFace(valuesText);
            }
        }

        public void ChangeTextMaterial(bool wasPlayerAttackMissed)
        {
            _damageText.fontSharedMaterial = wasPlayerAttackMissed ? _missAttackMaterial : _defaultMaterial;
        }
    }
}
