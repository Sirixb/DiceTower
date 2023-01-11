using System;
using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using Timba.Database;
using UnityEngine;

namespace Timba.Inventories
{
    /// <summary>
    /// This a an instance of an defined in an ItemDefinition.
    /// - It lives in an inventory, either local or in the backend
    /// - It will have some unique attributes like progression and stats but will always share the ItemDefinition
    /// with other instances of the same item
    /// - It can be serialized
    /// </summary>
    [Serializable]
    public class Item
    {
        // Id of this instance of the item. Will match the id in the backend, not to be confused with definitionId
        public string itemId;

        // Id of the definition of this item in the database. Only used to serialize and deserialize the definition
        private string definitionId;
        //[InlineEditor(ObjectFieldMode = InlineEditorObjectFieldModes.Boxed)]
        public ItemDefinition definition;

        public int quantity = 1;
        public string[] tags;
    }
    
}
