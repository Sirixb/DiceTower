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

        public void ChangeColor(ComparisonType compType)
        {
            Debug.Log("Color: " + compType);
        }

        private void Update()
        {
            if (_changeColor)
            {
                _changeColor = false;

                var targetMat = _red ? _redTexs : _blackTexs;
                _red = !_red;

                var index = 0;
                for (int i = 0; i < _renderer.sharedMaterials.Length; i++)
                {
                    _renderer.sharedMaterials[i].mainTexture = targetMat[index];

                    index++;

                    if (index >= targetMat.Length)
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
