namespace DiceTowerNew
{
    public class GoblinEnemy : NonHumanEnemy
    {
        protected override void Init(EnemyBaseData data)
        {
            UpdateUI();
        }

        public override void InteractionEnabled(bool enabled)
        {
            (EnemyUIControl as GoblinEnemyUIControl).EnabledDice(0, enabled);
        }

        public override void OnBetIncreased()
        {
            UpdateUI();
        }

        private void UpdateUI()
        {
            (EnemyUIControl as GoblinEnemyUIControl).UpdateDieThreshold();
        }
    }
}
