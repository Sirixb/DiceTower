
namespace DiceTowerNew
{
    public struct DiePairInfo
    {
        public int Index { get; set; }
        public int? Value { get; set;}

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