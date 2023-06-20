using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    public class EquipmentContainer : ScriptableObject, ISerializationCallbackReceiver
    {
        [SerializeField] private string _equipmentJson;
        private Dictionary<EquipmentType, List<Equipment>> _equipment;
        public int Count => _equipment.Count;

        public void OnAfterDeserialize()
        {
            if (!string.IsNullOrEmpty(_equipmentJson))
            {
                _equipment = JsonConvert.DeserializeObject<Dictionary<EquipmentType, List<Equipment>>>(_equipmentJson);
            }
        }

        public Equipment GetEquipment(EquipmentType type, int index)
        {
            var equipmentList = GetEquipments(type);

            if (index < equipmentList.Count)
            {
                return equipmentList[index];
            }

            Debug.LogError("Cannot find equipment");
            return null;
        }

        public List<Equipment> GetEquipments(EquipmentType type)
        {
            if (_equipment.TryGetValue(type, out var equipmentList))
            {
                return equipmentList;
            }

            Debug.LogError("Cannot find equipment");
            return null;
        }

        public void OnBeforeSerialize()
        {

        }
    }
}
