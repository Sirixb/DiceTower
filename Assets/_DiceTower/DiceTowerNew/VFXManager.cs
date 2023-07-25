using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace DiceTowerNew
{
    public class VFXManager 
    {
        private static Dictionary<string, VFXPrefabGroup> _VFXGroups;
        private static PoolManager _poolManager;
        private static List<VFXControl> _VFXList = new List<VFXControl>();
        public VFXManager(GameAssetsManager assetManager, PoolManager poolManager)
        {
            _poolManager = poolManager;
    
            _VFXGroups = new Dictionary<string, VFXPrefabGroup>()
            {
                { Consts.VFX.VFXContainer, assetManager.LoadContainer<VFXPrefabGroup>(Consts.VFX.VFXContainer) }
            };
            
        }

        public static VFXControl GetVFX(string id)
        {
            var groupCode = Consts.VFX.VFXContainer;
            if (_VFXGroups.TryGetValue(groupCode, out var VFXGroup))
            {
                return VFXGroup.GetVFX(id);
            }
            return null;
        }

        public static async void SpawnVFX(string vfxId, Vector3 position, Transform transform, Quaternion? quaternion = null, float delay = 0f, float? sizeEffect = null)
        {
            Quaternion rotation = quaternion ?? Quaternion.identity;
            await Task.Delay((int)(delay * 1000));

            var vfx = Object.Instantiate(GetVFX(vfxId), position, rotation);
            vfx.transform.SetParent(transform);

            float size = sizeEffect ?? vfx.Size;
            vfx.Size =size;

            _VFXList.Add(vfx);

        }

        public static async void DelaySoundToVFX(string sound,float delay = 0f)
        {
            await Task.Delay((int)(delay * 1000));
            AudioManager.PlaySound(sound);
        }
       
        //public static void SpawnVFXPool(string vfxId, Vector3 position, Transform transform)
        //{
        //    var vfx =_poolManager.Spawn<VFXControl>(PoolType.VFXPool, Consts.VFX.IDs.ClickButtom, transform.position, transform);
        //    vfx.transform.SetParent(transform);
        //    _VFXList.Add(vfx);
        //}

        public static void ClearVFX()
        {
            foreach (var item in _VFXList)
            {
                if(item != null)
                {
                    GameObject.Destroy(item.gameObject);
                }
            }
            _VFXList.Clear();
        }

        public static List<VFXControl> GetVFXList()
        {
            return _VFXList;
        }
    }
}