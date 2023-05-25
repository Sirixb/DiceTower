using System;
using UnityEngine;

namespace DiceTowerNew
{
    /// <summary>Enemy variant that will be used only in enemies of type monster</summary>
    public abstract class NonHumanEnemy : EnemyBase
    {
        [field: SerializeField] public EnemyRaceType Type { get; protected set; }
    }
}