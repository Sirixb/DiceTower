using System.Threading.Tasks;

namespace DiceTowerNew
{
    public class GoblinEnemy : NonHumanEnemy
    {
        protected override void Init(EnemyBaseData data)
        {
        }

        public override void OnBetIncreased()
        {
            EnemyUIControl.OnBetIncreased();
        }
    }
}
