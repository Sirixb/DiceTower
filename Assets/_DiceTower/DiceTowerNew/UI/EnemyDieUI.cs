namespace DiceTowerNew
{
    public class EnemyDieUI : DieUI
    {
        public int AttachedDieIndex { get; private set; }

        public void SetDieIndex(int index)
        {
            AttachedDieIndex = index;
        }
    }
}
