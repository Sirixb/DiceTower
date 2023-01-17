using System;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using Timba.Database;
using UnityEngine;

namespace Timba.Inventories {
    [CreateAssetMenu(fileName = "Inventory", menuName = "Timba/Inventory")]
    public class Inventory : ScriptableObject {
        [Header("Data")]
        //[InlineEditor(ObjectFieldMode = InlineEditorObjectFieldModes.Hidden)]
        [SerializeReference]
        public List<Item> items;

        public bool IsReady() => true;
        public Action OnItemsUpdated;

        public IEnumerable<Item> FindByDefinitionId(string definitionId) {
            return items.Where(x => x.definition.definitionId == definitionId);
        }
        
        public Item FindByItemId(string itemId) {
            return items.Where(x => x.itemId == itemId).FirstOrDefault();
        }
        
        public IEnumerable<Item> FilterByTags(string[] tags) {
            IEnumerable<Item> result = items;
            foreach (var tag in tags)
            {
                result = result.Where(x => x.tags.Contains(tag));
            }
            return result;
        }
    }
}