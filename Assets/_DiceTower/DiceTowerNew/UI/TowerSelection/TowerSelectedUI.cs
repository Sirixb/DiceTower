using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew
{
    public class TowerSelectedUI : MonoBehaviour
    {
        // TODO: remove this, load the images from the assetDatabase
        [SerializeField] private Sprite[] _towerImages;
        [SerializeField] private Image _towerBackgoundImage;
        [SerializeField] private Transform[] _ambientElementsPosition;
        [SerializeField] private GameObject _tower2Overlay;
        public Action<int> OnPlayTower { get; set; }

        private int _index;
        public void SetTower(int index)
        {
            _index = index;
            _towerBackgoundImage.sprite = _towerImages.ElementAtOrDefault(index);

            string idEffect = Consts.VFX.IDs.GetTowerEffectID(index);
           
            if (index == 0)
            {
                _tower2Overlay.SetActive(false);
                VFXManager.SpawnVFX(idEffect, _ambientElementsPosition[0].position, _ambientElementsPosition[0].transform);
            }
            else if (index == 1)
            {
                _tower2Overlay.SetActive(true);
                VFXManager.SpawnVFX(idEffect, _ambientElementsPosition[1].position, _ambientElementsPosition[1].transform);
            }
            else if (index == 2)
            {
                _tower2Overlay.SetActive(false);
                VFXManager.SpawnVFX(idEffect, _ambientElementsPosition[2].position, _ambientElementsPosition[2].transform);
                VFXManager.SpawnVFX(Consts.VFX.IDs.Fire_AmbientTower, _ambientElementsPosition[3].position, _ambientElementsPosition[3].transform);
                VFXManager.SpawnVFX(Consts.VFX.IDs.Fire_AmbientTower, _ambientElementsPosition[4].position, _ambientElementsPosition[4].transform);
                VFXManager.SpawnVFX(Consts.VFX.IDs.Fire_AmbientTower, _ambientElementsPosition[5].position, _ambientElementsPosition[5].transform);
            }
        }

        public void _OnPlayTower()
        {
            OnPlayTower?.Invoke(_index);
        }

        private void OnDisable()
        {
            if(VFXManager.GetVFXList().Count > 0)
            {
               VFXManager.ClearVFX();
            }
        }
    }
}
