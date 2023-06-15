using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    public class WarlockBossEnemyUIControl : NonHumanEnemyUIControl
    {
        [SerializeField] private Material[] _blackMats;
        [SerializeField] private Material[] _redMats;
        [SerializeField] private MeshRenderer _renderer;

        [SerializeField] private bool _changeColor;

        private bool _red = true;
        public override void Configure(IEnemyBase enemy, PoolManager pool, Action<EnemyDieUI, int, DiePairInfo> OnSelectDie)
        {
            base.Configure(enemy, pool, OnSelectDie);

            var data = Enemy.EnemyData as WarlockBossEnemyData;

            //_skeletonRendererCustomMaterials.enabled = true;

            //_skeletonRendererCustomMaterials.skeletonRenderer.CustomMaterialOverride[0]

            for (int i = 0; i < data.GetDiceAndThresholdBaseCount(); i++)
            {
                SpawnDieAndThreshold(OnSelectDie, 0, new DiePairInfo(i, null));
            }
        }

        private void Update()
        {
            if (_changeColor)
            {
                _changeColor = false;

                var targetMat = _red ? _redMats : _blackMats;
                _red = !_red;

                var mats = _renderer.materials;

                var index = 0;
                for (int i = 0; i < mats.Length; i++)
                {
                    _renderer.materials[i] = targetMat[index];

                    if(index >= targetMat.Length)
                    {
                        index = 0;
                    }
                }
            }
        }

        public override void OnBetIncreased()
        {
        }
    }
}
