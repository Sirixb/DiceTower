using DiceTower;
using DiceTower.Minigames.TilesAndTraps;
using Doozy.Runtime.Reactor.Animators;
using Spine.Unity;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using static UnityEngine.EventSystems.EventTrigger;

namespace DiceTowerNew
{
    public abstract class EnemyUIControl : MonoBehaviour
    {
        [field: SerializeField] public Transform ElementParent { get; protected set; }
        [SerializeField] protected SkeletonRendererCustomMaterials _skeletonRendererCustomMaterials;
        [SerializeField] protected UIAnimator _uiAnimator;
        [SerializeField] protected Transform _turnFeedback;
        [SerializeField] protected TMP_Text _damageText;

        protected PoolManager _pool;
        //private List<EnemyDieUI> _dieInstances;
        private Coroutine _waitForFeedbackEnds;

        public bool IsPaired { get; set; }
        private List<Dice3D> _dice3DInstances;
        protected List<Dice3D> Dice3DInstances => _dice3DInstances?.Where(x => x != null)?.ToList();
        protected IEnemyBase Enemy { get; private set; }

        //public int DieCount => _dieInstances?.Count ?? 0;
        public int DieCount => Dice3DInstances?.Count ?? 0;
        //public DieUI GetDieUI(int index) => _dieInstances?.ElementAtOrDefault(index);
        public Dice3D GetDie3D(int index) => Dice3DInstances?.ElementAtOrDefault(index);

        //public virtual void Configure(IEnemyBase enemy, PoolManager pool, Action<EnemyDieUI, int, DiePairInfo> OnSelectDie) 
        //{
        //    Enemy = enemy;
        //    _pool = pool;
        //    _dieInstances = new();
        //    Dice3DInstances = new();
        //    _damageText.gameObject.SetActive(false);
        //    ElementParent.gameObject.SetActive(true);
        //    ElementParent.DestroyChildren();
        //}
        
        public virtual void Configure(IEnemyBase enemy, PoolManager pool, Action<Dice3D, int, DiePairInfo> OnSelectDie) 
        {
            Enemy = enemy;
            _pool = pool;
            //_dieInstances = new();
            _dice3DInstances = new();
            _damageText.gameObject.SetActive(false);
            ElementParent.gameObject.SetActive(true);
            ElementParent.DestroyChildren();
        }

        //protected EnemyDieUI SpawnDieAndThreshold(Action<EnemyDieUI, int, DiePairInfo> OnSelectDie, int enemyIndex, DiePairInfo enemyDieIndex)
        //{
        //    var die = _pool.Spawn<EnemyDieUI>(PoolType.EnemyDicePool, Consts.IDs.EnemyDieAssetBundleID, ElementParent.transform.position, ElementParent);

        //    die.SetDieIndex(enemyDieIndex.Index);
        //    die.SetDieColor(Utils.GetDieEffectColor(Enemy.EnemyData.Weakness));
        //    die.SetValue(enemyDieIndex.Value?.ToString() ?? "?");
        //    die.SetStartingPosition();
        //    die.SetOnDieClickEvent(() => 
        //    {
        //        OnSelectDie?.Invoke(die, enemyIndex, enemyDieIndex);
        //    });

        //    _dieInstances.Add(die);

        //    return die;
        //}

        public void RegisterDice3D(Dice3D[] dice3D) 
        {
            _dice3DInstances.AddRange(dice3D);
        }

        public abstract void OnBetIncreased();

        public void RevealEnemyDice(IDiceEnemyData diceEnemyData)
        {
            // Iterate for each selected equipment a define its UI pair
            for (int dieIndex = 0; dieIndex < diceEnemyData.EquipmentsToUse.Count; dieIndex++)
            {
                var equipment = diceEnemyData.EquipmentsToUse[dieIndex];
                //var dieUI = _dieInstances?.FirstOrDefault(x => x.AttachedDieIndex == equipment.DiceAndThresholdIndex);
                //dieUI?.SetValue(equipment.CurrentValue.ToString());

                var dieUI = Dice3DInstances?.FirstOrDefault(x => x.DieIndex == equipment.DiceAndThresholdIndex);
                dieUI?.UpdateDesireFace(equipment.CurrentValue.ToString());
            }
        }
        
        public void HideEnemyDice(IDiceEnemyData diceEnemyData)
        {
            if (diceEnemyData.EquipmentsToUse is not null)
            { 
                for (int dieIndex = 0; dieIndex < diceEnemyData.EquipmentsToUse.Count; dieIndex++)
                {
                    //_dieInstances.ElementAtOrDefault(dieIndex).SetValue("?");
                    Dice3DInstances.ElementAtOrDefault(dieIndex).UpdateDesireFace("?");
                }
            }
        }

        public void SetEventCamera(Camera camera)
        {
            //_dieInstances.ForEach(x => x.SetEventCamera(camera));
        }

        public void SetActiveDiceAndThreshold(bool isActive)
        {
            //_dieInstances.ForEach(x => x?.SetActiveDie(isActive));
            //Dice3DInstances.ForEach(x => x?.SetActiveDie(isActive));
        }
        
        public void SetActiveDiceAndThreshold(int index, bool isActive)
        {
            //_dieInstances.ElementAtOrDefault(index)?.SetActiveDie(isActive);
            //Dice3DInstances.ElementAtOrDefault(index)?.SetActiveDie(isActive);
        }

        /// <summary>Set enable or not all Dice or Threshold instances</summary>
        /// <param name="enable">Determine if the Dice or Threshold is enabled or not</param>
        public void EnabledDiceAndThreshold(bool enable)
        {
            //_dieInstances?.ForEach(x => x?.EnabledButton(enable));
        }

        /// <summary>Set enable or not a specific Dice or Threshold instance</summary>
        /// <param name="index">The Dice or Threshold instance index</param>
        /// <param name="enable">Determine if the Dice or Threshold is enabled or not</param>
        public void EnabledDiceAndThreshold(int index, bool enable)
        {
            //_dieInstances[index]?.EnabledButton(enable);
            //_dieInstances[index]?.EnabledButton(enable);
        }

        /// <summary>Define if the enemy will active the custom material component that active the outline</summary>
        /// <param name="isSetOutline">Is is true active the outline</param>
        public void SetOutline(bool isSetOutline) 
        {
            // Comented until the enemy asssets could show outline
            //_skeletonRendererCustomMaterials.enabled = damageText;
            _turnFeedback.gameObject.SetActive(isSetOutline);
        }

        /// <summary>Define the damage that the enemy received. The animation will be Ping-Pong to reset its values</summary>
        /// <param name="damageText">Text of the damage</param>
        public void ShowDamageFeedback(string damageText) 
        {
            _damageText.gameObject.SetActive(true);

            if (!string.IsNullOrEmpty(damageText)) 
            {
                _damageText.text = damageText;
                _uiAnimator.Play();

                if (_waitForFeedbackEnds is null) 
                {
                    _waitForFeedbackEnds = StartCoroutine(WaitForEndAnimation());
                }
            }

            #region ShowDamageFeedback - Internal
            IEnumerator WaitForEndAnimation() 
            {
                yield return new WaitForSeconds(2);
                _uiAnimator.Stop();
                _damageText.gameObject.SetActive(false);
                _waitForFeedbackEnds = null;
            }
            #endregion ShowDamageFeedback - Internal
        }
    }
}
