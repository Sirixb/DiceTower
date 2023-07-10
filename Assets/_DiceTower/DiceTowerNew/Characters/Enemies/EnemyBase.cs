using DiceTower;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEditor.Rendering.LookDev;
using UnityEngine;

namespace DiceTowerNew
{
    public abstract class EnemyBase<Data, UI> : PoolManagedBehavior, IEnemyBase
        where Data : EnemyBaseData
        where UI : EnemyUIControl
    {
        [field: SerializeField] public WorldStateMachineController StateMachineController { get {
                CurrentSkin = PlayerPrefs.GetInt("Dungeon", 0);
                for (int i = 0; i < StateMachineSkins.Count; i++)
                {
                    StateMachineSkins[i].gameObject.SetActive(false);
                }
                StateMachineSkins[CurrentSkin].gameObject.SetActive(true);
                return StateMachineSkins[CurrentSkin]; } }
        [SerializeField] private List<WorldStateMachineController> StateMachineSkins = new List<WorldStateMachineController>();

        int CurrentSkin = 0;

        public Data EnemyData { get; set; }
        public abstract UI EnemyUIControl { get; set; }

        // NOTE: i pretend use this property dinamically but it is not possible because all interface
        // reference should be of type T and it's not possible define its value in some cases
        // For the moment i will use directly the base class as reference and cast it to the correct type
        // According this, i create a dummy dinamically property that will pass the data to the interface base class
        EnemyBaseData IEnemyBase.EnemyData { get => this.EnemyData; }
        EnemyUIControl IEnemyBase.EnemyUIControl { get => EnemyUIControl; }
        public CombatActorSounds CombatActorSounds { get; private set; }

        //void IEnemyBase.Init(EnemyBaseData data, Action<EnemyDieUI, int, DiePairInfo> OnPairing, Camera camera, PoolManager poolManager)
        //{
        //    EnemyData = (Data)data.Clone();
        //    CombatActorSounds = new CombatActorSounds();

        //    EnemyUIControl.Configure(this, poolManager, OnPairing);
        //    EnemyUIControl.SetEventCamera(camera);
        //    Init(EnemyData);
        //}
        
        void IEnemyBase.Init(EnemyBaseData data, Action<Dice3D, int, DiePairInfo> OnPairing, Camera camera, PoolManager poolManager)
        {
            EnemyData = (Data)data.Clone();
            CombatActorSounds = new CombatActorSounds();

            EnemyUIControl.Configure(this, poolManager, OnPairing);
            EnemyUIControl.SetEventCamera(camera);
            //Call this in Init for update skin xD
            WorldStateMachineController update = StateMachineController;
            Init(EnemyData);

            // Modify the die depth to be in front of every 3D element (simulating order in layer with 3D elements)
            var position = transform.position;
            position.z = Consts.EnemyDepth - data.EnemyIndex;
            transform.position = position;
        }
        protected abstract void Init(EnemyBaseData data);

        public virtual void OnPairingFinish()
        {

        }

        public void UpdateData(EnemyBaseData data)
        {
            EnemyData = (Data)data;
        }


        public virtual void OnGameStarted() { }

        public abstract void OnBetIncreased();

        public void InteractionEnabled(bool enabled)
        {
            EnemyUIControl.EnabledDiceAndThreshold(enabled);
        }

        public void InteractionEnabled(int dieAndThresholdIndex, bool enabled)
        {
            EnemyUIControl.EnabledDiceAndThreshold(dieAndThresholdIndex, enabled);
        }

        /// <summary>Define if the enemy will active the custom material component that active the outline</summary>
        /// <param name="isSetOutline">Is is true active the outline</param>
        public void SetOutline(bool isSetOutline) 
        {
            EnemyUIControl.SetOutline(isSetOutline);
        }

        /// <summary>Define the damage that the enemy received. The animation will be Ping-Pong to reset its values</summary>
        /// <param name="damageText">Text of the damage</param>
        public void ShowDamageFeedback(string damageText) 
        {
            EnemyUIControl.ShowDamageFeedback(damageText);
        }
    }
}