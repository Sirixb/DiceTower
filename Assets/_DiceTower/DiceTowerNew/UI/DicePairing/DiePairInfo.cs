
namespace DiceTowerNew
{
    public struct DiePairInfo
    {
        public int Index { get; }
        public int? Value { get; }

        public DiePairInfo(int index, int? value)
        {
            Index = index;
            Value = value;
        }

        public DiePairInfo(int index, int value)
        {
            Index = index;
            Value = value;
        }
    }
}