using Timba.Database;
using UnityEngine;

public class ItemDefinitionTable : DefinitionTable<ItemDefinition>, IService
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
