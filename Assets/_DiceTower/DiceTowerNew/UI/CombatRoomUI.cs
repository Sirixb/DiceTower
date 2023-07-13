using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace DiceTowerNew
{
    public class CombatRoomUI : CombatUIBase
    {
        [SerializeField] protected Transform[] _enemiesGrid;

        public List<NonHumanEnemy> InstantiateEnemies(CombatRoomData roomData)
        {
            var enemiesToUse = new List<NonHumanEnemy>();

            for (var i = 0; i < roomData.Enemies.Length; i++)
            {
                var enemyParent = _enemiesGrid[i];
                enemyParent.DestroyChildrenImmediate();
                NonHumanEnemy enemy;
                // Instantiate the enemy using the Spawn method of the PoolManager
                if (roomData.Enemies[i].Race == EnemyRaceType.Goblin)
                {
                    enemy = PoolManager.Spawn<GoblinEnemy>
                    (
                        PoolType.EnemyPool,
                        Consts.IDs.GetNonHumanEnemy2DAssetBundleID(roomData.Enemies[i].Race),
                        enemyParent.transform.position,
                        enemyParent
                    );
                }
                else if (roomData.Enemies[i].Race == EnemyRaceType.Orc)
                {
                    enemy = PoolManager.Spawn<OrcEnemy>
                    (
                        PoolType.EnemyPool,
                        Consts.IDs.GetNonHumanEnemy2DAssetBundleID(roomData.Enemies[i].Race),
                        enemyParent.transform.position,
                        enemyParent
                    );
                }
                else
                {
                    enemy = PoolManager.Spawn<GoblinEnemyArcher>
                    (
                        PoolType.EnemyPool,
                        Consts.IDs.GetNonHumanEnemy2DAssetBundleID(roomData.Enemies[i].Race),
                        enemyParent.transform.position,
                        enemyParent
                    );
                }
                enemy?.StateMachineController.SetAndPlayAnimation(StateMachineAnimationType.Idle);
                enemy?.SetStartingScale();
                enemiesToUse?.Add(enemy);
            }
            return enemiesToUse;
        }

        ClientMsgSender _netSender;
        GameAssetsManager gameAssetsManager;
        public void Initialize(ClientMsgSender _netSender, GameAssetsManager gameAssetsManager)
        {
            this._netSender = _netSender;
            this.gameAssetsManager = gameAssetsManager;
        }

        [SerializeField] GameObject fieldDataPrefab;
        [SerializeField] Transform parent;
        [SerializeField] List<RunEquipmentUI> RunEquipments = new List<RunEquipmentUI>();
        [SerializeField] GameObject runEquipmentPanel;

        public void ShowEquipment()
        {
            _netSender.ReqCurrentEquipmentRunData((msg) =>
            {
                if (RunEquipments.Count <= 0)
                {
                    for (int i = 0; i < msg.equipment.Count; i++)
                    {
                        GameObject panelObject = Instantiate(fieldDataPrefab, parent);
                        RunEquipmentUI _runEquipmentUI = panelObject.GetComponent<RunEquipmentUI>();
                        RunEquipments.Add(_runEquipmentUI);
                    }
                }
                for (int i = 0; i < RunEquipments.Count; i++)
                {
                    RunEquipments[i].ShowCurrentEquipment(msg.equipment[i], gameAssetsManager);
                }
                runEquipmentPanel.gameObject.SetActive(true);
            });
        }

        public List<NonHumanEnemy> InstantiateOrcEnemies(NonHumanEnemyData[] Enemies)
        {
            var enemiesToUse = new List<NonHumanEnemy>();
            

            for (var i = 0; i < Enemies.Length; i++)
            {
                var enemyParent = _enemiesGrid[i+1];
                NonHumanEnemy enemy;
                // Instantiate the enemy using the Spawn method of the PoolManager
                if (Enemies[i].Race == EnemyRaceType.Goblin)
                {
                    enemy = PoolManager.Spawn<GoblinEnemy>
                    (
                        PoolType.EnemyPool,
                        Consts.IDs.GetNonHumanEnemy2DAssetBundleID(Enemies[i].Race),
                        enemyParent.transform.position,
                        enemyParent
                    );
                }
                else if (Enemies[i].Race == EnemyRaceType.Orc)
                {
                    enemy = PoolManager.Spawn<OrcEnemy>
                    (
                        PoolType.EnemyPool,
                        Consts.IDs.GetNonHumanEnemy2DAssetBundleID(Enemies[i].Race),
                        enemyParent.transform.position,
                        enemyParent
                    );
                }
                else
                {
                    enemy = PoolManager.Spawn<GoblinEnemyArcher>
                    (
                        PoolType.EnemyPool,
                        Consts.IDs.GetNonHumanEnemy2DAssetBundleID(Enemies[i].Race),
                        enemyParent.transform.position,
                        enemyParent
                    );
                }

                enemy?.StateMachineController.SetAndPlayAnimation(StateMachineAnimationType.Idle);
                enemy?.SetStartingScale();
                enemiesToUse?.Add(enemy);
            }
            return enemiesToUse;
        }

        public override void HideEnemiesDice(IEnemyBase[] enemies, IDiceEnemyData[] diceEnemyDatas)
        {
            var enemiesWithDice = enemies
                 ?.Where(x => x.EnemyData is IDiceEnemyData)
                 ?.ToList();

            foreach (var item in diceEnemyDatas)
            {
                var enemy = enemiesWithDice.FirstOrDefault(x => (x.EnemyData as NonHumanEnemyData).EnemyIndex == (item as NonHumanEnemyData).EnemyIndex);
                var enemyUI = enemy.EnemyUIControl;
                enemyUI.HideEnemyDice(enemy.EnemyData as IDiceEnemyData);
            }
        }

        /// <summary>Modify the enemy scale of the enemy received</summary>
        /// <param name="enemyBase">The enemy who scale will be modified</param>
        /// <param name="isIncreasing">Is is true increase the scale by a percetange, if not, set as default</param>
        public void ModifyEnemyScale(NonHumanEnemy enemyBase, bool isIncreasing) 
        {
            enemyBase.ModifyScale(isIncreasing);
        }
    }
}
