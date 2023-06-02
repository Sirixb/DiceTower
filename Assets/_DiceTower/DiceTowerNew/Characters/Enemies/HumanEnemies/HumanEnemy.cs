using System.Threading.Tasks;
using UnityEngine;

namespace DiceTowerNew
{
    /// <summary>Enemy variant that will be used only in enemies of type monster</summary>
    public class HumanEnemy : EnemyBase<HumanEnemyData, HumanEnemyUIControl>
    {
        [field: SerializeField] public HeroType Type { get; protected set; }
        [field: SerializeField] public override HumanEnemyUIControl EnemyUIControl { get; set; }

        protected override void Init(EnemyBaseData data)
        {
        }

        public override void OnBetIncreased()
        {
        }
    }
}