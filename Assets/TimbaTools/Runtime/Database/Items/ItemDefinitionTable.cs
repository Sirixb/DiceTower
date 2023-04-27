using Timba.Database;
using UnityEngine;

public class ItemDefinitionTable : DefinitionTable<ItemDefinition>
{
    public void FilterItemsByRarity()
    {
    }


    public GameObject gameObject => null;

    public bool IsReady()
    {
        return true;
    }
}
