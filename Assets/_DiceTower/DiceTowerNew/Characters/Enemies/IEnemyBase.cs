using System;
using System.Threading.Tasks;
using UnityEngine;

namespace DiceTowerNew 
{
    public interface IEnemyBase : ICombatActor
    {
        GameObject gameObject { get; }

        // NOTE: i pretend use this property dinamically but it is not possible because all interface
        // reference should be of type T and it's not possible define its value in some cases
        // For the moment i will use directly the base class as reference and cast it to the correct type
        public EnemyBaseData EnemyData { get; }

        // NOTE: i pretend use this property dinamically but it is not possible because all interface
        // reference should be of type T and it's not possible define its value in some cases
        // For the moment i will use directly the base class as reference and cast it to the correct type
        public abstract EnemyUIControl EnemyUIControl { get; }

        public WorldStateMachineController StateMachineController { get; }

        //public void Init(EnemyBaseData data, Action<EnemyDieUI, int, DiePairInfo> OnPairing, Camera camera, PoolManager poolManager);
        public void Init(EnemyBaseData data, Action<Dice3D, int, DiePairInfo> OnPairing, Camera camera, PoolManager poolManager);

        public void UpdateData(EnemyBaseData data);

        public void InteractionEnabled(bool enabled);

        /// <summary>Define if the enemy will show the outline or not</summary>
        /// <param name="isSetOutline">Is is true active the outline</param>
        public void SetOutline(bool isSetOutline);

        /// <summary>Define the damage that the enemy received</summary>
        /// <param name="damageText">Text of the damage</param>
        public void ShowDamageFeedback(string damageText);
    }
}