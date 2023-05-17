using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace DiceTowerNew {
    public class CombatRoomUI : RoomUIBase
    {
        [SerializeField] private PlayerStatsUI _statsUI;
        [SerializeField] private PlayerDiceUIControl _diceUI;
        [SerializeField] private BetUIControl _betController;
        [SerializeField] private CombatActivityResultUIControl _combatResult;

        [field: SerializeField] public Transform HeroContainer { get; private set; }
        [SerializeField] private Transform[] _enemiesGrid;

        public PlayerStatsUI StatsUI => _statsUI;
        public PlayerDiceUIControl DiceUI => _diceUI;
        public BetUIControl BetUIControl => _betController;
        public override IActivityResultUIControlBase ResultControl => _combatResult;

        public override void OnInitialize()
        {
            _combatResult.gameObject.SetActive(false);
        }

        public void SetHeroPosition(UICharacterController characterController) 
        {
            HeroContainer.DestroyChildrenImmediate();

            characterController.transform.SetParent(HeroContainer.transform, true);
            characterController.transform.localPosition = Vector3.zero;
            characterController.transform.localScale = Vector3.one;
            
            var heroRectTransform = characterController.GetComponent<RectTransform>();

            heroRectTransform.anchorMin = Vector2.zero;
            heroRectTransform.anchorMax = Vector2.one;
            heroRectTransform.offsetMin = heroRectTransform.offsetMax = Vector2.zero;
        }
        
        public void SetEnemiesPosition(IEnumerable<EnemyBase> enemies) 
        {
            var enemiesToUse = enemies?.Take(_enemiesGrid.Length)?.ToArray();

            for (var i = 0; i < enemiesToUse.Length; i++) {
                var enemyParent = _enemiesGrid[i];
                var enemy = enemiesToUse[i];

                enemyParent.DestroyChildrenImmediate();
                enemy.transform.SetParent(enemyParent, true);
                enemy.transform.localPosition = Vector3.zero;
            }
        }
    }
}
